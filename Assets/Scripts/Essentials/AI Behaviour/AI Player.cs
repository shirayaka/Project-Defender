using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class AIPlayer : MonoBehaviour
{
    enum State {Idle, Chase, Attack}
    State state = State.Idle;

    // REFERENCE
    //[SerializeField] private string targetTag;
    public TroopsScriptableObject troopsScriptableObject;
    public Slider healthBar;
    [SerializeField] private Transform turret;
    [SerializeField] private Transform firePoint;
    [SerializeField] private BulletDamage bulletPrefab;
    public LayerMask targetMask;
    public LayerMask allyMask;
    [SerializeField] private float separationRadius = 2f;
    [SerializeField] private float separationStrength = 2f;
    private Transform bulletContainer;
    //private Transform instantiatePosition;
    public bool troopsState = true;

    Transform target;
    float retargetTimer;
    Rigidbody2D rb;
    //Transform player;
    float nextFireTime;
    float angleToTarget;
    float dist;

    void Start()
    {
        healthBar.maxValue = troopsScriptableObject.Health;
        healthBar.value = troopsScriptableObject.Health;
        rb = GetComponent<Rigidbody2D>();
        //player = GameObject.FindGameObjectWithTag(targetTag).transform;
        //instantiatePosition = gameObject.transform;
        bulletContainer = GameObject.FindGameObjectWithTag("BulletContainer").transform;
    }
    void Update()
    {
            // Cari ulang target tiap 0.2 detik (tidak perlu tiap frame)
        retargetTimer -= Time.deltaTime;
        if (retargetTimer <= 0f)
        {
            float radius = (state == State.Idle) ? troopsScriptableObject.detectRange
                                                : troopsScriptableObject.loseRange;
            target = FindNearestTarget(radius);
            retargetTimer = 0.2f;
        }

        // Tidak ada target (atau target sudah hancur) -> Idle
        if (target == null)
        {
            state = State.Idle;
            return;
        }

        Vector2 dir = target.position - transform.position;
        dist = dir.magnitude;
        angleToTarget = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + troopsScriptableObject.spriteAngleOffset;

        switch (state)
        {
            case State.Idle:
                // target ketemu: kalau sudah dekat langsung Attack, kalau belum Chase
                state = (dist <= troopsScriptableObject.stopDistance) ? State.Attack : State.Chase;
                break;
            case State.Chase:
                if (dist <= troopsScriptableObject.stopDistance) state = State.Attack;
                break;
            case State.Attack:
                if (dist > troopsScriptableObject.stopDistance + 1f) state = State.Chase;
                break;
        }

        if (state != State.Idle)
        {
            Quaternion target = Quaternion.Euler(0, 0, angleToTarget);
            turret.rotation = Quaternion.RotateTowards(turret.rotation, target, troopsScriptableObject.turretTurnSpeed * Time.deltaTime);
        }

        if (state == State.Attack && Time.time >= nextFireTime)
        {
            float diff = Mathf.Abs(Mathf.DeltaAngle(turret.eulerAngles.z, angleToTarget));
            if (diff < 5f && healthBar.value > 0)
            {
                Shoot(target);
                nextFireTime = Time.time + troopsScriptableObject.attCooldown;
            }
        }
        CheckDeathState();
    }

    void FixedUpdate()
    {
        if (state == State.Chase)
        {
            // Putar body dulu menghadap target
            float newAngle = Mathf.MoveTowardsAngle(rb.rotation, angleToTarget, troopsScriptableObject.bodyTurnSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(newAngle);

            float diff = Mathf.Abs(Mathf.DeltaAngle(rb.rotation, angleToTarget));
            Vector2 sep = Separation() * separationStrength;

            // Maju hanya kalau arah sudah cukup lurus; separation selalu aktif
            Vector2 forward = (diff < 30f) ? (Vector2)transform.up * troopsScriptableObject.Mspeed : Vector2.zero;
            rb.linearVelocity = forward + sep;
        }
        else if (state == State.Attack)
        {
            // Saat menembak tetap menjauh kalau ada tank yang terlalu dekat
            rb.linearVelocity = Separation() * separationStrength;
            rb.angularVelocity = 0f;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    void Shoot(Transform t)
    {
        //Debug.Log("SHOOT ke " + t.name + " | jarak: " + Vector2.Distance(firePoint.position, t.position));
        Vector2 d = t.position - firePoint.position;
        BulletDamage b = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity, bulletContainer);
        b.Launch(d, troopsScriptableObject.bulletSpeed);
    }
    Transform FindNearestTarget(float radius)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius, targetMask);
        Transform nearest = null;
        float best = float.MaxValue;

        foreach (Collider2D h in hits)
        {
            if (h.attachedRigidbody == rb) continue;
            float d = ((Vector2)h.transform.position - (Vector2)transform.position).sqrMagnitude;
            if (d < best)
            {
                best = d;
                nearest = h.transform;
            }
        }
        return nearest;
    }

    Vector2 Separation()
    {
        Vector2 push = Vector2.zero;
        Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position, separationRadius, allyMask);

        foreach (Collider2D c in nearby)
        {
            if (c.attachedRigidbody == rb) continue; // abaikan diri sendiri

            Vector2 away = (Vector2)transform.position - (Vector2)c.transform.position;
            float d = away.magnitude;
            if (d > 0.01f) push += away.normalized / d; // makin dekat makin kuat
            
        }
       // Debug.Log(name + " ketemu " + nearby.Length + " collider, push = " + push);
        return push;
    }
    public void CheckDeathState()
    {
        if (healthBar.value == 0)
        {
            StartCoroutine(Death());
        }
    }
    IEnumerator Death()
    {
        troopsState = false;
        //state = State.Idle;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        //rb.bodyType = RigidbodyType2D.Static;
        turret.gameObject.SetActive(false);
        gameObject.GetComponentInChildren<Collider2D>().enabled = false;
        gameObject.GetComponent<AIPlayer>().enabled = false;
        yield return new WaitForSeconds(2f);

    }
    /*public void ResetPosition()
    {
        transform.SetPositionAndRotation(instantiatePosition.position, instantiatePosition.rotation);
    }*/
}
