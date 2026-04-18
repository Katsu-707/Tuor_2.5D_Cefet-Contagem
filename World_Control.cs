using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class World_Control : MonoBehaviour {

    //Detectar
    public bool PoArea = false;
    public string ObjNam = "";
    public string NpcNam = "";
    public string SalNam = "";
    public int ObjHie = -1;
    public GameObject ObjOn;
    
    //Textos
    public TMP_Text TextEtr;           //Texto de entrada em locais
    public Image FdEtr;                //Fundo de entrada em locais
    public bool TdE = false;
    public int strswt = 1;
    public float TempEntr1 = 0f;
    public float TempEntr2 = 0f;

    //NPC
    public int MxFalas = 0;

    public TMP_Text FlN;
    public TMP_Text FlNB;
    public TMP_Text FlT;
    public TMP_Text FlTB;
    public Image FlIm;

    //AndaresExtras
    public GameObject[] AndEx = new GameObject[5];

    //Andar
    public Player_2 Player;
    public NPC_Falas Falas;

    public GameObject[] Andares = new GameObject[6];
    public GameObject CorOb;           //Corredor obj
    public GameObject CorLu;           //Corredor Luz
    public GameObject VarOb;           //Varanda  obj
    public bool Corredor = true;       //Ta no corredor?
    public int Andar = 2;              //0 = terreo, 1 = 1° andar, etc.

    public Transform PivVar1;
    public Transform PivVar2;
    public float DisVar1;
    public float DisVar2;


    void Start() {
        FlN = Player.FlN;
        FlNB = Player.FlNB;
        FlT = Player.FlT;
        FlTB = Player.FlTB;
        FlIm = Player.FlIm;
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
            ObjNam = Player.ObjNam;
        }

        if (Player.Tp) {
            Corredor = Player.Corredor;
            ObjHie = Player.ObjHie;
            GameObject ObjAvo = GameObject.Find("OBJs_" + Andar + "°Andar");
            GameObject ObjPai = ObjAvo.transform.Find("SalasObjs").gameObject;
            GameObject ObjFil = ObjPai.transform.GetChild(ObjHie).gameObject;
            ObjFil.SetActive(!Corredor);
            SalNam = ObjFil.name;
            TdE = true;
            Player.Tp = false;
        }

        if (Player.Fl) {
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

        if (Player.Mv) {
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
    }
}