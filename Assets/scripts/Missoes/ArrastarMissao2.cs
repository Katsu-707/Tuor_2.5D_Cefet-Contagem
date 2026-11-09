using UnityEngine;
using UnityEngine.EventSystems;

public class ArrastarMissao2 : MonoBehaviour, IDragHandler {
    private Missoes MS;
    private RectTransform Quadrado;

    void Start() {
        MS = FindFirstObjectByType<Missoes>();
        Quadrado = GetComponent<RectTransform>();
    }

    public void OnDrag(PointerEventData eventData) {
        MS.acaoMissao2(eventData, Quadrado);
    }
}