using TMPro;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public int PlayerGold = 1000;
    public int PlotPrice = 500;
    [SerializeField] private TextMeshProUGUI priceGoldText;
    [SerializeField] private TextMeshProUGUI pricePlotText;
    public GameObject SellMenuUI;

    void Update()
    {
        priceGoldText.text = PlayerGold.ToString();
        pricePlotText.text = PlotPrice.ToString();
    }
}
