using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Falas : MonoBehaviour {
    //NPC
    public CanvasGroup cg;
    private Player_Desligar DL;
    private bool Des;

    private NPC_Falas ObjFalas;
    private NPC npc;

    private string[] Falas;
    private int MxFalas = 0;
    private int Id_Fls = 0;

    public TMP_Text FlN;
    public TMP_Text FlNB;
    public TMP_Text FlT;
    public TMP_Text FlTB;
    public Image FlFd;
    public Image FlBo;
    public Image FlIm;

    //Detectar
    private string ConvName = "";
    private string NpcNam = "";
    private bool Conver = false;
    private bool SemPapo = false;
    private bool Falando = false;
    private int id_Falando = 0;
    
    private float Tfl = 0f;

    void Start() {
        DL = GetComponent<Player_Desligar>();
    }

    void OnTriggerEnter(Collider PArea) {
        if (PArea != null) {
            if (PArea.tag == "Porta" || PArea.tag == "PortaDeAndar") {
                SemPapo = true;
            }
            if (!SemPapo) { // Se tiver perto de uma porta nao pode conversar
                if (PArea.tag == "NPC") {
                    Conver = true;
                    NpcNam = PArea.name;
                }
            }
        }
    }

    void OnTriggerExit(Collider PArea) {
        if (PArea != null) {
            if (PArea.tag == "Porta" || PArea.tag == "PortaDeAndar") {
                SemPapo = false;
            }
            if (PArea.tag == "NPC" && !Des) {
                Conver = false;
            }
        }
    }

    void Update() {
        cg.alpha = Tfl / 0.35f;

        if (Conver) { // Se estiver perto de um npc
            if (Input.GetKeyDown(KeyCode.F) && !Des) { // Começa a conversa
                
                // Identifica o NPC
                GameObject obj = GameObject.Find(NpcNam);
                ObjFalas = obj.GetComponent<NPC_Falas>();
                npc = obj.GetComponent<NPC>();
                DL.setDes(true);
                if (npc != null) {
                    npc.Conversa = true;
                    ConvName = NpcNam;
                }
                if (ObjFalas != null) {
                    Falas = ObjFalas.Falas;
                    MxFalas = Falas.Length - 1;

                    Falando = true;
                    Id_Fls = 0;
                    id_Falando = 0;
                    Tfl = 0f;
                }
            }
        }

        if (Falando) {
            Conver = false;
            float MxTfl = 0.35f;

            // Atualiza os textos
            FlT.text = Falas[Id_Fls];
            FlTB.text = Falas[Id_Fls];
            FlN.text = ObjFalas.Nome;
            FlNB.text = ObjFalas.Nome;
            FlIm.sprite = ObjFalas.Img;

            switch (id_Falando) {
                case 0:
                    if (Tfl >= MxTfl) {
                        id_Falando = 1;
                    } else {
                        Tfl += Time.deltaTime;
                    }
                    break;

                case 1:
                    if (Input.GetKeyDown(KeyCode.Escape)) {
                        id_Falando = 2;
                    }
                    if (Input.GetKeyDown(KeyCode.F)) {
                        if (Id_Fls + 1 > MxFalas) {
                            id_Falando = 2;
                        } else {
                            Id_Fls++;
                        }
                    }
                    break;

                case 2:
                    if (Tfl <= 0f) {
                        DL.setDes(false);
                        Falando = false;
                        npc.Conversa = false;
                        ConvName = "";
                    } else {
                        Tfl -= Time.deltaTime;
                    }
                    break;
            }
        }

    }
    
    public void setDes(bool NewDes) {
        Des = NewDes;
    }
}