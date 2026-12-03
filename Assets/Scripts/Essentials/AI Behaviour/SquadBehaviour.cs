using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SquadBehaviour : MonoBehaviour
{
    public List<GameObject> SquadronList;
    public TroopsScriptableObject troopsScriptableObject;

    public void SquadCheck()
    {
        foreach (GameObject sqd in SquadronList)
        {
            if (sqd == null || !sqd.activeSelf) continue;

            Slider healthSlider = sqd.GetComponentInChildren<Slider>();
            if (healthSlider == null) continue;

            if (healthSlider.value <= 0f)
            {
                sqd.SetActive(false);
            }
        }
    }
    public void SaleSquad()
    {
        
    }
}
