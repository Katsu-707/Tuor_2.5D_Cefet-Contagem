using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_IA : MonoBehaviour {

    private Player_Desligar DL;
    private bool Des = false;
    
    private float TimerIA;
    private bool verIA = false;
    private int SwtIA = 1;
    private RectTransform rt;
    public CanvasGroup CanvasIA;
    public AnimationCurve Transicao;
    public TMP_Text IA_PergT;
    public TMP_Text IA_PergB;

    public TMP_Text IA_RespT;
    public TMP_Text IA_RespB;

    //IA
    public AIService ai;
    private string pergunta = "";

    void Start() {
        DL = GetComponent<Player_Desligar>();
        rt = CanvasIA.GetComponent<RectTransform>();
    }

    public void Conversa() {

    }

    public void IA() {
        float MxTimer = 0.8f;
        float mover = Transicao.Evaluate(TimerIA/MxTimer) - 1f;
        rt.anchorMin = new Vector2(mover + 0.01f, 0.02f);
        rt.anchorMax = new Vector2(mover + 0.31f, 0.98f);
        IA_PergT.text = "Pergunta: " + pergunta;
        IA_PergB.text = "Pergunta: " + pergunta;

        switch (SwtIA) {
            case 1:
                if (TimerIA >= MxTimer) {
                    SwtIA = 2;
                    TimerIA = MxTimer;
                } else {
                    TimerIA += Time.deltaTime;
                }
                break;
            case 2:
                if (Input.GetKeyDown(KeyCode.Escape)) {
                    SwtIA = 3;
                }

                if (Input.GetKey(KeyCode.Backspace)) {
                    if (pergunta.Length > 0) {
                        pergunta = pergunta.Remove(pergunta.Length - 1);
                    }
                }

                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) {
                    StartCoroutine(ai.Perguntar(pergunta));
                    pergunta = "";
                }

                if (Input.anyKeyDown && pergunta.Length < 120 && !Input.GetKey(KeyCode.Backspace)) {
                    pergunta += Input.inputString;
                }
                break;
            case 3:
                if (TimerIA <= 0f) {
                    CanvasIA.gameObject.SetActive(false);

                    pergunta = "";
                    IA_RespT.text = "";
                    IA_RespB.text = "";

                    SwtIA = 1;
                    verIA = false;
                    DL.setDes(false);
                    TimerIA = 0;
                } else {
                    TimerIA -= Time.deltaTime;
                }
                break;
        }
    }

    void Update() {
        if (verIA) {
            IA();
        } else {
            if (Input.GetKeyDown(KeyCode.Space) && !Des) {
                CanvasIA.gameObject.SetActive(true);
                verIA = true;
                DL.setDes(true);
                
                IA_RespT.text = "Como posso ajudar?";
                IA_RespB.text = "Como posso ajudar?";
            }
        }
    }

    public bool getDes() {
        return Des;
    }
    public void setDes(bool NewDes) {
        Des = NewDes;
    }
    public void setResp(string resposta) {
        IA_RespT.text = resposta;
        IA_RespB.text = resposta;
    }
}