using UnityEngine;

public class NPC_Missao : MonoBehaviour {
    public string Nome;
    public Sprite Img;

    public bool Completado = false;
    public bool StartMissao = false;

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
        missao = missoes[Random.Range(0, missoes.Length)];
        agradecimento = agradecimentos[Random.Range(0, agradecimentos.Length)];
    }

    public bool getCompletado() {
        return Completado;
    }
    public void completarMissao() {
        Completado = true;
    }
}
