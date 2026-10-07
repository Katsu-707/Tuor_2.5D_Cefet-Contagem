using UnityEngine;

public class SistemaDeLuzes : MonoBehaviour {
    //Scripts
    //private World_Render WR;

    //Luzes
    private GameObject Luzes;
    private bool OnLuzes = false;
    private string Lugar;
    
    public Material Lampada;

    void Start() {
    }

    void Update() {
        if (OnLuzes) {
            Luzes.SetActive(true);
            Lampada.EnableKeyword("_EMISSION");
            Lampada.SetColor("_BaseColor", new Color(0f, 0f, 0f));
        } else {
            Luzes.SetActive(false);
            Lampada.DisableKeyword("_EMISSION");
            Lampada.SetColor("_BaseColor", new Color(0.9f, 0.9f, 0.9f));
        }
    }

    public void AltHorario(bool onoff) {
        OnLuzes = onoff;
    }

    public void AltLuzes(string lugar, int Andar) {
        Luzes = EncontrarObj(lugar, Andar);
    }

    public GameObject EncontrarObj(string lugar, int Andar) {
        GameObject objTri = GameObject.Find("OBJs_" + Andar + "°Andar");
        GameObject objBis = objTri.transform.Find("SalasObjs").gameObject;
        GameObject objAvo = objBis.transform.Find(lugar).gameObject;
        GameObject objPai = objAvo.transform.Find("Objs").gameObject;
        GameObject objFlh = objPai.transform.Find("Luzes").gameObject;
        return objFlh;
    }
}