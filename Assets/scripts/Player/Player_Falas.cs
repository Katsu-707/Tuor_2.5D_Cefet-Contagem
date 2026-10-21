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
    public Image FlIm;

    //Detectar
    private string ConvName = "";
    private string NpcNam = "";
    private string MisNam = "";

    private bool Perto_NPC = false;
    private bool SemPapo = false;
    private bool Falando = false;

    private bool Perto_Mis = false;
    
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
            if (PArea.tag == "NPC" && !Perto_NPC) {
                Perto_NPC = true;
                NpcNam = PArea.name;
            }
            if (PArea.tag == "Missao") {
                Perto_Mis = true;
                MisNam = PArea.name;
            }
        }
    }

    void OnTriggerExit(Collider PArea) {
        if (PArea != null) {
            if (PArea.tag == "Porta" || PArea.tag == "PortaDeAndar") {
                SemPapo = false;
            }
            if (PArea.tag == "NPC" && PArea.name == NpcNam) {
                ConvName = "";
                NpcNam = "";
                Perto_NPC = false;
            }
            if (PArea.tag == "Missao") {
                MisNam = "";
                Perto_Mis = false;
            }
        }
    }

    public void Conversa() {
        // Identifica o NPC
        GameObject obj = GameObject.Find(NpcNam);
        npc = obj.GetComponent<NPC>();
        
        if (npc != null) {
            if (npc.TipoDeMovi == 2 && npc.Parado == true) {
                Perto_NPC = false;
            }
        }

        if (Input.GetKeyDown(KeyCode.F) && !Des) { // Começa a conversa
            ConvName = NpcNam;
            
            ObjFalas = obj.GetComponent<NPC_Falas>();
            DL.setDes(true);

            if (npc != null) {
                npc.Conversa = true;
            }
            if (ObjFalas != null) {
                Falas = ObjFalas.Falas;
                MxFalas = Falas.Length - 1;
                cg.gameObject.SetActive(true);

                Falando = true;
                Id_Fls = 0;
                id_Falando = 0;
                Tfl = 0f;
            }
        }
    }

    public void Missao() {

    }

    void Update() {
        cg.alpha = Tfl / 0.35f;

        if (!SemPapo) { // Se estiver perto de um npc
            if (Perto_NPC) {
                Conversa();
            } else if (Perto_Mis) {
                Missao();
            }
        }

        if (Falando) {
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
                        GameObject obj = GameObject.Find(ConvName);
                        NPC npcAtual = obj.GetComponent<NPC>();
                        cg.gameObject.SetActive(false);
                        if (npcAtual != null) {
                            npcAtual.Conversa = false;
                        }

                        DL.setDes(false);
                        Falando = false;
                        ConvName = "ParouDeConversa";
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