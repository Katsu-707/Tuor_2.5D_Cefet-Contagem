using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Tour : MonoBehaviour {
    private World_Render    WR;
    private Player_Desligar DL;
    private TourFalas       TF;

    public GameObject[] PivoSalas = new GameObject[10];
    public GameObject PivoElevador;
    public GameObject[] PontoExplicacao = new GameObject[10];
    public GameObject PivoAtual;
    public BoxCollider col;

    public int Id_Objetivo = 0;
    public int Id_PivoExp;
    public int AndarAtual;
    public int[] AndarObjetivos = {0,0,0,1,1,2,3,4,5,5};

    public string SalaAtual;
    public string[] SalaObjetivos = {
        "Sala-CorLuz",
        "Sala-Ref",
        "Sala-CorLuz",
        "Sala-105",
        "Sala-111",
        "Sala-Bib",
        "Sala-302",
        "Sala-402",
        "Sala-CorLuz",
        "Sala-CorLuz"
    };

    public TMP_Text TextoObjetivo;
    public TMP_Text BordaObjetivo;

    //Textos
    public bool ConvTour = false;
    public int Id_Tour = 0;
    public int Id_Texto = 0;
    public float Temp = 0f;

    public CanvasGroup cg;
    public TMP_Text TextoFala;
    public TMP_Text BordaFala;
    
    void Start() {
        GameObject obj = gameObject.scene.GetRootGameObjects()[0];
        WR = obj.GetComponent<World_Render>();
        
        obj = GameObject.Find("Player");
        DL = obj.GetComponent<Player_Desligar>();

        TF = GetComponent<TourFalas>();

        PivoAtual = PontoExplicacao[0];
        col = GetComponent<BoxCollider>();
    }

    void OnTriggerEnter(Collider c) {
        if (c != null) {
            if (c.CompareTag("PivoExplicacao")) {
                col.size = new Vector3(3.5f, 3f, 3.5f);

                Id_PivoExp = c.gameObject.transform.GetSiblingIndex();
                cg.gameObject.SetActive(true);
                DL.setDes(true);
                
                // Atualiza os textos
                TextoFala.text = TF.Textos[Id_PivoExp][Id_Texto];
                BordaFala.text = TF.Textos[Id_PivoExp][Id_Texto];
                ConvTour = true;
            }
        }
    }
    void OnTriggerExit(Collider c) {
        if (c != null) {
            if (c.CompareTag("PivoExplicacao")) {
                col.size = new Vector3(1.6f, 3f, 1.6f);
            }
        }
    }

    void Update() {
        AndarAtual = WR.getAndar();
        cg.alpha = Temp / 0.35f;

        if (AndarAtual == AndarObjetivos[Id_Objetivo]) {
            TextoObjetivo.text = "Vá até " + PivoAtual.name;
            BordaObjetivo.text = "Vá até " + PivoAtual.name;

            GameObject objAvo = GameObject.Find("OBJs_" + AndarAtual + "°Andar");
            GameObject objPai = objAvo.transform.Find("SalasObjs").gameObject;
            GameObject obj = objPai.transform.Find(SalaObjetivos[Id_Objetivo]).gameObject;
            if (obj.activeSelf) {
                PivoAtual = PontoExplicacao[Id_Objetivo];
            } else {
                PivoAtual = PivoSalas[Id_Objetivo];
            }
        } else {
            if (AndarObjetivos[Id_Objetivo] == 0) {
                TextoObjetivo.text = "Vá para o Andar Térreo";
                BordaObjetivo.text = "Vá para o Andar Térreo";
            } else {
                TextoObjetivo.text = "Vá para o " + AndarObjetivos[Id_Objetivo] + " - Andar";
                BordaObjetivo.text = "Vá para o " + AndarObjetivos[Id_Objetivo] + " - Andar";
            }
            PivoAtual = PivoElevador;
        }

        if (ConvTour) {
            float MxTemp = 0.35f;

            switch (Id_Tour) {
                case 0:
                    if (Temp >= MxTemp) {
                        Id_Tour = 1;
                    } else {
                        Temp += Time.deltaTime;
                    }
                    break;

                case 1:
                    if (Input.GetKeyDown(KeyCode.Escape)) {
                        Id_Tour = 2;
                    }

                    if (Input.GetKeyDown(KeyCode.F)) {
                        if (Id_Texto + 1 >= TF.Textos[Id_PivoExp].Length) {
                            Id_Tour = 2;
                            if (Id_PivoExp == Id_Objetivo) {
                                Id_Objetivo++;
                            }
                        } else {
                            Id_Texto++;

                            // Atualiza os textos
                            TextoFala.text = TF.Textos[Id_PivoExp][Id_Texto];
                            BordaFala.text = TF.Textos[Id_PivoExp][Id_Texto];
                        }
                    }
                    break;

                case 2:
                    if (Temp <= 0f) {
                        DL.setDes(false);
                        ConvTour = false;
                        cg.gameObject.SetActive(false);
                        Id_Texto = 0;
                        Id_Tour = 0;
                    } else {
                        Temp -= Time.deltaTime;
                    }
                    break;
            }
        }

        Vector3 Dir = transform.position - PivoAtual.transform.position;
        Dir.y = 0;
        transform.rotation = Quaternion.LookRotation(Dir);
    }
}