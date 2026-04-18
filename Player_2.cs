using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_2 : MonoBehaviour {

    //Player
    public World_Control WCtr;
    public float vel;
    public bool Des = false;

    public Animator anim;
    public Rigidbody rb;
    public SpriteRenderer sr;

    //NPC
    public CanvasGroup cg;
    public int Id_Fls = 0;

    public TMP_Text FlN;
    public TMP_Text FlNB;
    public TMP_Text FlT;
    public TMP_Text FlTB;
    public Image FlFd;
    public Image FlBo;
    public Image FlIm;

    //camera
    public float Rot = 45f;
    public float RotVel = 360f;
    public float PPRY;
    private Quaternion PPR;
    public GameObject PP;
    public Transform PP2;

    //ajustar camera
    public GameObject Cam;
    public Transform LaserCam;
    public float laserDis2 = 0.8f;
    public float DHit;

    //Detectar
    public bool PoArea = false;
    public bool Conver = false;
    public bool carregar = false;
    public bool Contar = false;
    public bool Falar = false;
    public bool AnArea = false;
    public bool Eleva = false;

    public bool Tp = false;
    public bool Fl = false;
    public bool Mv = false;
    
    public float Tlo = 1f;
    public float Tfl = 1f;
    public float Tmv = 1f;

    public float ObjVetX;
    public float ObjVetY;
    public float ObjVetZ;
    public string ObjNam = "";
    public string NpcNam = "";
    public int ObjHie = -1;
    public Image ImLo;

    public CanvasGroup EscAndar;
    public GameObject[] EscBotao = new GameObject[6];
    public int SwtMv = 0;
    public int EscAndarX = 0;
    public int EscAndarY = 0;
    public int NewAndar = 0;

    //Corredor
    public bool Corredor = true;

    //correr
    private bool CorOn;
    private bool EneOn;
    public GameObject progCorOb;
    public Slider progCor;

    //8 direções
    public Transform direc;

    void Start() {
        rb = gameObject.GetComponent<Rigidbody>();
        PPR = PP.transform.rotation;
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
            } else if (PArea.tag == "PortaDeAndar") {

                AnArea = true;

            } else if (PArea.tag == "NPC") {

                Conver = true;

                NpcNam = PArea.name;
            }
        }
    }

    void OnTriggerExit(Collider PArea) {
        if (PArea != null) {

            if (PArea.tag == "Porta") {
                //Fazer Botao sumir

                PoArea = false;
            } else if (PArea.tag == "PortaDeAndar") {

                AnArea = false;

            } else if (PArea.tag == "NPC") {

                Conver = false;
                Falar = false;
            }
        }
    }

    private void Girar() {
        PP.transform.rotation = Quaternion.RotateTowards(PP.transform.rotation, PPR, RotVel * Time.deltaTime);
        
        if (Input.GetKeyDown("q")) {
            PPR *= Quaternion.Euler(0, -Rot, 0);
        }

        if (Input.GetKeyDown("e")) {
            PPR *= Quaternion.Euler(0, Rot, 0);
        }
    }

    private void AjustarCam() {
        Ray ray = new Ray(LaserCam.position, -LaserCam.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, laserDis2)) {
            DHit = hit.distance;
        } else {
            DHit = laserDis2;
        }

        Cam.transform.localPosition = new Vector3(0, 0, (-DHit/5)+0.1f);
        Cam.transform.localEulerAngles = new Vector3(90 - 75 * (DHit/5), 0, 0);
    }

    private void Correr() {
        if (EneOn) {
            if(Input.GetKey("c")) {
                vel = 10;
                progCorOb.SetActive(true);
                CorOn = true;
            } else {
                vel = 4;
                if (progCor.value == progCor.maxValue) {
                    progCorOb.SetActive(false);
                }
                CorOn = false;
            }
        } else {
            vel = 3;
            if (progCor.value == progCor.maxValue) {
                progCorOb.SetActive(false);
            }
            CorOn = false;
        }

        if (CorOn) {
            progCor.value -= Time.deltaTime * 20;
        } else {
            progCor.value += Time.deltaTime * 35;
        }

        if (progCor.value <= 0) {
            EneOn = false;
        } else {
            if (progCor.value == progCor.maxValue) {
                EneOn = true;
            }
        }
    }

    private void OitoDir() {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        float a;
        Vector3 Dir = PP2.forward;
        Dir.y = 0;
        if(x != 0 || y != 0) {
            rb.MovePosition(rb.position + Dir.normalized * vel * Time.deltaTime);
        }

        if (x == 0 && y < 0) {
            a = 180 + PPRY;
            direc.rotation = Quaternion.Euler(0, a, 0);
        }
        if (x > 0 && y < 0) {
            a = 135 + PPRY;
            direc.rotation = Quaternion.Euler(0, a, 0);
        }
        if (x > 0 && y == 0) {
            a = 90 + PPRY;
            direc.rotation = Quaternion.Euler(0, a, 0);
        }
        if (x > 0 && y > 0) {
            a = 45 + PPRY;
            direc.rotation = Quaternion.Euler(0, a, 0);
        }
        if (x == 0 && y > 0) {
            a = 0 + PPRY;
            direc.rotation = Quaternion.Euler(0, a, 0);
        }
        if (x < 0 && y > 0) {
            a = 315 + PPRY;
            direc.rotation = Quaternion.Euler(0, a, 0);
        }
        if (x < 0 && y == 0) {
            a = 270 + PPRY;
            direc.rotation = Quaternion.Euler(0, a, 0);
        }
        if (x < 0 && y < 0) {
            a = 225 + PPRY;
            direc.rotation = Quaternion.Euler(0, a, 0);
        }
    }

    private void ResetLayers() {
            anim.SetLayerWeight(0, 0);
            anim.SetLayerWeight(1, 0);
            anim.SetLayerWeight(2, 0);
            anim.SetLayerWeight(3, 0);
            anim.SetLayerWeight(4, 0);
    }

    private void Anim() {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        
        if (x != 0 && x < 0) {
            sr.flipX = true;
        } else if (x != 0 && x > 0) {
            sr.flipX = false;
        }

        if (x == 0 && y < 0) {
            ResetLayers();
            anim.SetLayerWeight(0, 1);
        }
        if (x != 0 && y < 0) {
            ResetLayers();
            anim.SetLayerWeight(1, 1);
        }
        if (x != 0 && y == 0) {
            ResetLayers();
            anim.SetLayerWeight(2, 1);
        }
        if (x != 0 && y > 0) {
            ResetLayers();
            anim.SetLayerWeight(3, 1);
        }
        if (x == 0 && y > 0) {
            ResetLayers();
            anim.SetLayerWeight(4, 1);
        }

        if (x != 0 || y != 0) {
            anim.SetBool("Walking", true);
        } else {
            anim.SetBool("Walking", false);
        }
    }

    void Update() {
        AjustarCam();
        cg.alpha = Tfl / 0.35f;

        PPRY = PP.transform.rotation.eulerAngles.y;
        Vector3 castPos = transform.position;
        castPos.y += 1;

        if (PoArea) {
            if (Input.GetKeyDown("f")) {
                carregar = true;
                Tlo = 0;
            }
        }
        
        if (carregar) {
            Des = true;
            float MxTlo = 1.2f;

            if (Contar) {
                if (Tlo >= MxTlo) {

                    if (Corredor) {
                        transform.position = new Vector3(ObjVetX * 1.3125f, ObjVetY - 1.4f, ObjVetZ);
                        Corredor = false;
                    } else {
                        transform.position = new Vector3(ObjVetX * 0.6875f, ObjVetY - 1.4f, ObjVetZ);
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
                    Des = false;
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

        if (Conver) {
            if (Input.GetKeyDown("f")) {
                Falar = true;
                Fl = true;
                Id_Fls = 0;
                Tfl = 0f;
            }
        }

        if (Falar) {
            Conver = false;
            float MxTfl = 0.35f;

            if (Tfl >= MxTfl) {
                if (Input.GetKeyDown("f")) {
                    if (Id_Fls + 1 > WCtr.MxFalas) {
                        Falar = false;
                        Conver = true;
                    } else {
                        Id_Fls++;
                    }
                }
            } else {
                Tfl += Time.deltaTime;
            }

        } else {
            Fl = false;

            if (Tfl <= 0f) {
            } else {
                Tfl -= Time.deltaTime;
            }

        }

        if (AnArea) {
            if (Input.GetKeyDown("f")) {
                Eleva = true;
                Tmv = 0f;
                AnArea = false;
            }
        }

        if (Eleva) {
            Des = true;
            float MxTmv = 1.2f;
            EscAndar.alpha = Tmv / 0.35f;
            Color c2 = ImLo.color;
            c2.a = Tlo / MxTmv;
            ImLo.color = c2;

            switch (SwtMv) {
                case 0:
                    if (Tmv >= MxTmv) {
                        for (int i = 0; i <= 5; i++) {
                            if (i == EscAndarX + (EscAndarY * 2)) {
                                EscBotao[i].SetActive(false);
                            } else {
                                EscBotao[i].SetActive(true);
                            }
                        }

                        if (Input.GetKeyDown("w")) {
                            if (EscAndarY == 2) {
                                EscAndarY = 0;
                            } else {
                                EscAndarY++;
                            }
                        }
                        if (Input.GetKeyDown("s")) {
                            if (EscAndarY == 0) {
                                EscAndarY = 2;
                            } else {
                                EscAndarY--;
                            }
                        }
                        if (Input.GetKeyDown("a")) {
                            if (EscAndarX == 0) {
                                EscAndarX = 1;
                            } else {
                                EscAndarX = 0;
                            }
                        }
                        if (Input.GetKeyDown("d")) {
                            if (EscAndarX == 1) {
                                EscAndarX = 0;
                            } else {
                                EscAndarX = 1;
                            }
                        }

                        if (Input.GetKeyDown("t")) { //Sair
                            Contar = false;
                        }
                        if (Input.GetKeyDown("f")) { //Confirmar
                            NewAndar = EscAndarX + (EscAndarY * 2);
                            SwtMv = 1;
                        }

                        Tmv = MxTmv;
                    } else {
                        Tmv += Time.deltaTime * 2;
                    }
                break;
                case 1:
                    if (Tmv < 0) {
                        Tmv = 0f;
                        SwtMv = 2;
                    } else {
                        Tmv -= Time.deltaTime * 2;
                    }
                break;
                case 2:
                    if (Tlo >= MxTmv) {
                        Tlo = MxTmv;
                        SwtMv = 3;
                    } else {
                        Tlo += Time.deltaTime * 2;
                    }
                break;
                case 3:
                    Mv = true;
                    SwtMv = 4;
                break;
                case 4:
                    if (Tlo <= 0f) {
                        Eleva = false;
                        Des = false;
                        AnArea = true;
                        Tlo = 0f;
                        SwtMv = 0;
                    } else {
                        Tlo -= Time.deltaTime * 2;
                    }
                break;
            }
        }

        if(!Des) {
            Girar();
            Correr();
            OitoDir();
            Anim();
        }
    }
}