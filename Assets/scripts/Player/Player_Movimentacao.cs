using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Movimentacao : MonoBehaviour {

    //Player
    private Player_Camera playCam;
    private float vel;
    private bool Des = false;

    private Rigidbody rb;

    //correr
    private bool CorOn;
    private bool EneOn;
    public GameObject progCorOb;
    public Slider progCor;

    //8 direções
    private float PPRY;
    public Transform PP2;           // Direção que o player anda depois de girar
    public Transform direc;

    void Start() {
        rb = gameObject.GetComponent<Rigidbody>();
        playCam = GetComponent<Player_Camera>();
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

    void Update() {
        if(!Des) {
            Correr();
            OitoDir();
        }
        
        PPRY = playCam.getPP().transform.rotation.eulerAngles.y;
        Vector3 castPos = transform.position;
        castPos.y += 1;
    }
}