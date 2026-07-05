using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Porta : MonoBehaviour {

    //Player
    private Rigidbody rb;

    //Detectar
    private bool PoArea = false;
    private bool carregar = false;
    private int Contar = 0;
    private bool Tp = false;

    private float Tlo = 0f;

    private string ObjNam = "";                    // Pega o nome do obj
    private int ObjHie = -1;                       // Pega a posição na hierarquia dos filhos
    private GameObject[] pivTp = new GameObject[2]; // Pivos para teleportar, quando entra ou sai
    public Image ImLo;

    //Corredor
    private bool Corredor = true;

    void Start() {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    void OnTriggerEnter(Collider PArea) {
        if (PArea != null) {
            if (PArea.tag == "Porta") {
                PoArea = true;

                ObjNam   = PArea.name;
                pivTp[0] = PArea.transform.Find("PivoEntrada").gameObject;
                pivTp[1] = PArea.transform.Find("PivoSaida").gameObject;
                ObjHie   = PArea.transform.GetSiblingIndex();
            }
        }
    }

    void OnTriggerExit(Collider PArea) {
        if (PArea != null) {
            if (PArea.tag == "Porta") {
                PoArea = false;
            }
        }
    }

    void Update() {
        if (PoArea) { //entrar nas portas
            if (Input.GetKeyDown("f")) {
                carregar = true;
                Tlo = 0;
            }
        }
        
        if (carregar) {
            //acionar o desligar
            float MxTlo = 1.2f;

            switch (Contar) {
                case 0:
                    if (Tlo >= MxTlo) { // 1.2 segundos da tela escurecendo
                        if (Corredor) {
                            transform.position = pivTp[0].transform.position;
                            Corredor = false;
                        } else {
                            transform.position = pivTp[1].transform.position;
                            Corredor = true;
                        }

                        Tp = true;
                        Tlo = MxTlo;
                        Contar = 1;
                    } else {
                        Tlo += Time.deltaTime;
                    }
                    break;

                case 1:
                    if (Tlo >= 2.2f) { // 1 segundos em tela preta
                        Tlo = MxTlo;
                        Contar = 2;
                    } else {
                        Tlo += Time.deltaTime;
                    }
                    break;

                case 2:
                    if (Tlo <= 0) { // 1.2 segundos da tela voltando ao normal
                        //acionar o desligar
                        Tlo = 0f;
                        Contar = 0;
                        carregar = false;
                    } else {
                        Tlo -= Time.deltaTime;
                    }
                    break;
            }
            
            Color c2 = ImLo.color;
            c2.a = Tlo / MxTlo;
            ImLo.color = c2;
        }
    }


    public bool getTp() {
        return Tp;
    }
    public void setTp(bool NewTp) {
        Tp = NewTp;
    }
    public bool getCorredor() {
        return Corredor;
    }
    public string getObjNam() {
        return ObjNam;
    }
    public int getObjHie() {
        return ObjHie;
    }
}