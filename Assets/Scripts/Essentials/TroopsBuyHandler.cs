using UnityEngine;

public class TroopsBuyHandler : MonoBehaviour
{
    public TroopsScriptableObject troopsScriptableObject;
    private BuyTroopsPosition buyTroopsPosition;

    void Start()
    {
        buyTroopsPosition = GameObject.FindAnyObjectByType<BuyTroopsPosition>();
    }
    public void BuyTroops()
    {
        Instantiate(troopsScriptableObject.prefabs, buyTroopsPosition.instantiatePosition.transform.position, Quaternion.Euler(0,0,-90), buyTroopsPosition.instantiatePosition.transform);
    }
}
