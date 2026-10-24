using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Missoes : MonoBehaviour {
    private Player_Desligar DL;
    private bool Des;
    public bool[] Completado = new bool[3];

    public CanvasGroup cg;

    private int missao = -1;
    public int id_Missao = 0;

    public float TempTela = 0f;


    //MiniGames
    

    // #0 Camb - Controle de PH
    public GameObject CanvasMissao0;

    // #1 Elelt - Multimetro
    public GameObject CanvasMissao1;
    public Image Img;

    public RectTransform Multimetro;
    public RectTransform[] Resistor = new RectTransform[10]; // 10 resistores
    public RectTransform[] Curtos;                           // de 2 a 5 curtos
    public bool[] ResCurto = new bool[10];                   // Numero de resistores em curto
    public bool[] AchCurto;                                  // Quais curtos o player achou
    public bool AchTodosCurtos = false;                      // Se o player ja encontrou todos os curtos

    public Color CorNulo   = Color.gray;
    public Color CorCurto  = Color.red;
    public Color CorNormal = Color.green;

    public Canvas CanvasUI1;

    // #2 Info - Montagem de computadores
    public GameObject CanvasMissao2;

    public RectTransform[] Pecas;       // Cada peça do pc
    public RectTransform[] Encaixes;    // Onde o player pode encaixar uma peça
    public bool[] PecasEncaixadas;      // Quais peças o player encaixou corretamente
    public bool TodosPecasEnc = false;  // Se o player encaixou todas as peças do pc

    public Canvas CanvasUI2;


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
        cg.alpha = TempTela/0.6f;
        switch (id_Missao) {
            case 0:
                cg.gameObject.SetActive(true);
                CanvasMissao0.gameObject.SetActive(true);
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
                    CanvasMissao0.gameObject.SetActive(false);
                    Completado[0] = true;
                    missao = -1;

                    TempTela = 0f;
                    DL.setDes(false);
                } else {
                    TempTela -= Time.deltaTime;
                }
                break;
        }
    }
    public void missao1() {
        cg.alpha = TempTela/0.6f;
        switch (id_Missao) {
            case 0:
                cg.gameObject.SetActive(true);
                CanvasMissao1.gameObject.SetActive(true);
                DL.setDes(true);

                if (TempTela >= 0.6f) {
                    int QCurtos = Random.Range(2,6);
                    Curtos = new RectTransform[QCurtos];
                    AchCurto = new bool[QCurtos];

                    for (int i = 0; i < ResCurto.Length; i++) {
                        ResCurto[i] = false;
                    }
                    for (int i = 0; i < AchCurto.Length; i++) {
                        AchCurto[i] = false;
                    }

                    for (int i = 0; i < QCurtos; i++) {
                        int EntrCurto = Random.Range(0,10);

                        if (!ResCurto[EntrCurto]) {
                            Curtos[i] = Resistor[EntrCurto];
                            ResCurto[EntrCurto] = true;
                        } else {
                            i--;
                        }
                    }

                    id_Missao = 1;
                    TempTela = 0.6f;
                } else {
                    TempTela += Time.deltaTime;
                }
                break;

            case 1:
                AchTodosCurtos = true;
                for (int i = 0; i < AchCurto.Length; i++) {
                    if (!AchCurto[i]) {
                        AchTodosCurtos = false;
                        break;
                    }
                }

                if (AchTodosCurtos) {
                    id_Missao = 2;
                }
                break;
 
            case 2:
                if (TempTela <= 0f) {
                    cg.gameObject.SetActive(false);
                    CanvasMissao1.gameObject.SetActive(false);
                    Completado[1] = true;
                    missao = -1;

                    TempTela = 0f;
                    DL.setDes(false);
                } else {
                    TempTela -= Time.deltaTime;
                }
                break;
        }
    }
    public void missao2() {
        cg.alpha = TempTela/0.6f;
        switch (id_Missao) {
            case 0:
                cg.gameObject.SetActive(true);
                CanvasMissao2.gameObject.SetActive(true);
                DL.setDes(true);

                if (TempTela >= 0.6f) {
                    id_Missao = 1;
                    TempTela = 0.6f;
                } else {
                    TempTela += Time.deltaTime;
                }
                break;

            case 1:
                TodosPecasEnc = true;
                for (int i = 0; i < PecasEncaixadas.Length; i++) {
                    if (!PecasEncaixadas[i]) {
                        TodosPecasEnc = false;
                        break;
                    }
                }

                for (int i = 0; i < Pecas.Length; i++) {
                    RectTransform peca = Pecas[i];
                    RectTransform enc = Encaixes[i];

                    float dis = Vector2.Distance(peca.position, enc.position);

                    if (dis <= 60) {
                        peca.position = Vector3.MoveTowards(
                            peca.position,
                            enc.position,
                            80 * Time.deltaTime);
                    }

                    if (dis <= 5) {
                        PecasEncaixadas[i] = true;
                    } else {
                        PecasEncaixadas[i] = false;
                    }
                }
                
                if (TodosPecasEnc) {
                    id_Missao = 2;
                }
                break;
 
            case 2:
                if (TempTela <= 0f) {
                    cg.gameObject.SetActive(false);
                    CanvasMissao2.gameObject.SetActive(false);
                    Completado[2] = true;
                    missao = -1;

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
        }
    }

    public void acaoMissao1(PointerEventData eventData) {
        Multimetro.anchoredPosition += eventData.delta / CanvasUI1.scaleFactor;

        bool ComCurto = false;
        bool EmNada = true;

        for (int i = 0; i < Resistor.Length; i++) {
            RectTransform curto = Resistor[i];

            if (RectTransformUtility.RectangleContainsScreenPoint(
                curto,
                RectTransformUtility.WorldToScreenPoint(CanvasUI1.worldCamera, Multimetro.position),
                CanvasUI1.worldCamera)) {

                if (ResCurto[i]) {
                    ComCurto = true;
                    for (int j = 0; j < Curtos.Length; j++) {
                        if (Resistor[i] == Curtos[j]) {
                            AchCurto[j] = true;
                        }
                    }
                } else {
                    ComCurto = false;
                }
                EmNada = false;
                break;
            }
        }

        if (EmNada) {
            Img.color = CorNulo;
        } else {
            if (ComCurto) {
                Img.color = CorCurto;
            } else {
                Img.color = CorNormal;
            }
        }
    }
    public void acaoMissao2(PointerEventData eventData, RectTransform quadrado) {
        quadrado.anchoredPosition += eventData.delta / CanvasUI2.scaleFactor;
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