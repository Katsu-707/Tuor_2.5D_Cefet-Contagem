using UnityEngine;

public class SistemaDeLuzes : MonoBehaviour {
    //Scripts
    private World_Render WR;

    //Luzes
    private GameObject Luzes;
    private bool OnLuzes = false;
    private string Lugar;
    private bool Troca = false;

    void Start() {
        //WR = GetComponent<World_Render>();
        //AltLuzes("Sala-CorLuz", WR.getAndar());
    }

    void Update() {
        if (Troca) {
            Luzes.SetActive(OnLuzes);
            Troca = false;
        }
    }

    public void AltHorario(bool onoff) {
        OnLuzes = onoff;
        Troca = true;
    }

    public void AltLuzes(string lugar, int Andar) {
        Luzes = EncontrarObj(lugar, Andar);
        Troca = true;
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