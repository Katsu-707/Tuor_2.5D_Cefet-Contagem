using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Porta : MonoBehaviour {

    //Player
    private Rigidbody rb;

    //Detectar
    private bool PoArea = false;
    private bool carregar = false;
    private bool Contar = false;
    private bool Tp = false;

    private float Tlo = 1f;

    private float ObjVetX;
    private float ObjVetY;
    private float ObjVetZ;
    private string ObjNam = "";
    private int ObjHie = -1;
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

                ObjVetX = PArea.transform.position.x;
                ObjVetY = PArea.transform.position.y;
                ObjVetZ = PArea.transform.position.z;
                ObjNam = PArea.name;
                ObjHie = PArea.transform.GetSiblingIndex();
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

            if (Contar) {
                if (Tlo >= MxTlo) {

                    if (Corredor) {
                        transform.position = new Vector3(ObjVetX * 1.3125f, transform.position.y, ObjVetZ);
                        Corredor = false;
                    } else {
                        transform.position = new Vector3(ObjVetX * 0.6875f, transform.position.y, ObjVetZ);
                        Corredor = true;
                    }

                    Tlo = MxTlo;
                    Contar = false;
                    Tp = true;
                } else {
                    Tlo += Time.deltaTime * 2;
                }
            } else {
                if (Tlo <= 0) {
                    carregar = false;
                    //acionar o desligar
                    Tlo = 0f;
                    Contar = true;
                } else {
                    Tlo -= Time.deltaTime * 2;
                }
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