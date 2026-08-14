using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Dia_Noite : MonoBehaviour {
    //Scripts
    public SistemaDeLuzes SL;

    //Astros
    public GameObject LuzSolar;
    public GameObject LuzLunar;

    public float Horas;
    public float Minutos;

    public float angulo = 0f;
    public float velRotate;

    //Nuvens
    public GameObject ObjNuvens;
    public Material Nuvens;
    private Material NuvensCopia;

    public GameObject ObjNuvensSombra;
    public Material NuvensSombra;
    private Material NuvensSombraCopia;

    public float velNuvens;
    public float corNuvens;

    //Céu
    public GameObject ObjCeu;
    public Material ceuMaterial;
    private Material ceuMaterialCopia;

    public float x;
    public AnimationCurve TopoR;
    public AnimationCurve TopoG;
    public AnimationCurve TopoB;
    public AnimationCurve HorizonteR;
    public AnimationCurve HorizonteG;
    public AnimationCurve HorizonteB;

    //Rélogio
    public TMP_Text Horario1;
    public TMP_Text Horario1Borda;

    public TMP_Text Horario2;
    public TMP_Text Horario2Borda;

    public Image barra1;
    public Image barra2;

    void Start() {
        NuvensCopia = new Material(Nuvens);
        NuvensSombraCopia = new Material(NuvensSombra);
        ceuMaterialCopia = new Material(ceuMaterial);

        ObjNuvens.GetComponent<Renderer>().material = NuvensCopia;
        ObjNuvensSombra.GetComponent<Renderer>().material = NuvensSombraCopia;
        ObjCeu.GetComponent<Renderer>().material = ceuMaterialCopia;
    }

    void Update() {
        //Rélogio_1 do Player
        Horario1.text = $"{(int)Horas:00}:{(int)Minutos:00}";
        Horario1Borda.text = $"{(int)Horas:00}:{(int)Minutos:00}";
        barra1.fillAmount = ((Horas - 7.33333f) / (17.5f - 7.33333f)) * 0.8f + 0.1f;
        
        //Rélogio_2 do Player
        Horario2.text = $"{(int)Horas:00}:{(int)Minutos:00}";
        Horario2Borda.text = $"{(int)Horas:00}:{(int)Minutos:00}";
        
        if (Horas < 12.66667f) {
            // horarios 1, 2 e 3
            barra2.fillAmount = Mathf.Lerp(
                0.0f, 0.5075f, (Horas - 7.33333f) / (12.66667f - 7.33333f));
        } else if (Horas >= 12.66667f && Horas < 14.0f) {
            // Intervalo
            barra2.fillAmount = Mathf.Lerp(
                0.5237726f, 0.6520f, (Horas - 12.66667f) / (14.0f - 12.66667f));
        } else if (Horas >= 14.0f) {
            // horarios 4 e 5
            barra2.fillAmount = Mathf.Lerp(
                0.6665f, 1f, (Horas - 14.0f) / (17.5f - 14.0f));
        }

        //Ligar e desligar as luzes
        if (angulo >= 90 && angulo <= 270) {
            SL.AltHorario(false);
        } else {
            SL.AltHorario(true);
        }

        //Gira o sol, Lua e as luzes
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

        //troca de cor do céu
        x = Mathf.Sin((angulo - 90) * Mathf.Deg2Rad) / 2 + 0.5f;
        
        float Tr = TopoR.Evaluate(x);
        float Tg = TopoG.Evaluate(x);
        float Tb = TopoB.Evaluate(x);
        ceuMaterialCopia.SetColor("_CorTopo", new Color(Tr, Tg, Tb, 1));

        float Hr = HorizonteR.Evaluate(x);
        float Hg = HorizonteG.Evaluate(x);
        float Hb = HorizonteB.Evaluate(x);
        ceuMaterialCopia.SetColor("_CorHorizonte", new Color(Hr, Hg, Hb, 1));

        //Move as nuvens e troca sua cor
        Vector2 offset1 = NuvensCopia.GetTextureOffset("_BaseMap");
        offset1.x = Mathf.Repeat(offset1.x + velNuvens * Time.deltaTime, 1f);
        NuvensCopia.SetTextureOffset("_BaseMap", offset1);
        Vector2 offset2 = NuvensSombraCopia.GetTextureOffset("_BaseMap");
        offset2.x = Mathf.Repeat(offset2.x + velNuvens * Time.deltaTime, 1f);
        NuvensSombraCopia.SetTextureOffset("_BaseMap", offset2);
        
        NuvensCopia.SetColor("_BaseColor", new Color(
            Mathf.SmoothStep(0.10f, 1.00f, x),
            Mathf.SmoothStep(0.10f, 1.00f, x),
            Mathf.SmoothStep(0.15f, 1.00f, x), 1f));
    }
}