using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Camera : MonoBehaviour {

    //Player
    private bool Des = false;

    //camera
    private float PPRY;
    private float Rot = 45f;
    private float RotVel = 360f;
    private Quaternion PPR;         // Variavel que define a rotação do pivo
    public GameObject PP;           // Pivo que vai girar

    //ajustar camera
    public GameObject Cam;
    public Transform LaserCam;
    public LayerMask LaserMask;
    public float laserDis2 = 1.75f;
    private float DHit;

    void Start() {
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

        if (Physics.Raycast(ray, out hit, laserDis2, LaserMask)) {
            DHit = hit.distance;
        } else {
            DHit = laserDis2;
        }

        Cam.transform.localPosition = new Vector3(0, 0, -DHit + 0.05f);
    }

    void Update() {
        AjustarCam();
        PPRY = PP.transform.rotation.eulerAngles.y;
        Vector3 castPos = transform.position;
        castPos.y += 1;

        if(!Des) {
            Girar();
        }
    }

    public bool getDes() {
        return Des;
    }
    public void setDes(bool NewDes) {
        Des = NewDes;
    }
    public float getPPRY() {
        return PPRY;
    }
}