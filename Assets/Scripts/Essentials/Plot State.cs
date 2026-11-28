using UnityEngine;
using UnityEngine.UI;

public class PlotState : MonoBehaviour
{
    public bool IsLocked;

    [SerializeField] Sprite lockedImage;
    [SerializeField] Sprite UnlockImage;
    private Image targetImage;
    [SerializeField] private PlayerManager playerManager;

    void Start()
    {
        targetImage = gameObject.GetComponent<Image>();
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
            targetImage.sprite = UnlockImage;
        }
    }
    public void BuyPlot()
    {
        
    }
}
