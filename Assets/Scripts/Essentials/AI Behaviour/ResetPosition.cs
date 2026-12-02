using UnityEngine;
using UnityEngine.UI;

public class ResetPosition : MonoBehaviour
{
    private Vector3 startPosition;
    private Quaternion startRotation;
    private Slider slider;
    private GameObject batteryPivot;
    private Collider2D bodyCollider;

    void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        slider = gameObject.GetComponentInChildren<Slider>();
        Transform pivot = transform.Find("Battery Pivot");
        batteryPivot = pivot.gameObject;
        bodyCollider = gameObject.GetComponentInChildren<Collider2D>();
    }

    public void ResetPositionTroops()
    {
        transform.SetPositionAndRotation(startPosition, startRotation);
        batteryPivot.SetActive(true);
        bodyCollider.enabled = true;
        slider.value = 100;
    }
}
