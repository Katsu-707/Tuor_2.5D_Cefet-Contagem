using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class World_Render : MonoBehaviour {

    //Scripts
    public Player_Porta   PT;
    //public Player_Falas   FL;
    //public Player_Andares AD;

    //Detectar
    private bool PoArea = false;
    private string ObjNam = "";
    private string NpcNam = "";
    private string SalNam = "";
    private int ObjHie = -1;
    public GameObject ObjOn;
    
    //Textos
    public TMP_Text TextEtr;           //Texto de entrada em locais
    public Image FdEtr;                //Fundo de entrada em locais
    private bool TdE = false;
    private int strswt = 1;
    private float TempEntr1 = 0f;
    private float TempEntr2 = 0f;

    //NPC
    private int MxFalas = 0;

    private TMP_Text FlN;
    private TMP_Text FlNB;
    private TMP_Text FlT;
    private TMP_Text FlTB;
    private Image FlIm;

    //AndaresExtras
    public GameObject[] AndEx = new GameObject[5];

    //Andar
    public NPC_Falas Falas;

    public GameObject[] Andares = new GameObject[6];
    public GameObject CorOb;           //Corredor obj
    public GameObject CorLu;           //Corredor Luz
    public GameObject VarOb;           //Varanda  obj
    private bool Corredor = true;       //Ta no corredor?
    private int Andar = 2;              //0 = terreo, 1 = 1° andar, etc.

    public Transform PivVar1;
    public Transform PivVar2;
    private float DisVar1;
    private float DisVar2;


    void Start() {
        //FlN = Player.FlN;
        //FlNB = Player.FlNB;
        //FlT = Player.FlT;
        //FlTB = Player.FlTB;
        //FlIm = Player.FlIm;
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
                    TempEntr1 -= Time.deltaTime * 2;
                }
            break;
        }

        if (Corredor) {
            TextEtr.text = Andar + " Andar";
        } else {
            TextEtr.text = SalNam;
        }
        TextEtr.alpha = TempEntr1 / 0.8f;
        Color c = FdEtr.color;
        c.a = TempEntr1 / 0.8f;
        FdEtr.color = c;
    }

    void Update() {

        if (Corredor) {
            CorOb.SetActive(true);
            CorLu.SetActive(true);

            //Calculo de distancia 1
            float dx1 = transform.position.x - PivVar1.position.x;
            float dz1 = transform.position.z - PivVar1.position.z;
            DisVar1 = Mathf.Sqrt(dx1 * dx1 + dz1 * dz1);

            //Calculo de distancia 2
            float dx2 = transform.position.x - PivVar2.position.x;
            float dz2 = transform.position.z - PivVar2.position.z;
            DisVar2 = Mathf.Sqrt(dx2 * dx2 + dz2 * dz2);

        } else {
            CorOb.SetActive(false);
            CorLu.SetActive(false); 
        }

        if (DisVar1 < 21f || DisVar2 < 21f && Corredor) {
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

        if (TdE) {
            TextoDeEntrada();
            ObjNam = PT.getObjNam();
        }

        if (PT.getTp()) {
            Corredor = PT.getCorredor();
            ObjHie = PT.getObjHie();
            GameObject ObjAvo = GameObject.Find("OBJs_" + Andar + "°Andar");
            GameObject ObjPai = ObjAvo.transform.Find("SalasObjs").gameObject;
            GameObject ObjFil = ObjPai.transform.GetChild(ObjHie).gameObject;
            ObjFil.SetActive(!Corredor);
            SalNam = ObjFil.name;
            TdE = true;
            PT.setTp(false);
        }
/*
        if (FL.Fl) {
            NpcNam = Player.NpcNam;
            GameObject obj = GameObject.Find(NpcNam);
            Falas = obj.GetComponent<NPC_Falas>();
            MxFalas = Falas.MxFalas;
            
            if (Player.Falar) {
                FlT.text = Falas.Falas[Player.Id_Fls];
                FlTB.text = Falas.Falas[Player.Id_Fls];
                FlN.text = NpcNam;
                FlNB.text = NpcNam;
                FlIm.sprite = Resources.Load<Sprite>("Rosto/" + NpcNam + "RS");
            }
        }

        if (AD.Mv) {
            int MvAndar = Player.NewAndar - Andar;
            Andares[Andar].SetActive(false);
            Andar = Player.NewAndar;
            Andares[Andar].SetActive(true);
            CorOb = GameObject.Find("Corredor");
            CorLu = GameObject.Find("CorredorLuz");
            VarOb = GameObject.Find("Varanda");

            for (int i = 0; i < 5; i++) {
                if (i != Andar - 1) {
                    AndEx[i].SetActive(true);
                } else {
                    AndEx[i].SetActive(false);
                }
            }

            transform.position = new Vector3(transform.position.x, transform.position.y + 8f * MvAndar, transform.position.z);
            Player.Mv = false;
        }
*/
    }
}