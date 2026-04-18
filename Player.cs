using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player : MonoBehaviour {

    //Player
    public float vel;
    public bool Des = false;
    public float groundDist;

    public LayerMask terrainLayer;
    public Animator anim;
    public Rigidbody rb;
    public SpriteRenderer sr;

    //NPC
    public bool Fala = false;
    public bool Fala2 = false;
    public bool DesFl = false;
    public bool DesFl2 = false;
    public bool Falas = false;
    public string NPCN = "";
    public TMP_Text FlN;
    public TMP_Text FlNB;
    public TMP_Text FlT;
    public TMP_Text FlTB;
    public Image FlFd;
    public Image FlBo;
    public Image FlIm;
    public float FlTim = 0f;
    public float FlMxTim = 1f;

    public string[] Fls;
    public int IdFls = 1;
    public int MxFls = 0;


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
    public bool carregar = true;
    public bool Contar = true;
    public float ObjVetX;
    public float ObjVetY;
    public float ObjVetZ;
    public string ObjNam = "";
    public Image ImLo;
    public float Tlo = 1f;
    public float MxTlo = 1f;

    //Textos
    public bool TdE = false;
    public TMP_Text Entr;
    public Image Fd;
    public int strswt = 0;
    public float Tim2 = 0f;
    public float Tim = 0f;
    public float MxTim = 2f;
    public float MnTim = 0f;
    public float ExTim = 0f;
    public float ExMxTim = 3f;

    //AndaresExtras
    public GameObject AndEx1;
    public GameObject AndEx2;
    public GameObject AndEx3;
    public GameObject AndEx4;
    public GameObject AndEx5;

    //2° Andar
    public bool And2 = true;

    //correr
    private bool CorOn;
    private bool EneOn;
    public GameObject progCorOb;
    public Slider progCor;

    //8 direções
    public Transform direc;

    //laser
    public GameObject LaserOb;
    public Transform laser;
    public int laserDis = 50;
    public string Tag = "";

    void Start() {
        rb = gameObject.GetComponent<Rigidbody>();
        PPR = PP.transform.rotation;

        TextAsset FlsFile = Resources.Load<TextAsset>("NPC");
        Fls = FlsFile.text.Split('\n');

        AndEx1.SetActive(false);
        AndEx2.SetActive(false);
        AndEx3.SetActive(false);
        AndEx4.SetActive(false);
        AndEx5.SetActive(false);
    }

    public string Hit() {
        Ray ray = new Ray(laser.position, laser.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, laserDis)) {
            LaserOb = hit.collider.gameObject;
            return hit.collider.gameObject.tag;
        } else {
            return ""; 
        }
    }

    private void SumirProgCor() {
        if (progCor.value == progCor.maxValue) {
            progCorOb.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider PArea) {
        if (PArea != null) {

            if (PArea.tag == "NPC") {

                NPCN = PArea.name;
                Fala = true;

            } else if (PArea.tag == "Porta") {

                //Fazer Botao aparecer

                PoArea = true;

                ObjVetX = PArea.transform.position.x;
                ObjVetY = PArea.transform.position.y;
                ObjVetZ = PArea.transform.position.z;
                ObjNam = PArea.name;

            } else if (PArea.tag == "Sala") {

                TdE = true;
                Entr.text = PArea.name;
        
            }
        }
    }

    void OnTriggerStay(Collider PArea) {
        if (PArea != null) {

            if (PArea.tag == "Sala") {

                Transform PivoPai = GameObject.Find("SalasObjs").transform;
                Transform PivoFi = PivoPai.Find(PArea.name + "Ob");

                GameObject obj = PivoFi.gameObject;
                obj.SetActive(true);

            } else if (PArea.tag == "AndaresExtra") {

                for (int i = 1; i <= 5; i++) {
                    if (PArea.name != "AndaresExtra" + i) {
                        switch (i) {
                            case 1:
                                AndEx1.SetActive(true);
                            break;
                            case 2:
                                AndEx2.SetActive(true);
                            break;
                            case 3:
                                AndEx3.SetActive(true);
                            break;
                            case 4:
                                AndEx4.SetActive(true);
                            break;
                            case 5:
                                AndEx5.SetActive(true);
                            break;
                        }
                    }
                }

            }
        }
    }

    void OnTriggerExit(Collider PArea) {
        if (PArea != null) {

            if (PArea != null && PArea.tag == "NPC") {
                NPCN = "";
                Fala2 = false;
                DesFl2 = true;

            } else if (PArea != null && PArea.tag == "Porta") {
                //Fazer Botao sumir

                PoArea = false;

            } else if (PArea != null && PArea.tag == "Sala") {
                Transform PivoPai = GameObject.Find("SalasObjs").transform;
                Transform PivoFi = PivoPai.Find(PArea.name + "Ob");

                TdE = false;

                GameObject obj = PivoFi.gameObject;
                obj.SetActive(false);

            } else if (PArea != null && PArea.tag == "AndaresExtra") {
                AndEx1.SetActive(false);
                AndEx2.SetActive(false);
                AndEx3.SetActive(false);
                AndEx4.SetActive(false);
                AndEx5.SetActive(false);
            }
        }
    }

    private void TextoDeEntrada() {
        switch (strswt) {
            case 0:
                Tim2 += Time.deltaTime;
                if (Tim2 >= 0.8f) {
                    Tim2 = 0f;
                    strswt = 1;
                }
            break;
            case 1:
                Tim += Time.deltaTime;
                if (Tim >= MxTim) {
                    strswt = 2;
                }
            break;
            case 2:
                if (Tim >= MxTim) {
                    Tim = MxTim;
                    ExTim += Time.deltaTime;
                }
                if (ExTim >= ExMxTim) {
                    strswt = 3;
                }
            break;
            case 3:
                if (ExTim >= ExMxTim) {
                    Tim -= Time.deltaTime;
                }
                if (Tim <= MnTim) {
                    strswt = 4;
                }
            break;
            case 4:
                if (Tim <= MnTim) {
                    strswt = 0;
                    TdE = false;
                }
            break;
        }

        Entr.alpha = Tim / MxTim;
        Color c1 = Fd.color;
        c1.a = Tim / MxTim;
        Fd.color = c1;
    }

    private void Conversa() {
        if(Input.GetKeyDown("f")) {
            if (Fala2) {
                if (DesFl) {
                    FlTim = FlMxTim;
                    Fala2 = false;
                }
            } else {
                if (!DesFl) {
                    FlTim = 0;
                    Fala2 = true;
                }
            }
        }


        if(FlTim <= 0) {
            switch (NPCN) {
                case "Alisson":
                    IdFls = 0;
                    MxFls = 5;
                break;

                case "Bibliotecaria":
                    IdFls = 6;
                    MxFls = 11;
                break;

                case "Rafael Diniz":
                    IdFls = 12;
                    MxFls = 13;
                break;

                case "Matheus":
                    IdFls = 14;
                    MxFls = 15;
                break;

                case "Richard":
                    IdFls = 16;
                    MxFls = 17;
                break;

                case "Gustavo":
                    IdFls = 18;
                    MxFls = 19;
                break;
            }
        }


        if (Falas) {
            if (IdFls + 1 == MxFls) {
                DesFl = true;
                Falas = false;
            } else {
                if(Input.GetKeyDown("f")) {
                    IdFls++;
                }
            }
        }


        if (Fala2) {
            if(FlTim < FlMxTim) {
                FlTim += Time.deltaTime;
                DesFl = false;
            } else {
                Falas = true;
            }
        } else {
            if(FlTim > 0) {
                FlTim -= Time.deltaTime;
                DesFl = true;
            } else {
                DesFl = false;
                Falas = false;
                IdFls = 0;
                if (DesFl2) {
                    Fala = false;
                    DesFl2 = false;
                }
            }
        }
    }

    private void Detectar() {
        if(PoArea == true) {
            if(Input.GetKeyDown("f")) {
                carregar = true;
                Contar = true;
                Tlo = 0;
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
                vel = 7;
                progCorOb.SetActive(true);
                CorOn = true;
            } else {
                vel = 3;
                SumirProgCor();
                CorOn = false;
            }
        } else {
            vel = 3;
            SumirProgCor();
            CorOn = false;
        }

        if (CorOn) {
            progCor.value -= Time.deltaTime * 25;
        } else {
            progCor.value += Time.deltaTime * 15;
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

    void Update() {
        Tag = Hit();
        RaycastHit hit;
        PPRY = PP.transform.rotation.eulerAngles.y;
        Vector3 castPos = transform.position;
        castPos.y += 1;

        if (Physics.Raycast(castPos, -transform.up, out hit, Mathf.Infinity, terrainLayer)) {
            if (hit.collider != null) {
                Vector3 movePos = transform.position;
                movePos.y = hit.point.y + groundDist;
                transform.position = movePos;
            }
        }


        FlN.text = NPCN;
        FlNB.text = NPCN;
        FlN.alpha = FlTim / FlMxTim;
        FlNB.alpha = FlTim / FlMxTim;

        FlT.text = Fls[IdFls];
        FlTB.text = Fls[IdFls];
        FlT.alpha = FlTim / FlMxTim;
        FlTB.alpha = FlTim / FlMxTim;

        Color Flc1 = FlFd.color;
        Flc1.a = FlTim / FlMxTim;
        FlFd.color = Flc1;
        FlIm.sprite = Resources.Load<Sprite>("Rosto/" + NPCN + "RS");

        Color Flc2 = FlBo.color;
        Flc2.a = FlTim / FlMxTim;
        FlBo.color = Flc2;

        Color Flc3 = FlIm.color;
        Flc3.a = FlTim / FlMxTim;
        FlIm.color = Flc3;

        if (TdE) {
            TextoDeEntrada();
        } else {
            Tim2 = 0f;
            Tim = 0f;
            ExTim = 0f;
            strswt = 0;
            Entr.alpha = Tim / MxTim;
            Color c = Fd.color;
            c.a = Tim / MxTim;
            Fd.color = c;
        }

        
        if (carregar) {
            Des = true;
            if (Contar) {
                Tlo += Time.deltaTime * 2;
            } else {
                Tlo -= Time.deltaTime * 2;
            }

            if (Tlo > MxTlo) {
                if (And2) {
                    transform.position = new Vector3(ObjVetX * 1.3125f, ObjVetY + 0.5f, ObjVetZ);
                    And2 = false;
                } else {
                    transform.position = new Vector3(ObjVetX * 0.6875f, ObjVetY + 0.5f, ObjVetZ);
                    And2 = true;
                }
                Tlo = MxTlo;
                Contar = false;
            }
            if (Tlo < 0) {
                carregar = false;
                Des = false;
            }
            Color c2 = ImLo.color;
            c2.a = Tlo / MxTlo;
            ImLo.color = c2;
        }

        AjustarCam();

        if(!Des) {
            if (Fala) {
                Conversa();
            }
            Girar();
            Detectar();
            Correr();
            OitoDir();
        }

        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        
        if (x != 0 && x < 0) {
            sr.flipX = true;
        }
        else if (x != 0 && x > 0) {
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

}