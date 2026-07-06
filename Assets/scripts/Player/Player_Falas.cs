using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Falas : MonoBehaviour {
    //NPC
    public CanvasGroup cg;
    private NPC_Falas ObjFalas;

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
    private string NpcNam = "";
    private bool Conver = false;
    private bool Falando = false;
    private bool Perto = false;
    private int id_Falando = 0;
    
    private float Tfl = 0f;

    void OnTriggerEnter(Collider PArea) {
        if (PArea != null) {
            if (PArea.tag == "NPC") {
                Conver = true;
                Perto = true;
                NpcNam = PArea.name;
            }
        }
    }

    void OnTriggerExit(Collider PArea) {
        if (PArea != null) {
            if (PArea.tag == "NPC") {
                Conver = false;
                Perto = false;
                id_Falando = 2;
            }
        }
    }

    void Update() {
        cg.alpha = Tfl / 0.35f;

        if (Conver) { // Se estiver perto de um npc
            if (Input.GetKeyDown(KeyCode.F)) { // Começa a conversa
                
                // Identifica o NPC
                GameObject obj = GameObject.Find(NpcNam);
                ObjFalas = obj.GetComponent<NPC_Falas>();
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
                        if (Perto) {
                            Conver = true;
                        } else {
                            Conver = false;
                        }
                        Falando = false;
                    } else {
                        Tfl -= Time.deltaTime;
                    }
                    break;
            }
        }
    }
}