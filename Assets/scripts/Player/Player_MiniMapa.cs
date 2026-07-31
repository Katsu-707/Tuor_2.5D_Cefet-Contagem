using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_MiniMapa : MonoBehaviour {

    private World_Render WR;
    
    public GameObject[] MapasIMG = new GameObject[7];   //Imagem dos mapas
    public Image PlayerIMG;                             //Imagem do player
    private RectTransform PlRect;

    void Start() {
        GameObject obj = GameObject.Find("World_Render");
        WR = obj.GetComponent<World_Render>();

        PlRect = PlayerIMG.rectTransform;
    }

    void Update() {
        PlRect.pivot = new Vector2(
            transform.position.z * -1 / 140 * 6 + 0.5f,
            transform.position.x / 60  * 3 + 0.5f);
    }

    public void setTroca(int NewAndar) {
        for (int i = 0; i < 7; i++) {
            MapasIMG[i].SetActive(false);
        }
        MapasIMG[NewAndar].SetActive(true);
    }
}