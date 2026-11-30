using TMPro;
using UnityEngine;

public class TroopsBuyHandler : MonoBehaviour
{
    public TroopsScriptableObject troopsScriptableObject;
    private BuyTroopsPosition buyTroopsPosition;
    private PlayerManager playerManager;
    [SerializeField] private GameObject canvasGroupParent;
    [SerializeField] private GameObject notEnoughGold;

    void Start()
    {
        buyTroopsPosition = GameObject.FindAnyObjectByType<BuyTroopsPosition>();
        playerManager = GameObject.FindAnyObjectByType<PlayerManager>();
    }
    public void BuyTroops()
    {
        if(playerManager.PlayerGold > troopsScriptableObject.Cost)
        {
            playerManager.PlayerGold -= troopsScriptableObject.Cost;
            Instantiate(troopsScriptableObject.prefabs, buyTroopsPosition.instantiatePosition.transform.position, 
            Quaternion.Euler(0,0,-90), buyTroopsPosition.instantiatePosition.transform);
            canvasGroupParent.SetActive(false);
        }
        else
        {
            notEnoughGold.SetActive(true);
        }
        
    }
}
