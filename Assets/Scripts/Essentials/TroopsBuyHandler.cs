using TMPro;
using UnityEngine;

public class TroopsBuyHandler : MonoBehaviour
{
    public TroopsScriptableObject troopsScriptableObject;
    private BuyTroopsPosition buyTroopsPosition;
    private PlayerManager playerManager;
    [SerializeField] private GameObject canvasGroupParent;
    [SerializeField] private GameObject notEnoughGold;
    private GameplayHandler gameplayHandler;

    void Start()
    {
        buyTroopsPosition = GameObject.FindAnyObjectByType<BuyTroopsPosition>();
        playerManager = GameObject.FindAnyObjectByType<PlayerManager>();
        gameplayHandler = GameObject.FindAnyObjectByType<GameplayHandler>();
    }
    public void BuyTroops()
    {
        if(playerManager.PlayerGold >= troopsScriptableObject.Cost)
        {
            playerManager.PlayerGold -= troopsScriptableObject.Cost;
            Instantiate(troopsScriptableObject.prefabs, buyTroopsPosition.instantiatePosition.transform.position, 
            Quaternion.Euler(0,0,-90), buyTroopsPosition.instantiatePosition.transform);
            canvasGroupParent.SetActive(false);
            gameplayHandler.buttonPlay.gameObject.SetActive(true);
        }
        else
        {
            notEnoughGold.SetActive(true);
        }
        
    }
}
