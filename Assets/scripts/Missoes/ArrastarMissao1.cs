using UnityEngine;
using UnityEngine.EventSystems;

public class ArrastarMissao1 : MonoBehaviour, IDragHandler {
    private Missoes Missao;

    void Start() {
        GameObject obj = GameObject.Find("Player");
        Missao = obj.GetComponent<Missoes>();
    }

    public void OnDrag(PointerEventData eventData) {
        Missao.acaoMissao1(eventData);
    }
}