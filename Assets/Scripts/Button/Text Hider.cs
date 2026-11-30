using System.Collections;
using UnityEngine;

public class TextHider : MonoBehaviour
{
    void OnEnable()
    {
        StartCoroutine(WaitDisabled());
    }
    IEnumerator WaitDisabled()
    {
        yield return new WaitForSeconds(2f);
        gameObject.SetActive(false);
    }
}
