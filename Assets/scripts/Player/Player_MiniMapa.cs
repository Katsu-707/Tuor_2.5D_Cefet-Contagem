using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_MiniMapa : MonoBehaviour {
    //precisa do andar
    public Image PlayerIMG;
    public float x;
    public float z;
    public bool Andar = true;
    public float MultVel;

    void Start() {
        
    }

    void Update() {
        if (Andar) {
            MultVel = 2;
        } else {
            MultVel = 0.4f;
        }
        x = transform.position.x;
        z = transform.position.z;

        PlayerIMG.rectTransform.anchoredPosition = new Vector2(
            transform.position.z * MultVel * -1,
            transform.position.x * MultVel);
    }
}