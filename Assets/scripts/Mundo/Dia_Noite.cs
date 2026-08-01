using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Dia_Noite : MonoBehaviour {
    public Camera cam;

    public float Horas;
    public float Minutos;

    public float angulo = 0f;
    public float velRotate;

    void Start() {
    }

    void Update() {
        angulo += velRotate * Time.deltaTime;
        angulo %= 360;
        transform.localRotation = Quaternion.Euler(angulo, 140f, 0f);

        Horas = angulo / 360f * 24f;
        Minutos = Horas * 60f % 60f;

        if (Horas >= 18f || Horas <= 6f) {
            Camera.main.backgroundColor = new Color(0f, 0f, 0f);
        } else {
            Camera.main.backgroundColor = new Color(0.43f, 0.8f, 1f);
        }
    }
}