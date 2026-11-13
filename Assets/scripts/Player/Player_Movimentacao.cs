using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Movimentacao : MonoBehaviour {

    //Player
    private Player_Camera CM;
    private Player_Sons   PS;
    private bool Des = false;

    private Rigidbody rb;

    // 8 direções
    private float ang = 0f;         // Angulo que o player ta olhando
    public Transform PP2;           // Direção que o player anda depois de girar

    // Som Passos
    private float TimerPasso = 0f;

    void Start() {
        rb = gameObject.GetComponent<Rigidbody>();
        CM = GetComponent<Player_Camera>();
        PS = GetComponent<Player_Sons>();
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
            rb.MovePosition(rb.position + Dir.normalized * 6 * Time.deltaTime);
            SomPassos(true);
        } else {
            SomPassos(false);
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

    private void SomPassos(bool andando) {
        if (andando) {
            if (TimerPasso >= 0.25f) {
                TimerPasso = 0f;
                PS.TocarEfeito("Passos");
            } else {
                TimerPasso += Time.deltaTime;
            }
        } else {
            TimerPasso = 0f;
        }
    }

    void Update() {
        if(!Des) {
            OitoDir();
        }
    }

    public bool getDes() {
        return Des;
    }
    public void setDes(bool NewDes) {
        Des = NewDes;
    }
}