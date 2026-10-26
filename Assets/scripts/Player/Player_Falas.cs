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

    private NPC_Missao ObjMis;
    private Missoes MS;

    private string[] Falas;
    private int MxFalas = 0;
    private int Id_Fls = 0;

    public TMP_Text FlN;
    public TMP_Text FlNB;
    public TMP_Text FlT;
    public TMP_Text FlTB;

    public Image FlImg;
    public Image[] FlImgs = new Image[6];
    public GameObject ImgsNPC;

    //Detectar
    private string ConvName = "";
    private string NpcNam = "";
    private string MisNam = "";

    private bool SemPapo = false;

    private bool Perto_NPC = false;
    private bool ConvNPC = false;
    private int id_Falando = 0;

    private bool Perto_Mis = false;
    private bool ConvMissao;
    private int id_Missao = 0;

    
    private float Tfl = 0f;

    void Start() {
        DL = GetComponent<Player_Desligar>();
        MS = GetComponent<Missoes>();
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
        
        ConvName = NpcNam;
        ObjFalas = obj.GetComponent<NPC_Falas>();
        DL.setDes(true);
        
        if (ObjFalas != null) {
            ObjFalas.Conversando = true;
            Falas = ObjFalas.Falas;
            MxFalas = Falas.Length - 1;
            cg.gameObject.SetActive(true);

            ConvNPC = true;
            Id_Fls = 0;
            id_Falando = 0;
            Tfl = 0f;
        }
    }

    public void Missao() {
        // Identifica o NPC

        GameObject obj = GameObject.Find(MisNam);
        ObjMis = obj.GetComponent<NPC_Missao>();
        ObjFalas = obj.GetComponent<NPC_Falas>();
        DL.setDes(true);
        
        if (ObjMis != null) {
            cg.gameObject.SetActive(true);

            ConvMissao = true;
            MS.id_Missao = 0;
            if (ObjMis.getCompletado()) {
                id_Missao = 3;
            } else {
                id_Missao = 0;
            }
            Tfl = 0f;
        }
    }

    void Update() {
        cg.alpha = Tfl / 0.35f;

        if (!SemPapo) { // Se estiver perto de um npc
            if (Input.GetKeyDown(KeyCode.F) && !Des) { // Começa a ação
                if (Perto_NPC) {
                    Conversa();
                } else if (Perto_Mis) {
                    Missao();
                }
            }
        }

        if (ConvNPC) {
            float MxTfl = 0.35f;

            // Atualiza os textos
            FlT.text = Falas[Id_Fls];
            FlTB.text = Falas[Id_Fls];
            FlN.text = ObjFalas.Nome;
            FlNB.text = ObjFalas.Nome;

            if (ObjFalas.Img != null) {
                FlImg.sprite = ObjFalas.Img;
                FlImg.gameObject.SetActive(true);
                ImgsNPC.SetActive(false);
            } else {
                for (int i = 0; i < 6; i++) {
                    FlImgs[i].sprite = ObjFalas.Imgs[i];
                    FlImgs[i].color = ObjFalas.cores[i];
                }
                FlImg.gameObject.SetActive(false);
                ImgsNPC.SetActive(true);
            }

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
                        NPC_Falas npcAtual = obj.GetComponent<NPC_Falas>();
                        if (npcAtual != null) {
                            npcAtual.Conversando = false;
                        }

                        DL.setDes(false);
                        ConvNPC = false;
                        ConvName = "ParouDeConversa";
                        cg.gameObject.SetActive(false);
                    } else {
                        Tfl -= Time.deltaTime;
                    }
                    break;
            }
        }

        if (ConvMissao) {
            float MxTfl = 0.35f;

            // Atualiza os textos
            if (id_Missao < 3) {
                FlT.text  = ObjMis.missao;
                FlTB.text = ObjMis.missao;
            } else {
                FlT.text  = ObjMis.agradecimento;
                FlTB.text = ObjMis.agradecimento;
            }
            FlN.text = ObjFalas.Nome;
            FlNB.text = ObjFalas.Nome;

            if (ObjFalas.Img != null) {
                FlImg.sprite = ObjFalas.Img;
                FlImg.gameObject.SetActive(true);
                ImgsNPC.SetActive(false);
            } else {
                for (int i = 0; i < 6; i++) {
                    FlImgs[i].sprite = ObjFalas.Imgs[i];
                    FlImgs[i].color = ObjFalas.cores[i];
                }
                FlImg.gameObject.SetActive(false);
                ImgsNPC.SetActive(true);
            }

            switch (id_Missao) {
                // Missão não completada
                case 0:
                    if (Tfl >= MxTfl) {
                        id_Missao = 1;
                    } else {
                        Tfl += Time.deltaTime;
                    }
                    break;

                case 1:
                    if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.F)) {
                        id_Missao = 2;
                    }
                    break;

                case 2:
                    if (Tfl <= 0f) {
                        cg.gameObject.SetActive(false);

                        DL.setDes(false);
                        ObjMis.comecouMissao();
                        ConvMissao = false;
                    } else {
                        Tfl -= Time.deltaTime;
                    }
                    break;
                
                // Missão completada
                case 3:
                    if (Tfl >= MxTfl) {
                        id_Missao = 4;
                    } else {
                        Tfl += Time.deltaTime;
                    }
                    break;

                case 4:
                    if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.F)) {
                        id_Missao = 5;
                    }
                    break;

                case 5:
                    if (Tfl <= 0f) {
                        cg.gameObject.SetActive(false);

                        DL.setDes(false);
                        ConvMissao = false;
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