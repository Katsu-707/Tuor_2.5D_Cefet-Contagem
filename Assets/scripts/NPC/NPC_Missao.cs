using UnityEngine;

public class NPC_Missao : MonoBehaviour {
    private Missoes MS;

    public bool Completado = false;
    public bool StartMissao = false;

    public int missaoEscolhida;

    public string missao;
    private string[] missoes = {
        "Pode me ajudar a ajustar o nivel de ph destas misturas por favor",
        "Alguns desses resistores queimaram, pode descobrir pra mim quais deles entraram em curto",
        "Consegue me ajudar a encaixar as peças desse pc, pode deixar o resto das conexões comigo"};

    public string agradecimento;
    private string[] agradecimentos = {
        "Muito Obrigado",
        "Valeu demais",
        "Você me ajudou muito",
        "Você ganhou 5 pontos"};

    void Start() {
        GameObject obj = GameObject.Find("Player");
        MS = obj.GetComponent<Missoes>();
        missao = missoes[missaoEscolhida];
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
