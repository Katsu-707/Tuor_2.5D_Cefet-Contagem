using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_MiniMapa : MonoBehaviour {

    private World_Render WR;
    private Player_Desligar DL;
    
    public GameObject[] MapasIMG = new GameObject[7];   //Imagem dos mapas
    public Image PlayerIMG;                             //Imagem do player
    private RectTransform PlRect;
    public int Andar;
    public int SwtMapas = 1;                            //Swicth Case para abrir e controlar o mapa
    public bool VerMapa;                                //Está ou não vendo o mapa
    public float TimerVM;
    public int ID_Andar;

    public CanvasGroup CanvasMapasG;                    //Canvas Group dos Mapas Grandes
    public GameObject[] MapasGrandeIMG = new GameObject[7];  //Imagem dos mapas
    public GameObject[] BordabotoesIMG = new GameObject[7];  //Imagem da borda dos botoes
    public Image PlayerGrandeIMG;                            //Imagem do player
    private RectTransform Pl2Rect;

    void Start() {
        GameObject obj = GameObject.Find("World_Render");
        WR = obj.GetComponent<World_Render>();
        DL = GetComponent<Player_Desligar>();

        PlRect = PlayerIMG.rectTransform;
        Pl2Rect = PlayerGrandeIMG.rectTransform;
    }

    public void Mapa() {
        float MxTimer = 1.2f;
        CanvasMapasG.alpha = TimerVM / MxTimer;

        switch (SwtMapas) {
            case 1:
                if (TimerVM >= MxTimer) {
                    SwtMapas = 2;
                    TimerVM = MxTimer;
                } else {
                    TimerVM += Time.deltaTime;
                }
                break;
            case 2:
                if (Input.GetKeyDown(KeyCode.M)) {
                    SwtMapas = 3;
                }

                for (int i = 0; i <= 6; i++) {
                    if (i == ID_Andar) {
                        MapasGrandeIMG[i].SetActive(true);
                        BordabotoesIMG[i].SetActive(true);
                    } else {
                        MapasGrandeIMG[i].SetActive(false);
                        BordabotoesIMG[i].SetActive(false);
                    }
                }

                if (Input.GetKeyDown(KeyCode.W)) {
                    if (ID_Andar == 6) {
                        ID_Andar = 0;
                    } else {
                        ID_Andar++;
                    }
                }
                if (Input.GetKeyDown(KeyCode.S)) {
                    if (ID_Andar == 0) {
                        ID_Andar = 6;
                    } else {
                        ID_Andar--;
                    }
                }
                break;
            case 3:
                if (TimerVM <= 0f) {
                    SwtMapas = 1;
                    VerMapa = false;
                    DL.setDes(false);
                    TimerVM = 0;
                } else {
                    TimerVM -= Time.deltaTime;
                }
                break;
        }
    }

    void Update() {
        PlRect.pivot = new Vector2(
            transform.position.z * -1 / 140 * 6 + 0.5f,
            transform.position.x / 60  * 3 + 0.5f);

        if (VerMapa) {
            Mapa();
            Pl2Rect.pivot = new Vector2(
                transform.position.z * -1 / 140 * 6 * 1.29f + 0.5f,
                transform.position.x / 60  * 3 * 1.29f + 0.5f);
        } else {
            if (Input.GetKeyDown(KeyCode.M)) {
                VerMapa = true;
                ID_Andar = Andar;
                DL.setDes(true);

                for (int i = 0; i <= 6; i++) {
                    if (i == ID_Andar) {
                        MapasGrandeIMG[i].SetActive(true);
                        BordabotoesIMG[i].SetActive(true);
                    } else {
                        MapasGrandeIMG[i].SetActive(false);
                        BordabotoesIMG[i].SetActive(false);
                    }
                }
            }
        }
    }

    public void setTroca(int NewAndar) {
        for (int i = 0; i < 7; i++) {
            MapasIMG[i].SetActive(false);
            MapasGrandeIMG[i].SetActive(false);
        }
        Andar = NewAndar;
        MapasIMG[NewAndar].SetActive(true);
        MapasGrandeIMG[NewAndar].SetActive(true);
    }
}