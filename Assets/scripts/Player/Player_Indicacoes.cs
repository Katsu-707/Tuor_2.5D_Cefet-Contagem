using UnityEngine;

public class Player_Indicacoes : MonoBehaviour {
    public Transform botao;

    private bool colidiu = false;
    private float temp = 0f;
    private float Mxtemp = 1.8f;

    void OnTriggerStay(Collider c) {
        if (c != null) {
            colidiu = true;
        }
    }

    void OnTriggerExit(Collider c) {
        if (c != null) {
            colidiu = false;
        }
    }

    void Update() {
        botao.localScale = new Vector3(temp, temp, temp);

        if (colidiu) {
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
        }
    }
}