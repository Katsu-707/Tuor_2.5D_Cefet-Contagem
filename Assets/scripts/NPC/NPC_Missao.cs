using UnityEngine;

public class NPC_Missao : MonoBehaviour {
    private Missoes MS;
    public string Nome;
    public Sprite Img;

    public bool Completado = false;
    public bool StartMissao = false;

    public int missaoEscolhida = -1;

    public string missao;
    private string[] missoes = {
        "aaa",
        "bbb",
        "ccc",
        "ddd",
        "eee"};

    public string agradecimento;
    private string[] agradecimentos = {
        "Muito Obrigado",
        "Valeu demais",
        "Você me ajudou muito",
        "Não fez menos que a obrigação",
        "Você ganhou 5 pontos"};

    void Start() {
        GameObject obj = GameObject.Find("Player");
        MS = obj.GetComponent<Missoes>();
        missao = missoes[Random.Range(0, missoes.Length)];
        agradecimento = agradecimentos[Random.Range(0, agradecimentos.Length)];
    }

    void Update() {
        if (StartMissao && !Completado) {
            MS.setMissao(missaoEscolhida);
            Completado = MS.getCompletado(missaoEscolhida);
        }
        if (Input.GetKey(KeyCode.R) && Completado) {
            StartMissao = false;
            Completado = false;
        }
    }

    public bool getCompletado() {
        return Completado;
    }
    public void completarMissao() {
        Completado = true;
    }
    public void comecouMissao() {
        StartMissao = true;
    }
}
