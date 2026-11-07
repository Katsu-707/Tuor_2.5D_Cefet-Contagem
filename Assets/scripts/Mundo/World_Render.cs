using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class World_Render : MonoBehaviour {
    //Scripts
    private Player_Porta    PT;
    private Player_Andares  AD;
    private Player_MiniMapa MM;
    private SistemaDeLuzes  SL;
    private NPC_Gerenciador NG;

    //Detectar
    private Transform Player;
    private Transform NPC_Gerenciador;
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
    public GameObject[] AndEx = new GameObject[6];

    //Andar
    public GameObject[] Andares = new GameObject[6];
    public GameObject AreaExternaTotal;         //Tudo que envolve a AreaExterna
    public GameObject AreaExternaDetalhada;     //AreaExterna + alguns objs e colisões de objs grandes
    public GameObject AreaExternaSimples;       //Apenas o terreno da AreaExterna
    public GameObject CorOb;                    //Corredor obj
    public GameObject CorLu;                    //Corredor Luz
    private bool Corredor = true;               //Ta no corredor?
    public int Andar = 0;                       //0 = terreo, 1 = 1° andar, etc.
    private bool ArInt = false;                 //Ta na area ext ou não
    private bool Atual = false;                 //Ta na area ext ou não

    private float DisVar1;
    private float DisVar2;
    public float DisCefet;


    void Start() {
        Player = GameObject.Find("Player").transform;
        NPC_Gerenciador = GameObject.Find("Gerenciador_NPCs").transform;
        
        PT = Player.GetComponent<Player_Porta>();
        AD = Player.GetComponent<Player_Andares>();
        MM = Player.GetComponent<Player_MiniMapa>();
        NG = NPC_Gerenciador.GetComponent<NPC_Gerenciador>();
        SL = GetComponent<SistemaDeLuzes>();

        for (int i = 0; i < 6; i++) {
            GameObject objAndar = GameObject.Find("OBJs_" + i + "°Andar");
            if (objAndar != null) {
                Andar = i;
            }
        }
        
        GameObject objPai = GameObject.Find("OBJs_" + Andar + "°Andar");
        GameObject obj = objPai.transform.Find("SalasObjs").gameObject;
        CorOb = obj.transform.Find("Sala-CorLuz").gameObject;
        CorLu = obj.transform.Find("Sala-Cor").gameObject;

        SL.AltLuzes("Sala-CorLuz", Andar);
        NG.SpawnInicial(Andar);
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

            if (!Corredor) {
                SL.AltLuzes("Sala-" + ObjNam, Andar);
            } else {
                SL.AltLuzes("Sala-CorLuz", Andar);
            }
            PT.setTp(false);
        }

        if (AD.getMv()) {
            int MvAndar = AD.getNewAndar() - Andar;
            Andares[Andar].SetActive(false);
            NG.ResetNPCs();
            Andar = AD.getNewAndar();
            Andares[Andar].SetActive(true);
            NG.SpawnInicial(Andar);

            GameObject objPai = GameObject.Find("OBJs_" + Andar + "°Andar");
            GameObject obj = objPai.transform.Find("SalasObjs").gameObject;
            CorOb = obj.transform.Find("Sala-CorLuz").gameObject;
            CorLu = obj.transform.Find("Sala-Cor").gameObject;

            for (int i = 0; i < 6; i++) {
                if (i != Andar - 1) {
                    AndEx[i].SetActive(true);
                } else {
                    AndEx[i].SetActive(false);
                }
            }

            Player.position = new Vector3(
                Player.position.x, Player.position.y + 8f * MvAndar, Player.position.z);
            SL.AltLuzes("Sala-CorLuz", Andar);
            AD.setMv(false);
        }

        if (Corredor) {
            AreaExternaTotal.SetActive(true);
            CorOb.SetActive(true);
            CorLu.SetActive(true);

            // Calculo de distancia 1
            float dx1 = Player.position.x;
            float dz1 = Player.position.z + 45f;
            DisVar1 = Mathf.Sqrt(dx1 * dx1 + dz1 * dz1);

            // Calculo de distancia 2
            float dx2 = Player.position.x;
            float dz2 = Player.position.z - 45f;
            DisVar2 = Mathf.Sqrt(dx2 * dx2 + dz2 * dz2);

            // Calculo de distancia 3
            Vector3 centro = new Vector3(0, 0, 0);
            Vector3 player = new Vector3(Player.transform.position.x, 0, Player.transform.position.z);
            float DisCefet = Vector3.Distance(centro, player);

        } else {
            CorOb.SetActive(false);
            CorLu.SetActive(false); 
            AreaExternaTotal.SetActive(false);
        }

        if (Andar != 0) {
            if ((DisVar1 < 21f || DisVar2 < 30f) && Corredor) {
                for (int i = 0; i < 6; i++) {
                    if (i != Andar - 1) {
                        AndEx[i].SetActive(true);
                    }
                }
            } else {
                for (int i = 0; i < 6; i++) {
                    AndEx[i].SetActive(false);
                }
            }

            AreaExternaDetalhada.SetActive(false);
            AreaExternaSimples.SetActive(false);

            // Calculo de distancia 3
            Vector3 player = Player.transform.position;
            player.y = 0;

            DisCefet = Vector3.Distance(Vector3.zero, player) / 1.5f;

        } else {
            for (int i = 0; i < 6; i++) {
                AndEx[i].SetActive(false);
            }

            float posX = Player.position.x;
            float posZ = Player.position.z;
            if (posZ < 48 && posZ > -48 && posX < 21 && posX > -21) {
                ArInt = true;
            } else {
                if ((posZ < -48 && posZ > -62 && posX > -21 && posX < 3) || (posZ > 48 && posZ < 55 && posX > -11.6f && posX < -7.1f)) {
                    ArInt = true;
                } else {
                    ArInt = false;
                }
            }

            if (Atual != ArInt) {
                Atual = ArInt;
                if (ArInt) {
                    MM.setTroca(0);
                } else {
                    MM.setTroca(6);
                }
            }

            AreaExternaDetalhada.SetActive(true);
            AreaExternaSimples.SetActive(false);

            // Calculo de distancia 3
            Vector3 player = Player.transform.position;
            player.y = 0;

            DisCefet = Vector3.Distance(Vector3.zero, player);
        }
    }

    public void setTDE(bool newTDE) {
        TdE = newTDE;
    }
    public void resetTDE() {
        TempEntr1 = 0f;
        strswt = 1;
    }
    public int getAndar() {
        return Andar;
    }
    public bool getCorredor() {
        return Corredor;
    }
    public float getDisCefet() {
        return DisCefet;
    }
}