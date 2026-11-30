using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TrailboundMenu
{
    /// <summary>Moves the menu selection to this button when the mouse pointer enters it.</summary>
    [RequireComponent(typeof(Button))]
    public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler
    {
        public void OnPointerEnter(PointerEventData eventData)
        {
            Button button = GetComponent<Button>();
            if (button != null && button.interactable && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(gameObject);
            }
        }
    }
}
