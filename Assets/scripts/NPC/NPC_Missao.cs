using UnityEngine;

public class NPC_Missao : MonoBehaviour {
    private Missoes MS;

    private bool Completado = false;
    private bool StartMissao = false;
    private bool AtivarMissao = false;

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

    public GameObject Timer;
    public SpriteRenderer SpriteTimer;
    public Sprite[] ProgTimer = new Sprite[8];
    private int Id_Timer = 0;
    private float cooldownTimer = 0f;
    private float MxCooldownTimer = 12f;

    void Start() {
        GameObject obj = GameObject.Find("Player");
        MS = obj.GetComponent<Missoes>();
        missao = missoes[missaoEscolhida];
        agradecimento = agradecimentos[Random.Range(0, agradecimentos.Length)];
    }

    void Update() {
        if (StartMissao && !Completado) {
            if (!AtivarMissao) {
                MS.setMissao(missaoEscolhida);
                AtivarMissao = true;
            }

            Completado = MS.FimMissao();
        }
        if (Completado) {
            Timer.SetActive(true);
            if (Id_Timer < 8) {
                SpriteTimer.sprite = ProgTimer[Id_Timer];
                cooldownTimer += Time.deltaTime;

                if (cooldownTimer >= MxCooldownTimer/8) {
                    Id_Timer++;
                    cooldownTimer = 0f;
                }
            } else {
                StartMissao = false;
                Completado = false;
                AtivarMissao = false;
                Id_Timer = 0;
                cooldownTimer = 0f;
            }
        } else {
            Timer.SetActive(false);
        }
    }

    public bool getCompletado() {
        return Completado;
    }
    public void comecouMissao() {
        StartMissao = true;
    }
}
