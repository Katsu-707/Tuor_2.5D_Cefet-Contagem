using UnityEngine;

public class N : MonoBehaviour {
    private GameObject PlayerPivo; //Pivo que gira

    void Start() {
        GameObject ObjPlayer = GameObject.Find("Player");
        PlayerPivo = ObjPlayer.transform.Find("PlayerPoint").gameObject;
    }

    void Update() {
        transform.rotation = PlayerPivo.transform.rotation;
    }
}
