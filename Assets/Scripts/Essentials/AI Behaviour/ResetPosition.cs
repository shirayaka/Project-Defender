using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResetPosition : MonoBehaviour
{
    private Vector3 startPosition;
    private Quaternion startRotation;
    private Slider slider;
    private GameObject batteryPivot;
    private Collider2D bodyCollider;
    private bool initialized;
    private GameplayHandler gameplayHandler;
    

    void Awake()
    {
        Init();
    }
    private void Init()
    {
        if (initialized) return;
        startPosition = transform.position;
        startRotation = transform.rotation;
        slider = GetComponentInChildren<Slider>(true);
        bodyCollider = GetComponentInChildren<Collider2D>(true);
        Transform pivot = transform.Find("Battery Pivot");
        GameObject ghandler = GameObject.Find("GameplayHandler");
        gameplayHandler = ghandler.GetComponent<GameplayHandler>();

        if (pivot != null)
            batteryPivot = pivot.gameObject;
        else
            Debug.LogWarning($"Battery Pivot tidak ditemukan di {name}", this);

        initialized = true;
    }
    /*void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        slider = gameObject.GetComponentInChildren<Slider>();
        Transform pivot = transform.Find("Battery Pivot");
        batteryPivot = pivot.gameObject;
        bodyCollider = gameObject.GetComponentInChildren<Collider2D>();
    }*/

    public void ResetPositionTroops()
    {
        Init();
        transform.SetPositionAndRotation(startPosition, startRotation);

        if (batteryPivot != null) batteryPivot.SetActive(true);
        if (bodyCollider != null) bodyCollider.enabled = true;
        //if (slider != null || gameObject.GetComponent<AIPlayer>() != null) slider.value = gameObject.GetComponent<AIPlayer>().healthBar.value;
        if (slider != null || gameObject.GetComponent<AIPlayer>() != null) slider.value = gameObject.GetComponent<AIPlayer>().troopsScriptableObject.Health;
        if (gameObject.GetComponent<AIPlayer>() != null) gameObject.GetComponent<AIPlayer>().enabled = false; gameObject.gameObject.GetComponent<AIPlayer>().troopsState = true;
    }
    /*public void RestartPositionTroops()
    {
        Init();
        transform.SetPositionAndRotation(startPosition, startRotation);

        if (batteryPivot != null) batteryPivot.SetActive(true);
        if (bodyCollider != null) bodyCollider.enabled = true;
        if (slider != null || gameObject.GetComponent<AIPlayer>() != null) slider.value = gameObject.GetComponent<AIPlayer>().troopsScriptableObject.Health;
        if (gameObject.GetComponent<AIPlayer>() != null) gameObject.GetComponent<AIPlayer>().enabled = false;
    }*/
    /*public void RemoveTroopsOnDeath()
    {
        StartCoroutine(death());
    }
    IEnumerator death()
    {
        Destroy(gameObject.GetComponent<AIPlayer>());
        yield return new WaitForSeconds(0.5f);
        gameplayHandler.RefreshPlots();
        yield return new WaitForSeconds(0.5f);
        Destroy(transform.parent.gameObject);
    }*/
}
