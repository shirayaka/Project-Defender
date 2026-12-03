using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SquadBehaviour : MonoBehaviour
{
    public List<GameObject> SquadronList;
    [SerializeField] private Button SquadButton;
    public TroopsScriptableObject troopsScriptableObject;
    private PlayerManager playerManager;
    private bool isSold;
    private Image plotImage;
    private int currentPrice;

    void Start()
    {
        playerManager = FindAnyObjectByType<PlayerManager>();
        plotImage = GetComponentInParent<Image>();
    }
    public void OpenSaleMenu()
    {
        CheckPrice();
        TextMeshProUGUI textCost = playerManager.SellMenuUI.GetComponentInChildren<TextMeshProUGUI>();
        Button SellMenuButton = playerManager.SellMenuUI.GetComponentInChildren<Button>();
        playerManager.SellMenuUI.SetActive(true);
        textCost.text = "Are you sure wanna to sell this squad for " + currentPrice;
        SellMenuButton.onClick.RemoveAllListeners();
        SellMenuButton.onClick.AddListener(SaleSquad);
    }

    public void SquadCheck()
    {
        foreach (GameObject sqd in SquadronList)
        {
            if (sqd == null || !sqd.activeSelf) continue;

            Slider healthSlider = sqd.GetComponentInChildren<Slider>();
            if (healthSlider == null) continue;

            if (healthSlider.value <= 0f)
                sqd.SetActive(false);
        }
    }

    public int CheckPrice()
    {
        int maxUnits = SquadronList.Count;
        if (maxUnits == 0)
        {
            currentPrice = 0;
            return currentPrice;
        }

        SquadCheck();

        int alive = 0;
        foreach (GameObject sqd in SquadronList)
        {
            if (sqd != null && sqd.activeSelf) alive++;
        }

        currentPrice = Mathf.RoundToInt((troopsScriptableObject.Cost * alive) / (2f * maxUnits));
        return currentPrice;
    }

    public void SaleSquad()
    {
        if (isSold || playerManager == null) return;

        isSold = true;
        CheckPrice();

        playerManager.PlayerGold += currentPrice;
        if (plotImage != null) plotImage.enabled = true;

        Destroy(gameObject);
    }
}
