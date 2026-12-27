using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileControls : MonoBehaviour
{
    public static Vector2 Move, Look;
    public static bool Fire, Scope, ReloadPressed;

    public static Vector2 ConsumeLook() { Vector2 value = Look; Look = Vector2.zero; return value; }
    public static bool ConsumeReload() { bool value = ReloadPressed; ReloadPressed = false; return value; }

    public static void Build()
    {
        if (Object.FindObjectOfType<MobileControls>() != null) return;
        Move = Look = Vector2.zero;
        Fire = Scope = ReloadPressed = false;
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
        MakeButton(canvas.transform, "FIRE", new Vector2(0.91f, 0.43f), new Vector2(132, 132), new Color(0.88f, 0.12f, 0.08f, 0.86f)).gameObject.AddComponent<FireHold>();
        MakeButton(canvas.transform, "SCOPE", new Vector2(0.91f, 0.60f), new Vector2(104, 82), new Color(0.05f, 0.35f, 0.58f, 0.86f)).gameObject.AddComponent<ScopeHold>();
        MakeButton(canvas.transform, "RELOAD", new Vector2(0.91f, 0.27f), new Vector2(104, 82), new Color(0.25f, 0.28f, 0.32f, 0.9f)).gameObject.AddComponent<ReloadTap>();
    }

    static RectTransform MakeButton(Transform parent, string label, Vector2 anchor, Vector2 size, Color color)
    {
        GameObject go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = size;
        go.GetComponent<Image>().color = color;
        GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        labelObject.transform.SetParent(go.transform, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero; labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero; labelRect.offsetMax = Vector2.zero;
        Text text = labelObject.GetComponent<Text>();
        text.text = label; text.alignment = TextAnchor.MiddleCenter; text.color = Color.white;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (text.font == null) text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 22; text.fontStyle = FontStyle.Bold; text.raycastTarget = false;
        return rect;
    }

    static void MakePad(Transform parent, string label, Vector2 anchor, bool isLook)
    {
        RectTransform rect = MakeButton(parent, label, anchor, new Vector2(210, 210), new Color(0.08f, 0.13f, 0.18f, 0.38f));
        rect.gameObject.AddComponent<DragPad>().look = isLook;
    }
}

public class DragPad : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public bool look;
    Vector2 start, previous;
    public void OnBeginDrag(PointerEventData e) { start = previous = e.position; if (!look) Apply(e.position); }
    public void OnDrag(PointerEventData e)
    {
        if (look) { MobileControls.Look += (e.position - previous) / 7.5f; previous = e.position; }
        else Apply(e.position);
    }
    public void OnEndDrag(PointerEventData e) { if (look) MobileControls.Look = Vector2.zero; else MobileControls.Move = Vector2.zero; }
    void Apply(Vector2 position) { MobileControls.Move = Vector2.ClampMagnitude((position - start) / 105f, 1f); }
}
public class FireHold : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public void OnPointerDown(PointerEventData e) { MobileControls.Fire = true; }
    public void OnPointerUp(PointerEventData e) { MobileControls.Fire = false; }
}
public class ScopeHold : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public void OnPointerDown(PointerEventData e) { MobileControls.Scope = true; }
    public void OnPointerUp(PointerEventData e) { MobileControls.Scope = false; }
}
public class ReloadTap : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData e) { MobileControls.ReloadPressed = true; }
}