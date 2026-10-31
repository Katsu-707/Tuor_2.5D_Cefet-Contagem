using UnityEngine;

public class DesabilitadorLugar : MonoBehaviour {
    private World_Render WR;

    public Component[] Comp;
    private bool UltimaVer = true;

    void Start() {
        GameObject obj = GameObject.Find("World_Render").gameObject;
        WR = obj.GetComponent<World_Render>();
    }

    public void HabilitarObj(bool Habilitar) {
        for (int i = 0; i < Comp.Length; i++) {
            if (Comp[i] is Behaviour b)
                b.enabled = Habilitar;
            else if (Comp[i] is Renderer r)
                r.enabled = Habilitar;
            else if (Comp[i] is Collider c)
                c.enabled = Habilitar;
        }
    }

    void Update() {
        if (UltimaVer != WR.getCorredor()) {
            UltimaVer = WR.getCorredor();
            HabilitarObj(UltimaVer);
        }
    }
}