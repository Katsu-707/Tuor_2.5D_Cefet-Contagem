using UnityEngine;

public class RenderizarLuz : MonoBehaviour {
    private Player_Configuracoes PC;

    private GameObject Player;
    private Light Luz;

    void Start() {
        Player = GameObject.Find("Player").gameObject;
        PC = Player.GetComponent<Player_Configuracoes>();

        Luz = GetComponent<Light>();
    }

    void Update() {
        float Dis = Vector3.Distance(transform.position, Player.transform.position);

        //Pega o valor que o Script defini como limite e usa
        if (Dis > PC.getDisRender()) {
            Luz.enabled = false;
        } else {
            Luz.enabled = true;
        }
    }
}