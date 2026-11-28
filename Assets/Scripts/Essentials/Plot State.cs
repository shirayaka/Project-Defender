using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class PlotState : MonoBehaviour
{
    public bool IsLocked;

    [SerializeField] private Sprite lockedImage;
    [SerializeField] private Sprite unlockImage;
    [SerializeField] private GameObject BuyMenu;
    private Image targetImage;
    private PlayerManager playerManager;

    void Start()
    {
        targetImage = gameObject.GetComponent<Image>();
        playerManager = GameObject.FindAnyObjectByType<PlayerManager>();
    }
    void Update()
    {
        CheckPlotState();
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
        IsLocked = false;
    }
    public void OpenMenuBuy()
    {
        if (IsLocked == true)
        {
            BuyMenu.SetActive(true);
        }
    }
}
