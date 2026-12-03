using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class PlotState : MonoBehaviour
{
    public bool IsLocked;
    [SerializeField] private Sprite lockedImage;
    [SerializeField] private Sprite unlockImage;
    [SerializeField] private GameObject BuyMenu;
    [SerializeField] private GameObject BuyTroopsMenu;
    [SerializeField] private Image PlotImage;
    private Image targetImage;
    private PlayerManager playerManager;
    [SerializeField] private BuyTroopsPosition buyTroopsPosition;
    [SerializeField] private GameObject errorMessage;
    private Button buyButton;
    

    void Start()
    {
        targetImage = gameObject.GetComponent<Image>();
        playerManager = GameObject.FindAnyObjectByType<PlayerManager>();
        buyTroopsPosition = GameObject.FindAnyObjectByType<BuyTroopsPosition>();
        buyButton = BuyMenu.GetComponentInChildren<Button>();
        
    }
    void Update()
    {
        CheckPlotState();
        //ActiveState();
    }
    private void CheckPlotState()
    {
        if (IsLocked == true)
        {
            targetImage.sprite = lockedImage;
        }
        else
        {
            targetImage.sprite = unlockImage;
        }
    }
    public void BuyPlot()
    {
        if (playerManager.PlayerGold > playerManager.PlotPrice)
        {
            playerManager.PlayerGold -= playerManager.PlotPrice;
            IsLocked = false;
            BuyMenu.SetActive(false);
            PlotImage.enabled = true;
            playerManager.PlotPrice = playerManager.PlotPrice +250;
        }
        else
        {
            errorMessage.SetActive(true);
            Debug.Log("Gold tidak cukup");
        }
    }
    public void OpenMenuBuy()
    {
        //Image img = GetComponent<Image>();
        if (IsLocked == true)
        {
            BuyMenu.SetActive(true);
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(BuyPlot);
            //buyButton.onClick.AddListener(() => img.enabled = false);
        }
    }
    public void OpenMenuBuyTroops()
    {
        if (IsLocked == false)
        {
            BuyTroopsMenu.SetActive(true);
            buyTroopsPosition.instantiatePosition = gameObject.transform;
        }
    }
    /*public void ActiveState()
    {
        if (transform.childCount > 0)
        {
            gameObject.GetComponent<Image>().enabled = false;
        }
        else
        {
            gameObject.GetComponent<Image>().enabled = true;
        }
    }*/
    
}
