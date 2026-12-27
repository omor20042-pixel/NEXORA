using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileControls : MonoBehaviour
{
    public static Vector2 Move;
    public static Vector2 Look;
    public static bool Fire;

    public static Vector2 ConsumeLook()
    {
        Vector2 value = Look;
        Look = Vector2.zero;
        return value;
    }

    public static void Build()
    {
        if (Object.FindObjectOfType<MobileControls>() != null) return;
        Move = Vector2.zero;
        Look = Vector2.zero;
        Fire = false;

        new GameObject("NEXORA Mobile Controls").AddComponent<MobileControls>();
        GameObject canvasObject = new GameObject("NEXORA Mobile HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        if (Object.FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        MakePad(canvas.transform, "MOVE", new Vector2(0.13f, 0.19f), false);
        MakePad(canvas.transform, "AIM", new Vector2(0.82f, 0.19f), true);
        RectTransform fire = MakeButton(canvas.transform, "FIRE", new Vector2(0.90f, 0.43f), new Vector2(132, 132), new Color(0.88f, 0.12f, 0.08f, 0.82f));
        fire.gameObject.AddComponent<FireHold>();
    }

    static RectTransform MakeButton(Transform parent, string label, Vector2 anchor, Vector2 size, Color color)
    {
        GameObject go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;
        Image image = go.GetComponent<Image>();
        image.color = color;

        GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        labelObject.transform.SetParent(go.transform, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        Text text = labelObject.GetComponent<Text>();
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 24;
        text.fontStyle = FontStyle.Bold;
        text.raycastTarget = false;
        return rect;
    }

    static void MakePad(Transform parent, string label, Vector2 anchor, bool isLook)
    {
        RectTransform rect = MakeButton(parent, label, anchor, new Vector2(210, 210), new Color(0.08f, 0.13f, 0.18f, 0.38f));
        DragPad pad = rect.gameObject.AddComponent<DragPad>();
        pad.look = isLook;
    }
}

public class DragPad : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public bool look;
    Vector2 start;
    Vector2 previous;

    public void OnBeginDrag(PointerEventData eventData)
    {
        start = eventData.position;
        previous = eventData.position;
        Apply(eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (look)
        {
            Vector2 delta = eventData.position - previous;
            MobileControls.Look += delta / 7.5f;
            previous = eventData.position;
        }
        else
        {
            Apply(eventData.position);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (look) MobileControls.Look = Vector2.zero;
        else MobileControls.Move = Vector2.zero;
    }

    void Apply(Vector2 position)
    {
        Vector2 delta = (position - start) / 105f;
        MobileControls.Move = Vector2.ClampMagnitude(delta, 1f);
    }
}

public class FireHold : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public void OnPointerDown(PointerEventData eventData) { MobileControls.Fire = true; }
    public void OnPointerUp(PointerEventData eventData) { MobileControls.Fire = false; }
}