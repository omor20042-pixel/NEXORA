using UnityEngine;
using UnityEngine.EventSystems;

namespace NEXORA.UI
{
    public class TouchJoystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
    {
        public MobileControls controls;
        public RectTransform handle;
        public float maxRadius = 60f;

        private Vector2 startPos;

        public void OnPointerDown(PointerEventData eventData)
        {
            startPos = eventData.position;
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            Vector2 delta = eventData.position - startPos;
            Vector2 clamped = Vector2.ClampMagnitude(delta, maxRadius);
            if (handle != null) handle.anchoredPosition = clamped;

            Vector2 normalized = clamped / maxRadius;
            if (controls != null) controls.SetMoveInput(normalized);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            if (controls != null) controls.SetMoveInput(Vector2.zero);
        }
    }
}
