using UnityEngine;

public class NPC : MonoBehaviour {
    private NPC_Falas NF;

    public int Andar;
    public string Nome;
    public string Falas;
    public int ID;

    //Animacoes
    public Animator anim_NPCs;
    public SpriteRenderer sr_Cabeca;
    public SpriteRenderer sr_Cabelo;
    public SpriteRenderer sr_Calca;
    public SpriteRenderer sr_Camisa;
    public SpriteRenderer sr_Corpo;
    public SpriteRenderer sr_Olhos;
    public SpriteRenderer sr_Tenis;


    //Movimentacao
    public float Vel;
    public float VelTotal;
    public int TipoDeMovi; //0 = parado, 1 = ciclico, 2 ponto a ponto;
    public GameObject PivoPrincipal;
    public float CDis;
    public int Hieraquia = 0;


    //Interacoes
    public bool Conversa;


    void Start() {
        NF = GetComponent<NPC_Falas>();
        NF.Nome = Nome;
        NF.Falas[0] = Falas;

        GameObject Comeco = PivoPrincipal.transform.GetChild(0).gameObject;
        if (Andar == 0) {
            transform.position = new Vector3(
                Comeco.transform.position.x,
                Comeco.transform.position.y + 3,
                Comeco.transform.position.z);

        } else {
            transform.position = new Vector3(
                Comeco.transform.position.x,
                transform.position.y,
                Comeco.transform.position.z);

        }
    }

    public void Estatico() {
        //fahh
    }

    public void Ciclico() {
        //Detecta o Alvo
        GameObject Alvo = PivoPrincipal.transform.GetChild(Hieraquia).gameObject;
        CDis = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.z),
            new Vector2(Alvo.transform.position.x, Alvo.transform.position.z));

        //Move o NPC
        transform.position += transform.forward * VelTotal * Time.deltaTime;
        transform.LookAt(new Vector3(
            Alvo.transform.position.x,
            transform.position.y,
            Alvo.transform.position.z));

        //Acao ao chegar no objetivo
        if (CDis < 1f) {
            if (Alvo.name == "UltimoPivo") {
                Hieraquia = 0;
            } else {
                Hieraquia++;
            }
        }
    }

    public void PontoAPonto() {
        //Detecta o Alvo // Calcula distancia
        GameObject Alvo = PivoPrincipal.transform.GetChild(Hieraquia).gameObject;
        CDis = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.z),
            new Vector2(Alvo.transform.position.x, Alvo.transform.position.z));

        //Move o NPC
        transform.position += transform.forward * VelTotal * Time.deltaTime;
        transform.LookAt(new Vector3(
            Alvo.transform.position.x,
            transform.position.y,
            Alvo.transform.position.z));

        //Acao ao chegar no objetivo
        if (CDis < 1f) {
            if (Alvo.name == "UltimoPivo") {
                Destroy(gameObject, 2f);
            } else {
                Hieraquia++;
            }
        }
    }

    void Update() {
        if (!Conversa) {
            VelTotal = Vel;
        } else {
            VelTotal = 0;
        }

        switch (TipoDeMovi) {
            case 0:
                Estatico();
                break;

            case 1:
                Ciclico();
                break;

            case 2:
                PontoAPonto();
                break;
        }
    }
}