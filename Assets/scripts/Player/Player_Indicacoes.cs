using UnityEngine;

public class Player_Indicacoes : MonoBehaviour {
    public Transform botao;

    private int numCollider = 0;
    private float temp = 0f;
    private float Mxtemp = 1.8f;

    void OnTriggerEnter(Collider c) {
        if (c != null) {
            if (c.CompareTag("Porta") || c.CompareTag("PortaDeAndar") || c.CompareTag("NPC") || c.CompareTag("IA") || c.CompareTag("Missao")) {
                numCollider++;
            }
        }
    }
    void OnTriggerExit(Collider c) {
        if (c != null) {
            if (c.CompareTag("Porta") || c.CompareTag("PortaDeAndar") || c.CompareTag("NPC") || c.CompareTag("IA") || c.CompareTag("Missao")) {
                numCollider--;
            }
        }
    }

    void Update() {
        botao.localScale = new Vector3(temp, temp, temp);

        if (numCollider > 0) {
            if (temp < Mxtemp) {
                temp += Time.deltaTime * 8;
            } else {
                temp = Mxtemp;
            }
        } else {
            if (temp > 0f) {
                temp -= Time.deltaTime * 8;
            } else {
                temp = 0;
            }

            if (numCollider < 0)
                numCollider = 0;
        }
    }
}