using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Movimentacao : MonoBehaviour {

    //Player
    private Player_Camera CM;
    private float vel;
    private bool Des = false;
    private bool ResetPos = false;

    private Rigidbody rb;

    //correr
    private bool CorOn;
    private bool EneOn;
    public GameObject progCorOb;
    public Slider progCor;

    //8 direções
    private float ang = 0f;         // Angulo que o player ta olhando
    public Transform PP2;           // Direção que o player anda depois de girar

    void Start() {
        rb = gameObject.GetComponent<Rigidbody>();
        CM = GetComponent<Player_Camera>();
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
        float PPRY = CM.getPPRY();
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        Vector3 Dir = PP2.forward;
        Dir.y = 0;

        if (x < 0 && y < 0) {
            ang = 225;
        }
        if (x < 0 && y == 0) {
            ang = 270;
        }
        if (x < 0 && y > 0) {
            ang = 315;
        }

        if (x == 0 && y < 0) {
            ang = 180;
        }
        if(x != 0 || y != 0) {
            rb.MovePosition(rb.position + Dir.normalized * vel * Time.deltaTime);
        }
        if (x == 0 && y > 0) {
            ang = 0;
        }

        if (x > 0 && y < 0) {
            ang = 135;
        }
        if (x > 0 && y == 0) {
            ang = 90;
        }
        if (x > 0 && y > 0) {
            ang = 45;
        }

        PP2.rotation = Quaternion.Euler(0, ang + PPRY, 0);
    }

    void Update() {
        if(!Des) {
            Correr();
            OitoDir();

            //reseta a posicao do player
            if(Input.GetKey(KeyCode.U) && Input.GetKey(KeyCode.I) && Input.GetKey(KeyCode.O)) {
                if (ResetPos) {
                    ResetPos = false;

                    for (int i = 0; i <= 9; i++) {
                        if (Input.GetKey(KeyCode.Alpha0 + i) || Input.GetKey(KeyCode.Keypad0 + i)) {
                            rb.constraints = RigidbodyConstraints.FreezePositionY |
                                             RigidbodyConstraints.FreezeRotationX |
                                             RigidbodyConstraints.FreezeRotationY |
                                             RigidbodyConstraints.FreezeRotationZ;
                            transform.position = new Vector3(0, i * 8 + 4f, 0);
                        }
                    }
                }
            } else {
                rb.constraints &= ~RigidbodyConstraints.FreezePositionY;
                ResetPos = true;
            }
        }
    }

    public bool getDes() {
        return Des;
    }
    public void setDes(bool NewDes) {
        Des = NewDes;
    }
}