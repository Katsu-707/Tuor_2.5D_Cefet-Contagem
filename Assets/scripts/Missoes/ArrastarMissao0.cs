using UnityEngine;
using UnityEngine.EventSystems;

public class ArrastarMissao0 : MonoBehaviour, IPointerDownHandler, IPointerUpHandler {
    private Missoes Missao;

    void Start() {
        GameObject obj = GameObject.Find("Player");
        Missao = obj.GetComponent<Missoes>();
    }
    
    public void OnPointerUp(PointerEventData eventData) {
        if (gameObject.name == "BtBase") {
            Missao.acaoMissao0_BaseUp(eventData);
        } else {
            Missao.acaoMissao0_AcidoUp(eventData);
        }
    }

    public void OnPointerDown(PointerEventData eventData) {
        if (gameObject.name == "BtBase") {
            Missao.acaoMissao0_BaseDown(eventData);
        } else {
            Missao.acaoMissao0_AcidoDown(eventData);
        }
    }
}