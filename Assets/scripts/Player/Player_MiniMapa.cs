using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_MiniMapa : MonoBehaviour {
    private World_Render WR;
    private Player_Desligar DL;
    private bool Des = false;

    public GameObject PlayerRotate;
    
    public GameObject[] MapasIMG = new GameObject[7];   //Imagem dos mapas
    public Image[] MiniMapas = new Image[7];
    public Image PlayerIMG;                             //Imagem do player
    public RectTransform PlRect;
    private int Andar = 6;
    private int SwtMapas = 1;                            //Swicth Case para abrir e controlar o mapa
    private bool VerMapa;                                //Está ou não vendo o mapa
    private bool TrocAnimada;                            //Deve ou não fazer a animação de troca
    private float TimerTA;                               //Timer Troca Animada
    public AnimationCurve TamTA;
    private float TimerVM;
    private int ID_Andar;

    public CanvasGroup CanvasMapasG;                    //Canvas Group dos Mapas Grandes
    public GameObject[] MapasGrandeIMG = new GameObject[7];  //Imagem dos mapas
    public GameObject[] BordabotoesIMG = new GameObject[7];  //Imagem da borda dos botoes
    public Image PlayerGrandeIMG;                            //Imagem do player
    public TMP_Text TextoLugar;
    public GameObject ImgTextoLugar;
    public RectTransform Pl2Rect;

    void Start() {
        GameObject obj = GameObject.Find("World_Render");
        WR = obj.GetComponent<World_Render>();
        DL = GetComponent<Player_Desligar>();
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
                if (Input.GetKeyDown(KeyCode.M) || Input.GetKeyDown(KeyCode.Escape)) {
                    SwtMapas = 3;
                }


                for (int i = 0; i <= 6; i++) {
                    MapasGrandeIMG[i].SetActive(false);
                    BordabotoesIMG[i].SetActive(false);
                }

                MapasGrandeIMG[ID_Andar].SetActive(true);
                BordabotoesIMG[ID_Andar].SetActive(true);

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
        PlayerIMG.rectTransform.localEulerAngles = new Vector3(0, 0, -PlayerRotate.transform.eulerAngles.y + 90f);

        if (Andar != 6) {
            PlRect.pivot = new Vector2(
                transform.position.z * -0.0438f + 0.5f,
                transform.position.x * -1 * -0.0438f + 0.5f);
            TextoLugar.gameObject.SetActive(true);
            ImgTextoLugar.SetActive(true);
            if (Andar > 0) {
                TextoLugar.text = Andar + " - Andar";
            } else {
                TextoLugar.text = "Andar Térreo";
            }
        } else {
            PlRect.pivot = new Vector2(
                transform.position.z * -0.0438f * 0.275f + 0.5f,
                transform.position.x * -1 * -0.0438f * 0.275f + 0.5f);

            TextoLugar.gameObject.SetActive(false);
            ImgTextoLugar.SetActive(false);
            TextoLugar.text = "Texto SUPERSECRETO";
        }

        if (VerMapa) {
            Mapa();
            PlayerGrandeIMG.rectTransform.localEulerAngles = new Vector3(0, 0, -PlayerRotate.transform.eulerAngles.y + 90);
            if (ID_Andar != 6) {
                Pl2Rect.pivot = new Vector2(
                    transform.position.z * -0.0438f * 1.01f + 0.5f,
                    transform.position.x * -1 * -0.0438f * 1.01f + 0.5f);
            } else {
                Pl2Rect.pivot = new Vector2(
                    transform.position.z * -0.0438f * 1.01f * 0.275f + 0.5f,
                    transform.position.x * -1 * -0.0438f * 1.01f * 0.275f + 0.5f);
            }
        } else {
            if (Input.GetKeyDown(KeyCode.M) && !Des) {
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

        if (TrocAnimada) {
            if (TimerTA >= 0.6f) {
                TrocAnimada = false;
                if (Andar != 6) {
                    MiniMapas[Andar].rectTransform.localScale = new Vector3(1f, 0.83f, 1f);
                } else {
                    MiniMapas[Andar].rectTransform.localScale = new Vector3(1f, 1f, 1f);
                }
            } else {
                TimerTA += Time.deltaTime;
            }
            float TamX = TamTA.Evaluate(TimerTA);
            if (Andar != 6) {
                MiniMapas[Andar].rectTransform.localScale = new Vector3(TamX, TamX * 0.83f, 1f);
            } else {
                MiniMapas[Andar].rectTransform.localScale = new Vector3(TamX, TamX, 1f);
            }
            
        }
    }

    public void setTroca(int NewAndar) {
        for (int i = 0; i < 7; i++) {
            MapasIMG[i].SetActive(false);
            MapasGrandeIMG[i].SetActive(false);
        }
        MapasIMG[NewAndar].SetActive(true);
        MapasGrandeIMG[NewAndar].SetActive(true);
        Andar = NewAndar;
        TimerTA = 0f;
        TrocAnimada = true;
    }

    public bool getDes() {
        return Des;
    }
    public void setDes(bool NewDes) {
        Des = NewDes;
    }
}