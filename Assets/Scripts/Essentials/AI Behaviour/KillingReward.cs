using UnityEngine;

public class KillingReward : MonoBehaviour
{
    [SerializeField] private int reward;
    private AIPlayer aIPlayer;
    private PlayerManager playerManager;
    private bool isRewardClaimed = false;
    

    void Start()
    {
        playerManager = FindAnyObjectByType<PlayerManager>();
        aIPlayer = gameObject.GetComponent<AIPlayer>();
    }


    void Update()
    {
        if (!aIPlayer.enabled && !isRewardClaimed && !aIPlayer.troopsState)
        {
            Debug.Log("Reward didapatkan");
            isRewardClaimed = true;
            GetReward();
        }
    }
    public void GetReward()
    {
        playerManager.PlayerGold += reward;
    }
}
