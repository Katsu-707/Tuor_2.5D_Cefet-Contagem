using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class Missoes : MonoBehaviour {
    private Player_Desligar DL;
    private Player_Sons     PS;
    private bool Des;

    public CanvasGroup cg;

    private int missao = -1;
    public int id_Missao = 0;
    public bool MissaoFinalizada = false;

    public float TempTela = 0f;


    //MiniGames

    // #0 Camb - Controle de PH
    public GameObject CanvasMissao0;

    public Slider BarraPH;
    public Image Liquido;
    public Image[] ObjetivoPH = new Image[3];

    public RectTransform preenchimentoBarraPH;
    public RectTransform PH_Atual;

    public float ObjetivoCor;
    private float UltmTentativa;
    public int Id_Objetivo = 0;
    public bool reduzirPH = false;
    public bool aumentarPH = false;

    public AnimationCurve PH_R;
    public AnimationCurve PH_G;
    public AnimationCurve PH_B;

    // #1 Elelt - Multimetro
    public GameObject CanvasMissao1;
    public Image ImgMultimetro;                              // Image do multimetro
    public Sprite[] ImgsMultimetro = new Sprite[3];          // Sprites do multimetro

    public TMP_Text ResistoresEncontrados;                   // Texto informando os resistores achados e o total

    public RectTransform Multimetro;
    public RectTransform[] Resistor = new RectTransform[12]; // 12 resistores
    public RectTransform[] Curtos;                           // de 2 a 6 curtos
    public bool[] ResCurto = new bool[12];                   // Numero de resistores em curto
    public bool[] TocouSomRes = new bool[12];                // Se já tocou o som de verificação
    public bool[] AchCurto;                                  // Quais curtos o player achou
    public bool AchTodosCurtos = false;                      // Se o player ja encontrou todos os curtos
    public bool cooldownMultimetro = false;                  // Quando o multimetro está verificando
    public int ResistorAtual;                                // Indice do resistor em baixo do multimetro
    public float tempMultimetro = 0f;                        // Tempo pro multimetro verificar curto

    public Canvas CanvasUI1;

    // #2 Info - Montagem de computadores
    public GameObject CanvasMissao2;

    public RectTransform[] Pecas;       // Cada peça do pc
    public RectTransform[] Encaixes;    // Onde o player pode encaixar uma peça
    public bool[] PecasEncaixadas;      // Quais peças o player encaixou corretamente
    public bool[] TocouSomEnc;          // Se já tocou o som de encaixar corretamente
    public bool TodosPecasEnc = false;  // Se o player encaixou todas as peças do pc

    public Canvas CanvasUI2;


    void Start() {
        DL = GetComponent<Player_Desligar>();
        PS = GetComponent<Player_Sons>();

        // #0
        ObjetivoCor = Random.Range(0f,14f);

        // #1

        // #2

    }
    public void missao0() {
        cg.alpha = TempTela/0.6f;
        switch (id_Missao) {
            case 0:
                cg.gameObject.SetActive(true);
                CanvasMissao0.gameObject.SetActive(true);
                DL.setDes(true);
                
                Id_Objetivo = 0;
                
                float ObjetivoR = PH_R.Evaluate(ObjetivoCor);
                float ObjetivoG = PH_G.Evaluate(ObjetivoCor);
                float ObjetivoB = PH_B.Evaluate(ObjetivoCor);
                ObjetivoPH[0].color = new Color(ObjetivoR, ObjetivoG, ObjetivoB, 1);
                setCor(ObjetivoPH[1], 0f);
                setCor(ObjetivoPH[2], 0f);

                if (TempTela >= 0.6f) {
                    id_Missao = 1;
                    TempTela = 0.6f;
                } else {
                    TempTela += Time.deltaTime;
                }
                break;

            case 1:
                float max_X = preenchimentoBarraPH.anchorMax.x;
                PH_Atual.anchorMin = new Vector2(max_X - 0.02f, PH_Atual.anchorMin.y);
                PH_Atual.anchorMax = new Vector2(max_X + 0.02f, PH_Atual.anchorMax.y);
                if (aumentarPH) {
                    BarraPH.value += Time.deltaTime * 2;
                }
                if (reduzirPH) {
                    BarraPH.value -= Time.deltaTime * 2;
                }

                float LiquidoR = PH_R.Evaluate(max_X * 14);
                float LiquidoG = PH_G.Evaluate(max_X * 14);
                float LiquidoB = PH_B.Evaluate(max_X * 14);
                Liquido.color = new Color(LiquidoR, LiquidoG, LiquidoB, 1);
                
                if (Id_Objetivo >= 3) {
                    id_Missao = 2;
                    PS.TocarEfeito("Sucesso");
                }
                
                break;
 
            case 2:
                if (TempTela <= 0f) {
                    cg.gameObject.SetActive(false);
                    CanvasMissao0.gameObject.SetActive(false);
                    missao = -1;
                    MissaoFinalizada = true;
                    id_Missao = 0;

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
                
                Multimetro.anchoredPosition = new Vector2(0f, 0f);
                ImgMultimetro.sprite = ImgsMultimetro[0];

                if (TempTela >= 0.6f) {
                    int QCurtos = Random.Range(2,7);
                    Curtos = new RectTransform[QCurtos];
                    AchCurto = new bool[QCurtos];

                    for (int i = 0; i < ResCurto.Length; i++) {
                        ResCurto[i] = false;
                        TocouSomRes[i] = false;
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
                int resistoresEmCurto = 0;

                for (int i = 0; i < AchCurto.Length; i++) {
                    if (!AchCurto[i]) {
                        AchTodosCurtos = false;
                    } else {
                        resistoresEmCurto++;
                    }
                }

                ResistoresEncontrados.text = resistoresEmCurto + " // " + AchCurto.Length;

                if (cooldownMultimetro) {
                    if (tempMultimetro >= 0.85f) {
                        if (ResCurto[ResistorAtual]) {
                            ImgMultimetro.sprite = ImgsMultimetro[1];
                            for (int j = 0; j < Curtos.Length; j++) {
                                if (Resistor[ResistorAtual] == Curtos[j]) {
                                    AchCurto[j] = true;
                                }
                            }
                            if (!TocouSomRes[ResistorAtual]) {
                                TocouSomRes[ResistorAtual] = true;
                                PS.TocarEfeito("Errado");
                            }
                        } else {
                            ImgMultimetro.sprite = ImgsMultimetro[2];
                            if (!TocouSomRes[ResistorAtual]) {
                                TocouSomRes[ResistorAtual] = true;
                                PS.TocarEfeito("Certo");
                            }
                        }
                    } else {
                        tempMultimetro += Time.deltaTime;
                    }
                } else {
                    ImgMultimetro.sprite = ImgsMultimetro[0];
                }

                if (AchTodosCurtos) {
                    id_Missao = 2;
                    PS.TocarEfeito("Sucesso");
                }
                break;
 
            case 2:
                if (TempTela <= 0f) {
                    cg.gameObject.SetActive(false);
                    CanvasMissao1.gameObject.SetActive(false);
                    missao = -1;
                    MissaoFinalizada = true;
                    id_Missao = 0;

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
                
                acaoMissao2_resetPosicao();
                for (int i = 0; i < PecasEncaixadas.Length; i++) {
                    PecasEncaixadas[i] = false;
                    TocouSomEnc[i] = false;
                }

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
                        TocouSomEnc[i] = false;
                    }
                }

                for (int i = 0; i < Pecas.Length; i++) {
                    if (PecasEncaixadas[i] && !TocouSomEnc[i]) {
                        PS.TocarEfeito("Certo");
                        TocouSomEnc[i] = true;
                    }
                }
                
                if (TodosPecasEnc) {
                    id_Missao = 2;
                    PS.TocarEfeito("Sucesso");
                }
                break;
 
            case 2:
                if (TempTela <= 0f) {
                    cg.gameObject.SetActive(false);
                    CanvasMissao2.gameObject.SetActive(false);
                    missao = -1;
                    MissaoFinalizada = true;
                    id_Missao = 0;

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

    private void setCor(Image img, float valor) {
        img.color = new Color(valor, valor, valor, 1);
    }

    
    public void acaoMissao0_BtConfirmar() {
        if (Mathf.Abs((preenchimentoBarraPH.anchorMax.x * 14) - ObjetivoCor) <= 0.75f) {
            PS.TocarEfeito("Certo");
            Id_Objetivo++;
            ObjetivoCor = Random.Range(0f,14f);

            float ObjetivoR = PH_R.Evaluate(ObjetivoCor);
            float ObjetivoG = PH_G.Evaluate(ObjetivoCor);
            float ObjetivoB = PH_B.Evaluate(ObjetivoCor);
            if (Id_Objetivo <= 2) {
                ObjetivoPH[Id_Objetivo].color = new Color(ObjetivoR, ObjetivoG, ObjetivoB, 1);
            }

            for (int i = 0; i < 3; i++) {
                if (i < Id_Objetivo) {
                    setCor(ObjetivoPH[i], 1f);
                }
                if (i > Id_Objetivo) {
                    setCor(ObjetivoPH[i], 0f);
                }
            }
        } else {
            PS.TocarEfeito("Errado");
        }
    }
    public void acaoMissao0_BaseUp(PointerEventData eventData) {
        aumentarPH = false;
    }
    public void acaoMissao0_BaseDown(PointerEventData eventData) {
        aumentarPH = true;
    }
    public void acaoMissao0_AcidoUp(PointerEventData eventData) {
        reduzirPH = false;
    }
    public void acaoMissao0_AcidoDown(PointerEventData eventData) {
        reduzirPH = true;
    }

    public void acaoMissao1(PointerEventData eventData) {
        Multimetro.anchoredPosition += eventData.delta / CanvasUI1.scaleFactor;
        cooldownMultimetro = false;

        for (int i = 0; i < Resistor.Length; i++) {
            RectTransform res = Resistor[i];

            if (RectTransformUtility.RectangleContainsScreenPoint(
                res,
                RectTransformUtility.WorldToScreenPoint(CanvasUI1.worldCamera, Multimetro.position),
                CanvasUI1.worldCamera)) {

                cooldownMultimetro = true;
                ResistorAtual = i;
                break;
            }

            if (i == Resistor.Length - 1) {
                tempMultimetro = 0f;
            }
        }
    }
    
    public void acaoMissao2(PointerEventData eventData, RectTransform quadrado) {
        quadrado.anchoredPosition += eventData.delta / CanvasUI2.scaleFactor;
    }
    private void acaoMissao2_resetPosicao() {
        for (int i = 0; i < Pecas.Length; i++) {
            Pecas[i].anchoredPosition = new Vector2(0f, 0f);
        }
    }

    public void setMissao(int newMissao) {
        missao = newMissao;
    }
    public bool FimMissao() {
        if (MissaoFinalizada) {
            MissaoFinalizada = false;
            return true;
        } else {
            return false;
        }
    }
    public void setDes(bool NewDes) {
        Des = NewDes;
    }
}