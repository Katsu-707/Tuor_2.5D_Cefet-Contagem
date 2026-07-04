using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Camera : MonoBehaviour {

    //Player
    private bool Des = false;

    //camera
    private float Rot = 45f;
    private float RotVel = 360f;
    private Quaternion PPR;         // Variavel que define a rotação do pivo
    public GameObject PP;           // Pivo que vai girar

    //ajustar camera
    public GameObject Cam;
    public Transform LaserCam;
    private float laserDis2 = 0.8f;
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

        if (Physics.Raycast(ray, out hit, laserDis2)) {
            DHit = hit.distance;
        } else {
            DHit = laserDis2;
        }

        Cam.transform.localPosition = new Vector3(0, 0, (-DHit/5)+0.1f);
        //Cam.transform.localEulerAngles = new Vector3(90 - 75 * (DHit/5), 0, 0);
    }

    public GameObject getPP() {
        return PP;
    }

    void Update() {
        AjustarCam();
        if(!Des) {
            Girar();
        }
    }
}