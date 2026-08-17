using UnityEngine;

public class RenderizarLuz : MonoBehaviour {
    private GameObject Player;

    void Start() {
        Player = GameObject.Find("Player").gameObject;
    }

    void Update() {
        float Dis = Vector3.Distance(transform.position, Player.transform.position);
        Light Luz = GetComponent<Light>();
        
        if (Dis > 35) {
            Luz.enabled = false;
        } else {
            Luz.enabled = true;
        }
    }
}