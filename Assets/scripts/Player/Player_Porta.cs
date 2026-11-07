using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Porta : MonoBehaviour {

    //Script
    private World_Render    WR;
    private Player_Desligar DL;
    private Player_Sons     PS;

    //Detectar
    private bool PoArea = false;
    private bool carregar = false;
    private int Contar = 0;
    private bool Tp = false;

    private float Tlo = 0f;

    private string ObjNam = "";                    // Pega o nome do obj
    private GameObject[] pivTp = new GameObject[2]; // Pivos para teleportar, quando entra ou sai
    public CanvasGroup CGLoad;

    //Corredor
    private bool Corredor = true;

    void Start() {
        GameObject obj = GameObject.Find("World_Render");
        WR = obj.GetComponent<World_Render>();

        DL = GetComponent<Player_Desligar>();
        PS = GetComponent<Player_Sons>();
    }

    void OnTriggerEnter(Collider PArea) {
        if (PArea != null) {
            if (PArea.tag == "Porta") {
                PoArea = true;

                ObjNam   = PArea.name;
                pivTp[0] = PArea.transform.Find("PivoEntrada").gameObject;
                pivTp[1] = PArea.transform.Find("PivoSaida").gameObject;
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
            if (Input.GetKeyDown(KeyCode.F)) {
                WR.resetTDE();
                WR.setTDE(false);
                carregar = true;
                PS.TocarEfeito("Porta");
                Tlo = 0;
            }
        }
        
        if (carregar) {
            DL.setDes(true);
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
                        DL.setDes(false);
                        WR.setTDE(true);
                        Tlo = 0f;
                        Contar = 0;
                        carregar = false;
                    } else {
                        Tlo -= Time.deltaTime;
                    }
                    break;
            }
            
            CGLoad.alpha = Tlo / MxTlo;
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
}