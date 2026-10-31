using UnityEngine;

public class DesabilitadorDistancia : MonoBehaviour {
    private Player_Configuracoes PC;

    private GameObject Player;
    public Component Comp;
    public float BonusDis = 0f;

    void Start() {
        Player = GameObject.Find("Player").gameObject;
        PC = Player.GetComponent<Player_Configuracoes>();
    }

    void Update() {
        float Dis = Vector3.Distance(transform.position, Player.transform.position);

        //Pega o valor que o Script defini como limite e usa
        if (Dis < PC.getDisRender() + BonusDis) {
            if (Comp is Behaviour b)
                b.enabled = true;
            else if (Comp is Renderer r)
                r.enabled = true;
            else if (Comp is Collider c)
                c.enabled = true;

        } else {
            if (Comp is Behaviour b)
                b.enabled = false;
            else if (Comp is Renderer r)
                r.enabled = false;
            else if (Comp is Collider c)
                c.enabled = false;
        }
    }
}