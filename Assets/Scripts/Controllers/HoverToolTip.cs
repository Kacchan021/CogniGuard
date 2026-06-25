using UnityEngine;
using UnityEngine.EventSystems;

public class HoverTooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Tooltip("Drag the EmailDisplayManagerController here from your Hierarchy")]
    public EmailDisplayManagerController emailController;

    // This triggers automatically when the mouse cursor enters the button's area
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (emailController != null)
        {
            emailController.ShowTooltip();
        }
    }

    // This triggers automatically when the mouse cursor leaves the button's area
    public void OnPointerExit(PointerEventData eventData)
    {
        if (emailController != null)
        {
            emailController.HideTooltip();
        }
    }
}