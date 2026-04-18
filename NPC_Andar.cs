using UnityEngine;

public class NPC_Andar : MonoBehaviour {
    public NPC_Controler ctr;
    public int Name_ID = 0;
    public int NumNPC;
    public int NumPiv;

    public GameObject Alvo;
    public GameObject PortTp;
    public Renderer Render;
    public Color cor;
    public bool exe1 = false;
    public bool exe2 = false;
    public bool exe3 = false;
    public bool Stop = false;
    public bool Telep = false;
    public int AlV = 1;         //Alvo Valor AV
    public int AtV = 1;         //Atual Valor
    public int ind = 1;
    public float Atr = 0f;
    public float Dis = 0.5f;
    public float TDis = 3f;
    public float CDis = 0;
    public float vel = 5f;
    public float velMax = 5f;
    public float TTroc = 0f;    //Tempo de desaparecimneto

    void Start() {
        Render = GetComponent<Renderer>();
        cor = Render.material.color;

        NumNPC = ctr.NumNPC;
        NumPiv = ctr.NumPiv;
        for (int i = 0; i < NumNPC; i++) {
            if (gameObject.name == "NPC" + (i+1)) {
                Name_ID = i;
            } 
        }
    }

    void OnTriggerEnter(Collider other) {
        if (other.tag == "Porta") {
            Telep = true;
            PortTp = other.gameObject;
        }
    }

    void Sair() {
        if (!exe1) {
            AlV = ctr.IDA[Name_ID] * NumPiv;
            AtV = AlV + 1;
            Alvo = GameObject.Find("Pivo" + AlV);
            Stop = true;
            CDis = 1f;

            if (!exe3) {
                Atr = Random.Range(0f, 8f);
                exe3 = true;
            } else {
                if (Atr > 8f) {
                    exe1 = true;
                    exe3 = false;
                    Stop = false;
                } else {
                    Atr += Time.deltaTime;
                }
            }

        } else {

            if(CDis <= Dis) {
                AlV--;
                AtV--;

                if (AtV == ctr.IDA[Name_ID] * NumPiv - (NumPiv - 1)) {
                    exe1 = false;
                    gameObject.tag = "InterAula";
                    Alvo = GameObject.Find("Control_NPCs");
                } else {
                    Alvo = GameObject.Find("Pivo" + AlV);
                }
            }
        }
    }

    void Entrar() {
        if (!exe2) {
            AlV = ((ctr.IDN[Name_ID] * NumPiv) - (NumPiv - 1));
            AtV = AlV - 1;
            Alvo = GameObject.Find("Pivo" + AlV);
            Stop = true;
            CDis = 1f;

            if (!exe3) {
                Atr = Random.Range(0f, 8f);
                exe3 = true;
            } else {
                if (Atr > 8f) {
                    transform.position = new Vector3( 2f, transform.position.y, Alvo.transform.position.z);

                    if (TTroc < 1f) {
                        TTroc += Time.deltaTime;
                    } else {
                        exe2 = true;
                        exe3 = false;
                        Stop = false;
                    }
                } else {
                    Atr += Time.deltaTime;
                }
            }

        } else {

            if(CDis <= Dis) {
                AlV++;
                AtV++;

                if (AtV == ctr.IDN[Name_ID] * NumPiv) {
                    exe2 = false;
                    gameObject.tag = "HorarioAula";
                    Alvo = GameObject.Find("Control_NPCs");
                } else {
                    Alvo = GameObject.Find("Pivo" + AlV);
                }
            }
        }
    }

    void Update() {
        if (TTroc > 0.7f) {
            cor.a = 1f;
        } else if (TTroc < 0f) {
            cor.a = 0f;
        } else {
            cor.a = TTroc / 0.7f;
        }
        Render.material.color = cor;

        if (Telep) {
            switch (ind) {
                case 1:
                    Stop = true;

                    if (TTroc > -0.3f) {
                        TTroc -= Time.deltaTime;
                    } else {
                        ind = 2;
                    }
                break;
                case 2:
                    if (gameObject.tag == "Sair") {
                        transform.position = new Vector3(PortTp.transform.position.x * 0.6875f, transform.position.y, transform.position.z);
                    } else if (gameObject.tag == "Entrar") {
                        transform.position = new Vector3(PortTp.transform.position.x * 1.3125f, transform.position.y, transform.position.z);
                    }
                    ind = 3;
                break;
                case 3:

                    if (TTroc < 1f) {
                        TTroc += Time.deltaTime;
                    } else {
                        Stop = false;
                        ind = 1;
                        Telep = false;
                    }
                break;
            }
        }

        if(gameObject.tag == "Sair") {
            Sair();
        }

        if(gameObject.tag == "Entrar") {
            Entrar();
        }

        if(gameObject.tag == "HorarioAula" || gameObject.tag == "InterAula" || Stop) {
            vel = 0f;
        } else {
            vel = velMax;
            transform.position += transform.forward * vel * Time.deltaTime;
            CDis = Vector3.Distance(transform.position, Alvo.transform.position);
            transform.LookAt(Alvo.transform);
        }

        if (gameObject.tag == "InterAula") {

            if (TTroc > -0.3f) {
                TTroc -= Time.deltaTime;
            } else {
                transform.position = new Vector3( 5f, transform.position.y, transform.position.z);
            }
        }
    }
}