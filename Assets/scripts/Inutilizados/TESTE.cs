using UnityEngine;

public class TESTE : MonoBehaviour {
    public string nomeBase = "Pivo";

    void Start() {
        for (int i = 0; i < transform.childCount; i++) {
            transform.GetChild(i).name = nomeBase + (i + 1);
        }
    }

    void Update() {
        
    }
}
