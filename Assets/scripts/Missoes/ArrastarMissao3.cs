using UnityEngine;
using UnityEngine.EventSystems;

public class ArrastarMissao3 : MonoBehaviour, IDragHandler {
    private Missoes Missao;

    void Start() {
        GameObject obj = GameObject.Find("Player");
        Missao = obj.GetComponent<Missoes>();
    }

    public void OnDrag(PointerEventData eventData) {
        Missao.ArrastarVerificar(eventData);
    }
}
