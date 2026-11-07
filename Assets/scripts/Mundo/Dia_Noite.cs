using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Dia_Noite : MonoBehaviour {
    // Scripts
    public SistemaDeLuzes SL;

    // Astros
    public GameObject LuzSolar;
    public GameObject LuzLunar;

    private float Horas;
    private float Minutos;

    public float angulo = 0f;
    public float velRotate;

    // Nuvens
    public GameObject ObjNuvens;
    public Material Nuvens;
    private Material NuvensCopia;

    private float velNuvens = 0.002f;
    private float corNuvens;

    // Céu
    public GameObject ObjCeu;
    public Material ceuMaterial;
    private Material ceuMaterialCopia;

    private float x;
    public AnimationCurve TopoR;
    public AnimationCurve TopoG;
    public AnimationCurve TopoB;
    public AnimationCurve HorizonteR;
    public AnimationCurve HorizonteG;
    public AnimationCurve HorizonteB;

    // Árvores
    public AnimationCurve CorArv_R;
    public AnimationCurve CorArv_G;
    public AnimationCurve CorArv_B;
    private float[] ArvCores = new float[3];

    // Player
    public AnimationCurve CorPlayer_RG;
    public AnimationCurve CorPlayer_B;
    public SpriteRenderer SpritePlayer;

    // Rélogio
    public TMP_Text Horario1;
    public TMP_Text Horario1Borda;

    public TMP_Text Horario2;
    public TMP_Text Horario2Borda;

    public Image ponteiro1;
    public Image ponteiro2;
    public Image barra2;

    // SkyBox
    public GameObject SB_Dia_0;
    public GameObject SB_Dia_1;
    public GameObject SB_Noite_0;
    public GameObject SB_Noite_1;
    
    public AnimationCurve CorSkyBox_RG;
    public AnimationCurve CorSkyBox_B;
    
    public Material SB_0;
    public Material SB_1;
    private Material SB_0_Copia;
    private Material SB_1_Copia;

    void Start() {
        NuvensCopia = new Material(Nuvens);
        ceuMaterialCopia = new Material(ceuMaterial);
        SB_0_Copia = new Material(SB_0);
        SB_1_Copia = new Material(SB_1);

        ObjNuvens.GetComponent<Renderer>().material = NuvensCopia;
        ObjCeu.GetComponent<Renderer>().material = ceuMaterialCopia;
        SB_Dia_0.GetComponent<Renderer>().material = SB_0_Copia;
        SB_Dia_1.GetComponent<Renderer>().material = SB_1_Copia;
    }

    void Update() {
        // Rélogio_1 do Player
        Horario1.text = $"{(int)Horas:00}:{(int)Minutos:00}";
        Horario1Borda.text = $"{(int)Horas:00}:{(int)Minutos:00}";
        ponteiro1.rectTransform.localRotation = Quaternion.Euler(0, 0, -(Horas / 2 * 360));
        ponteiro2.rectTransform.localRotation = Quaternion.Euler(0, 0, -(Horas / 12 * 360));
        
        // Rélogio_2 do Player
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

        // Alterar a cor das arvores
        float y = angulo/360;
        ArvCores[0] = CorArv_R.Evaluate(y);
        ArvCores[1] = CorArv_G.Evaluate(y);
        ArvCores[2] = CorArv_B.Evaluate(y);

        // Alterar a cor do Player
        float PlCor_RG = CorPlayer_RG.Evaluate(y);
        float PlCor_B = CorPlayer_B.Evaluate(y);
        SpritePlayer.color = new Color(PlCor_RG, PlCor_RG, PlCor_B, 1f);

        // Altera a cor do SkyBox
        float SB_rg = CorSkyBox_RG.Evaluate(y);
        float SB_b = CorSkyBox_B.Evaluate(y);
        SB_0_Copia.SetColor("_BaseColor", new Color(SB_rg, SB_rg, SB_b, 1));
        SB_1_Copia.SetColor("_BaseColor", new Color(SB_rg, SB_rg, SB_b, 1));

        // Ligar e desligar as luzes
        if (angulo >= 90 && angulo <= 270) {
            SL.AltHorario(false);
            LuzSolar.SetActive(true);
            LuzLunar.SetActive(false);
            SB_Noite_0.SetActive(false);
            SB_Noite_1.SetActive(false);
        } else {
            SL.AltHorario(true);
            LuzSolar.SetActive(false);
            LuzLunar.SetActive(true);
            SB_Noite_0.SetActive(true);
            SB_Noite_1.SetActive(true);
        }

        // Gira o sol, Lua e as luzes
        angulo += velRotate * Time.deltaTime;
        angulo %= 360;
        transform.localRotation = Quaternion.Euler(angulo, 140f, 180f);

        Horas = angulo / 360f * 24f;
        Minutos = Horas * 60f % 60f;

        float LuzAmb = Mathf.Sin((angulo - 90) * Mathf.Deg2Rad) / 4 + 0.5f;
        RenderSettings.ambientLight = new Color(LuzAmb, LuzAmb, LuzAmb);

        // Troca de cor do céu
        x = Mathf.Sin((angulo - 90) * Mathf.Deg2Rad) / 2 + 0.5f;
        
        float Tr = TopoR.Evaluate(x);
        float Tg = TopoG.Evaluate(x);
        float Tb = TopoB.Evaluate(x);
        ceuMaterialCopia.SetColor("_CorTopo", new Color(Tr, Tg, Tb, 1));

        float Hr = HorizonteR.Evaluate(x);
        float Hg = HorizonteG.Evaluate(x);
        float Hb = HorizonteB.Evaluate(x);
        ceuMaterialCopia.SetColor("_CorHorizonte", new Color(Hr, Hg, Hb, 1));

        // Move as nuvens e troca sua cor
        Vector2 offset1 = NuvensCopia.GetTextureOffset("_BaseMap");
        offset1.x = Mathf.Repeat(offset1.x + velNuvens * Time.deltaTime, 1f);
        NuvensCopia.SetTextureOffset("_BaseMap", offset1);
        
        NuvensCopia.SetColor("_BaseColor", new Color(
            Mathf.SmoothStep(0.10f, 1.00f, x),
            Mathf.SmoothStep(0.10f, 1.00f, x),
            Mathf.SmoothStep(0.15f, 1.00f, x), 1f));
    }

    public float[] getCoresArv() {
        return ArvCores;
    }
}