using UnityEngine;
using UnityEngine.EventSystems;

namespace CatTanks
{
    // Gắn vào mỗi nút để biết ngón tay đang đè lên nó; phần co giãn do StudioCanvas.StepMotion làm.
    public sealed class StudioPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        internal StudioCanvas owner;
        internal bool down;
        public void OnPointerDown(PointerEventData eventData)
        {
            down = true;
            owner?.Pressed(this);
        }

        public void OnPointerUp(PointerEventData eventData) => down = false;
        public void OnPointerExit(PointerEventData eventData) => down = false;
        void OnDisable() => down = false;
    }
}
