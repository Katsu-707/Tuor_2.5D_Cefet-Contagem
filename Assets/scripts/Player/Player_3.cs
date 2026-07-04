using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_3 : MonoBehaviour {

    //Player
        //public World_Control WCtr;
    public float vel;
    public bool Des = false;

    public Animator anim;
    public Rigidbody rb;
    public SpriteRenderer sr;

    //camera
    public float Rot = 45f;
    public float RotVel = 360f;
    public float PPRY;
    private Quaternion PPR;         // Variavel que define a rotação do pivo
    public GameObject PP;           // Pivo que vai girar
    public Transform PP2;           // Direção que o player anda depois de girar

    //ajustar camera
    public GameObject Cam;
    public Transform LaserCam;
    public float laserDis2 = 0.8f;
    public float DHit;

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

    private void Girar() {
        PP.transform.rotation = Quaternion.RotateTowards(PP.transform.rotation, PPR, RotVel * Time.deltaTime);
        
        if (Input.GetKeyDown(KeyCode.Q)) {
            PPR *= Quaternion.Euler(0, -Rot, 0);
        }
        if (Input.GetKeyDown(KeyCode.E)) {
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
        //Cam.transform.localEulerAngles = new Vector3(90 - 75 * (DHit/5), 0, 0);
    }

    private void Correr() {
        if (EneOn) {
            if(Input.GetKey(KeyCode.C)) {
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
            progCor.value -= Time.deltaTime * 15;
        } else {
            progCor.value += Time.deltaTime * 50;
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
        if(!Des) {
            Girar();
            Correr();
            OitoDir();
            Anim();
        }

        PPRY = PP.transform.rotation.eulerAngles.y;
        Vector3 castPos = transform.position;
        castPos.y += 1;
    }
}