
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class QuadradoArrastar : MonoBehaviour, IPointerDownHandler, IDragHandler {
    public Image Img;
    public RectTransform[] QuadradosVerdes;
    public Color CorNormal = Color.yellow;
    public Color CorContato = Color.red;

    private RectTransform RT;
    private Canvas CanvasUI;

    void Start() {
        RT = GetComponent<RectTransform>();
        CanvasUI = GetComponentInParent<Canvas>();

        if (Img == null)
            Img = GetComponent<Image>();
    }

    public void OnPointerDown(PointerEventData eventData) {
        Img.color = CorNormal;
    }

    public void OnDrag(PointerEventData eventData) {
        RT.anchoredPosition += eventData.delta / CanvasUI.scaleFactor;

        bool Encostou = false;

        foreach (RectTransform Verde in QuadradosVerdes) {
            if (RectTransformUtility.RectangleContainsScreenPoint(
                Verde, RectTransformUtility.WorldToScreenPoint(CanvasUI.worldCamera, RT.position), CanvasUI.worldCamera)) {
                Encostou = true;
                break;
            }
        }

        if (Encostou) {
            Img.color = CorContato;
        } else {
            Img.color = CorNormal;
        }
    }
}
