using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class HoverPlayAnim : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Animator hoverAnim;
    public void OnPointerEnter(PointerEventData eventData)
    {
        hoverAnim.Play("Hover on Card Stats");
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        hoverAnim.Play("Hover off Card Stats");
    }

}
