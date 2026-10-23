using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Missoes : MonoBehaviour {
    private Player_Desligar DL;
    private bool Des;
    public bool[] Completado = new bool[6];

    public CanvasGroup cg;

    private int missao = -1;
    public int id_Missao = 0;

    public float TempTela = 0f;


    //MiniGames
    

    // #0 Camb - Controle de PH
    public GameObject CanvasMissao0;

    // #1 Camb - 
    public GameObject CanvasMissao1;

    // #2 Elelt - caixa de energia
    public GameObject CanvasMissao2;

    // #3 Elelt - Multimetro
    public GameObject CanvasMissao3;
    public Image Img;
    public RectTransform QuadradoAmarelo;
    public RectTransform[] Erros;
    public Color CorNormal = Color.yellow;
    public Color CorContato = Color.red;

    public Canvas CanvasUI3;

    // #4 Info - Montagem de computadores
    public GameObject CanvasMissao4;
    public RectTransform[] QuadradosAmarelos;
    public RectTransform[] QuadradosAzuis;
    private RectTransform QuadradoAtual;

    public Canvas CanvasUI4;

    // #5 Info - 
    public GameObject CanvasMissao5;


    void Start() {
        DL = GetComponent<Player_Desligar>();

        // #0

        // #1

        // #2

        // #3

        // #4

        // #5

    }

    public void missao0() {

    }
    public void missao1() {
        
    }
    public void missao2() {

    }
    public void missao3() {
        cg.alpha = TempTela/0.6f;
        switch (id_Missao) {
            case 0:
                cg.gameObject.SetActive(true);
                CanvasMissao3.gameObject.SetActive(true);
                DL.setDes(true);

                if (TempTela >= 0.6f) {
                    id_Missao = 1;
                    TempTela = 0.6f;
                } else {
                    TempTela += Time.deltaTime;
                }
                break;

            case 1:
                if (Input.GetKeyDown(KeyCode.R)) {
                    id_Missao = 2;
                }
                
                break;
 
            case 2:
                if (TempTela <= 0f) {
                    cg.gameObject.SetActive(false);
                    CanvasMissao3.gameObject.SetActive(false);
                    Completado[3] = true;

                    TempTela = 0f;
                    DL.setDes(false);
                } else {
                    TempTela -= Time.deltaTime;
                }
                break;
        }
    }
    public void missao4() {
        cg.alpha = TempTela/0.6f;
        switch (id_Missao) {
            case 0:
                cg.gameObject.SetActive(true);
                CanvasMissao4.gameObject.SetActive(true);
                DL.setDes(true);

                if (TempTela >= 0.6f) {
                    id_Missao = 1;
                    TempTela = 0.6f;
                } else {
                    TempTela += Time.deltaTime;
                }
                break;

            case 1:
                for (int i = 0; i < QuadradosAmarelos.Length; i++) {
                    RectTransform amarelo = QuadradosAmarelos[i];
                    RectTransform azul = QuadradosAzuis[i];

                    float distancia = Vector2.Distance(amarelo.position, azul.position);

                    if (distancia <= 60) {
                        amarelo.position = Vector3.MoveTowards(
                            amarelo.position,
                            azul.position,
                            80 * Time.deltaTime);
                    }
                }
                
                if (Input.GetKeyDown(KeyCode.R)) {
                    id_Missao = 2;
                }
                break;
 
            case 2:
                if (TempTela <= 0f) {
                    cg.gameObject.SetActive(false);
                    CanvasMissao4.gameObject.SetActive(false);
                    Completado[4] = true;

                    TempTela = 0f;
                    DL.setDes(false);
                } else {
                    TempTela -= Time.deltaTime;
                }
                break;
        }
        
    }
    public void missao5() {
        cg.alpha = TempTela/0.6f;
        switch (id_Missao) {
            case 0:
                cg.gameObject.SetActive(true);
                CanvasMissao5.gameObject.SetActive(true);
                DL.setDes(true);

                if (TempTela >= 0.6f) {
                    id_Missao = 1;
                    TempTela = 0.6f;
                } else {
                    TempTela += Time.deltaTime;
                }
                break;

            case 1:
                if (Input.GetKeyDown(KeyCode.R)) {
                    id_Missao = 2;
                }
                
                break;
 
            case 2:
                if (TempTela <= 0f) {
                    cg.gameObject.SetActive(false);
                    CanvasMissao5.gameObject.SetActive(false);
                    Completado[5] = true;

                    TempTela = 0f;
                    DL.setDes(false);
                } else {
                    TempTela -= Time.deltaTime;
                }
                break;
        }
    }

    void Update() {
        switch (missao) {
            case 0:
                missao0();
                break;
            case 1:
                missao1();
                break;
            case 2:
                missao2();
                break;
            case 3:
                missao3();
                break;
            case 4:
                missao4();
                break;
            case 5:
                missao5();
                break;
        }
    }

    public void acaoMissao3(PointerEventData eventData) {
        QuadradoAmarelo.anchoredPosition += eventData.delta / CanvasUI3.scaleFactor;

        bool Encostou = false;

        foreach (RectTransform erro in Erros) {
            if (RectTransformUtility.RectangleContainsScreenPoint(
                erro, RectTransformUtility.WorldToScreenPoint(CanvasUI3.worldCamera, QuadradoAmarelo.position), CanvasUI3.worldCamera)) {
                Encostou = true;
                break;
            }
        }

        if (Encostou) {
            Img.color = CorContato;
        } else {
            Img.color = CorNormal;
        }
    }

    public void acaoMissao4(PointerEventData eventData, RectTransform quadrado) {
        quadrado.anchoredPosition += eventData.delta / CanvasUI4.scaleFactor;
    }


    public bool getCompletado(int indice) {
        return Completado[indice];
    }
    public void setMissao(int newMissao) {
        missao = newMissao;
    }
    public void setDes(bool NewDes) {
        Des = NewDes;
    }
}