using UnityEngine;

public class RenderizarObj : MonoBehaviour {
    private GameObject Player;
    private Player_Configuracoes PC;

    public GameObject[][] ConjSalas = new GameObject[5][];

    void Start() {
        Player = GameObject.Find("Player").gameObject;
        PC = Player.GetComponent<Player_Configuracoes>();

        for (int i = 0; i < 5; i++) {
            Transform conj = transform.GetChild(i);
            ConjSalas[i] = new GameObject[conj.childCount];

            for (int j = 0; j < ConjSalas[i].Length; j++) {
                ConjSalas[i][j] = conj.GetChild(j).gameObject;
            }
        }

        Debug.Log("eu: ");
    }

    void Update() {
        for (int i = 0; i < 5; i++) {
            for (int j = 0; j < ConjSalas[i].Length; j++) {

                float Dis = Vector3.Distance(ConjSalas[i][j].transform.position, Player.transform.position);
                if (Dis > 15) {
                    ConjSalas[i][j].SetActive(false);
                } else {
                    ConjSalas[i][j].SetActive(true);
                }
            }
        }
    }
}