using UnityEngine;
using UnityEngine.EventSystems;

public class ArrastarMissao4 : MonoBehaviour, IDragHandler {
    private Missoes MS;
    private RectTransform Quadrado;

    void Start() {
        MS = FindObjectOfType<Missoes>();
        Quadrado = GetComponent<RectTransform>();
    }

    public void OnDrag(PointerEventData eventData) {
        MS.acaoMissao4(eventData, Quadrado);
    }
}