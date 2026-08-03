using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Dia_Noite : MonoBehaviour {
    public Camera cam;
    public GameObject LuzSolar;
    public GameObject LuzLunar;

    public float Horas;
    public float Minutos;

    public float angulo = 0f;
    public float velRotate;


    public Material Nuvens;
    public Material NuvensSombra;
    public float velNuvens;


    public Material ceuMaterial;
    public float x;
    public float TopoR;
    public float TopoG;
    public float TopoB;
    public float HorizonteR;
    public float HorizonteG;
    public float HorizonteB;

    void Start() {
    }

    void Update() {
        angulo += velRotate * Time.deltaTime;
        angulo %= 360;
        transform.localRotation = Quaternion.Euler(angulo, 140f, 180f);

        Horas = angulo / 360f * 24f;
        Minutos = Horas * 60f % 60f;

        float LuzAmb = Mathf.Sin((angulo - 90) * Mathf.Deg2Rad) / 4 + 0.5f;
        RenderSettings.ambientLight = new Color(LuzAmb, LuzAmb, LuzAmb);

        if (angulo >= 90 && angulo <= 270) {
            LuzSolar.SetActive(true);
            LuzLunar.SetActive(false);
        } else {
            LuzSolar.SetActive(false);
            LuzLunar.SetActive(true);
        }


        x = Mathf.Sin((angulo - 90) * Mathf.Deg2Rad) / 2 + 0.5f;
        
        TopoR = Mathf.SmoothStep(0f, 0.42f, x);
        TopoG = Mathf.SmoothStep(0f, 0.8f, x);
        TopoB = Mathf.SmoothStep(0f, 1.0f, x);

        if (angulo < 180) {
            if (angulo < 90) {
                HorizonteR = Mathf.SmoothStep(0.00f, 1.00f, x);
                HorizonteG = Mathf.SmoothStep(0.00f, 0.75f, x);
                HorizonteB = Mathf.SmoothStep(0.00f, 0.25f, x);
            } else {
                HorizonteR = Mathf.SmoothStep(1.00f, 0.42f, x);
                HorizonteG = Mathf.SmoothStep(0.75f, 0.80f, x);
                HorizonteB = Mathf.SmoothStep(0.25f, 1.00f, x);
            }
        } else {
            if ( angulo < 270) {
                HorizonteR = Mathf.SmoothStep(0.42f, 1.00f, x);
                HorizonteG = Mathf.SmoothStep(0.80f, 0.75f, x);
                HorizonteB = Mathf.SmoothStep(1.00f, 0.25f, x);
            } else {
                HorizonteR = Mathf.SmoothStep(0.00f, 1.00f, x);
                HorizonteG = Mathf.SmoothStep(0.00f, 0.75f, x);
                HorizonteB = Mathf.SmoothStep(0.00f, 0.25f, x);
            }
        }

        ceuMaterial.SetColor("_CorTopo", new Color(TopoR, TopoG, TopoB, 1));
        ceuMaterial.SetColor("_CorHorizonte", new Color(HorizonteR, HorizonteG, HorizonteB, 1));

        
    
        Vector2 offset1 = Nuvens.GetTextureOffset("_BaseMap");
        offset1.x = Mathf.Repeat(offset1.x + velNuvens * Time.deltaTime, 1f);
        Nuvens.SetTextureOffset("_BaseMap", offset1);
        Vector2 offset2 = NuvensSombra.GetTextureOffset("_BaseMap");
        offset2.x = Mathf.Repeat(offset2.x + velNuvens * Time.deltaTime, 1f);
        NuvensSombra.SetTextureOffset("_BaseMap", offset2);
    }
}