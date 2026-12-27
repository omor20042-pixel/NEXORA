using UnityEngine;
using UnityEngine.EventSystems;

namespace NEXORA.UI
{
    public class TouchCameraPad : MonoBehaviour, IDragHandler
    {
        public MobileControls controls;

        public void OnDrag(PointerEventData eventData)
        {
            if (controls != null) controls.DragCamera(eventData.delta);
        }
    }
}
