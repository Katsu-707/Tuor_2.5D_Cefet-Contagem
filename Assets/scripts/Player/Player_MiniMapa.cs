using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_MiniMapa : MonoBehaviour {
    //precisa do andar
    public Image PlayerIMG;
    public float x;
    public float z;

    void Start() {
        
    }

    void Update() {
        x = transform.position.x;
        z = transform.position.z;

        PlayerIMG.rectTransform.anchoredPosition = new Vector2(
            transform.position.z * 2 * -1,
            transform.position.x * 2);
    }
}