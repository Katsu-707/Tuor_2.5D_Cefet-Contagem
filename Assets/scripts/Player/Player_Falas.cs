using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Falas : MonoBehaviour {

    //Player
    public bool Des = false;

    //NPC
    public CanvasGroup cg;
    public NPC_Falas ObjFalas;

    public string[] Falas;
    public int MxFalas = 0;
    public int Id_Fls = 0;

    public TMP_Text FlN;
    public TMP_Text FlNB;
    public TMP_Text FlT;
    public TMP_Text FlTB;
    public Image FlFd;
    public Image FlBo;
    public Image FlIm;

    //Detectar
    public bool Conver = false;
    public bool Falando = false;
    public int id_Falando = 0;
    
    public float Tfl = 1f;

    public float ObjVetX;
    public float ObjVetY;
    public float ObjVetZ;
    public string ObjNam = "";
    public string NpcNam = "";
    public int ObjHie = -1;

    void Start() {
    }

    void OnTriggerEnter(Collider PArea) {
        if (PArea != null) {
            if (PArea.tag == "NPC") {
                Conver = true;
                NpcNam = PArea.name;
            }
        }
    }

    void OnTriggerExit(Collider PArea) {
        if (PArea != null) {
            if (PArea.tag == "NPC") {
                Conver = false;
                id_Falando = 2;
            }
        }
    }

    void Update() {
        cg.alpha = Tfl / 0.35f;

        if (Conver) { // Se estiver perto de um npc
            if (Input.GetKeyDown("f")) { // Começa a conversa
                Falando = true;
                Id_Fls = 0;
                id_Falando = 0;
                Tfl = 0f;
            }
        }

        if (Falando) {
            Conver = false;
            float MxTfl = 0.35f;

            // Identifica o NPC
            GameObject obj = GameObject.Find(NpcNam);
            ObjFalas = obj.GetComponent<NPC_Falas>();
            Falas = ObjFalas.Falas;
            MxFalas = Falas.Length - 1;

            // Atualiza os textos
            FlT.text = Falas[Id_Fls];
            FlTB.text = Falas[Id_Fls];
            FlN.text = NpcNam;
            FlNB.text = NpcNam;
            FlIm.sprite = Resources.Load<Sprite>("Rosto/" + NpcNam + "RS");

            switch (id_Falando) {
                case 0:
                    if (Tfl >= MxTfl) {
                        id_Falando = 1;
                    } else {
                        Tfl += Time.deltaTime;
                    }
                    break;

                case 1:
                    if (Input.GetKeyDown("f")) {
                        if (Id_Fls + 1 > MxFalas) {
                            id_Falando = 2;
                        } else {
                            Id_Fls++;
                        }
                    }
                    break;

                case 2:
                    if (Tfl <= 0f) {
                        Conver = true;
                        Falando = false;
                    } else {
                        Tfl -= Time.deltaTime;
                    }
                    break;
            }
        }
    }
}