using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class BulletDamage : MonoBehaviour
{
    [SerializeField] private string target;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private AIPlayer aiPlayer;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction, float speed)
    {
        rb.linearVelocity = direction.normalized * speed;
        Destroy(gameObject, lifetime);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(target)) return;

        var victim = other.GetComponentInParent<AIPlayer>();
        if (victim != null)
        {
            float damage = Random.Range(aiPlayer.troopsScriptableObject.MinDamage, aiPlayer.troopsScriptableObject.MaxDamage);
            //victim.healthBar.value -= aiPlayer.troopsScriptableObject.Damage;
            victim.healthBar.value -= damage;
        }
        else
        {
            Debug.LogWarning($"AIPlayer tidak ditemukan di {other.name} maupun parent-nya", other);
        }

        Destroy(gameObject);
    }
}
