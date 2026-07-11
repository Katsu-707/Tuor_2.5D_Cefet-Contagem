using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class World_Render : MonoBehaviour {
    //Scripts
    private Player_Porta   PT;
    //public Player_Falas   FL;
    private Player_Andares AD;

    //Detectar
    private Transform Player;
    private string ObjNam = "";
    private string SalNam = "";
    
    //Textos
    public TMP_Text TextEtr;           //Texto de entrada em locais
    public CanvasGroup FdEtr;          //Fundo de entrada em locais
    private bool TdE = false;
    private int strswt = 1;
    private float TempEntr1 = 0f;
    private float TempEntr2 = 0f;

    //AndaresExtras
    public GameObject[] AndEx = new GameObject[5];

    //Andar
    public GameObject[] Andares = new GameObject[6];
    public GameObject CorOb;           //Corredor obj
    public GameObject CorLu;           //Corredor Luz
    public GameObject VarOb;           //Varanda  obj
    private bool Corredor = true;      //Ta no corredor?
    private int Andar = 0;             //0 = terreo, 1 = 1° andar, etc.

    public Transform PivVar1;
    public Transform PivVar2;
    private float DisVar1;
    private float DisVar2;


    void Start() {
        Player = GameObject.Find("Player").transform;
        
        PT = Player.GetComponent<Player_Porta>();
        AD = Player.GetComponent<Player_Andares>();

        for (int i = 0; i < 5; i++) {
            GameObject objAndar = GameObject.Find("OBJs_" + i + "°Andar");
            if (objAndar != null) {
                Andar = i;
            }
        }
        
        GameObject objPai = GameObject.Find("OBJs_" + Andar + "°Andar");
        GameObject obj = objPai.transform.Find("SalasObjs").gameObject;
        CorOb = obj.transform.Find("Sala-CorLuz").gameObject;
        CorLu = obj.transform.Find("Sala-Cor").gameObject;
        VarOb = obj.transform.Find("Sala-Var").gameObject;
    }

    void TextoDeEntrada() {
        switch (strswt) {
            case 1:
                if (TempEntr1 >= 0.8f) {
                    TempEntr1 = 0.8f;
                    strswt = 2;
                } else {
                    TempEntr1 += Time.deltaTime;
                }
            break;
            case 2:
                if (TempEntr2 >= 0.6f) {
                    TempEntr2 = 0f;
                    strswt = 3;
                } else {
                    TempEntr2 += Time.deltaTime;
                }
            break;
            case 3:
                if (TempEntr1 <= 0f) {
                    TempEntr1 = 0f;
                    strswt = 1;
                    TdE = false;
                } else {
                    TempEntr1 -= Time.deltaTime;
                }
            break;
        }

        if (Corredor) {
            if (Andar == 0) {
                TextEtr.text = "Térreo";
            } else {
                TextEtr.text = Andar + " Andar";
            }
        } else {
            TextEtr.text = SalNam;
        }
    }

    void Update() {
        FdEtr.alpha = TempEntr1 / 0.8f;
        if (TdE) {
            TextoDeEntrada();
        }

        if (PT.getTp()) {
            Corredor = PT.getCorredor();
            ObjNam = PT.getObjNam().Substring(5);
            GameObject ObjAvo = GameObject.Find("OBJs_" + Andar + "°Andar");
            GameObject ObjPai = ObjAvo.transform.Find("SalasObjs").gameObject;
            GameObject ObjTio = ObjAvo.transform.Find("AreasNome").gameObject;
            GameObject ObjFil = ObjPai.transform.Find("Sala-" + ObjNam).gameObject;
            ObjFil.SetActive(!Corredor);

            int hierarquia = ObjFil.transform.GetSiblingIndex();
            NomeSalas SN = ObjTio.GetComponent<NomeSalas>();
            SalNam = SN.Nomes[hierarquia];
            PT.setTp(false);
        }

        if (AD.getMv()) {
            int MvAndar = AD.getNewAndar() - Andar;
            Andares[Andar].SetActive(false);
            Andar = AD.getNewAndar();
            Andares[Andar].SetActive(true);

            GameObject objPai = GameObject.Find("OBJs_" + Andar + "°Andar");
            GameObject obj = objPai.transform.Find("SalasObjs").gameObject;
            CorOb = obj.transform.Find("Sala-CorLuz").gameObject;
            CorLu = obj.transform.Find("Sala-Cor").gameObject;
            VarOb = obj.transform.Find("Sala-Var").gameObject;

            for (int i = 0; i < 5; i++) {
                if (i != Andar - 1) {
                    AndEx[i].SetActive(true);
                } else {
                    AndEx[i].SetActive(false);
                }
            }

            Player.position = new Vector3(
                Player.position.x, Player.position.y + 8f * MvAndar, Player.position.z);
            AD.setMv(false);
        }

        if (Corredor) {
            CorOb.SetActive(true);
            CorLu.SetActive(true);

            //Calculo de distancia 1
            float dx1 = Player.position.x - PivVar1.position.x;
            float dz1 = Player.position.z - PivVar1.position.z;
            DisVar1 = Mathf.Sqrt(dx1 * dx1 + dz1 * dz1);

            //Calculo de distancia 2
            float dx2 = Player.position.x - PivVar2.position.x;
            float dz2 = Player.position.z - PivVar2.position.z;
            DisVar2 = Mathf.Sqrt(dx2 * dx2 + dz2 * dz2);

        } else {
            CorOb.SetActive(false);
            CorLu.SetActive(false); 
        }

        if ((DisVar1 < 21f || DisVar2 < 30f) && Corredor) {
            VarOb.SetActive(true);

            for (int i = 0; i < 5; i++) {
                if (i != Andar - 1) {
                    AndEx[i].SetActive(true);
                }
            }
        } else {
            VarOb.SetActive(false);
            
            for (int i = 0; i < 5; i++) {
                AndEx[i].SetActive(false);
            }
        }
    }

    public void setTDE(bool newTDE) {
        TdE = newTDE;
    }

    public void resetTDE() {
        TempEntr1 = 0f;
        strswt = 1;
    }
}