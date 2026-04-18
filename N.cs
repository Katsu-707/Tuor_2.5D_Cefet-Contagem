using UnityEngine;

public class N : MonoBehaviour {
    public GameObject jogador;

    void Update() {
        transform.rotation = jogador.transform.rotation;
    }
}
