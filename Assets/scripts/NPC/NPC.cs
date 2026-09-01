using System;
using UnityEngine;

public class NPC : MonoBehaviour {
    private Player_Configuracoes PC;
    private NPC_Falas            NF;

    public GameObject Player_Cam;
    public GameObject Player;
    public GameObject Alvo;
    public int Andar;
    public string Nome;
    public string Falas;
    public int ID;

    //Animacoes
    public SpriteRenderer sr_Cabeca;
    public SpriteRenderer sr_Cabelo;
    public SpriteRenderer sr_Calca;
    public SpriteRenderer sr_Camisa;
    public SpriteRenderer sr_Corpo;
    public SpriteRenderer sr_Olhos;
    public SpriteRenderer sr_Tenis;
    
    public string folder_Cabeca;
    public string folder_Cabelo;
    public string folder_Calca;
    public string folder_Camisa;
    public string folder_Corpo;
    public string folder_Olhos;
    public string folder_Tenis;

    public Color Cor_Cabeca;
    public Color Cor_Cabelo;
    public Color Cor_Calca;
    public Color Cor_Camisa;
    public Color Cor_Corpo;
    public Color Cor_Olhos;
    public Color Cor_Tenis;
    
    public Sprite[] sp_Cabeca = new Sprite[15];
    public Sprite[] sp_Cabelo = new Sprite[15];
    public Sprite[] sp_Calca  = new Sprite[15];
    public Sprite[] sp_Camisa = new Sprite[15];
    public Sprite[] sp_Corpo  = new Sprite[15];
    public Sprite[] sp_Olhos  = new Sprite[15];
    public Sprite[] sp_Tenis  = new Sprite[15];

    public GameObject Sprites;
    public int Ang; // Angulo da relacao, Player e Objetivo
    public string Dir; // Direcao que as sprites vao ficar: F -> frente, ...
    public int frameAtual = -1;
    public float timerAnim;
    public float TempoAnim = 0.25f;


    //Movimentacao
    public float Vel;
    public float VelTotal;
    public int TipoDeMovi; //0 = parado, 1 = ciclico, 2 ponto a ponto;
    public GameObject PivoPrincipal;
    public bool Parado = false;
    public int ChanceDeEspera = -1;
    public bool GerarChance = false;
    public float CDis;
    public int Hieraquia = 0;

    public float TimerMorte = 1.2f;
    public bool Morte = false;
    public float TimerEspera = 0;


    //Interacoes
    public bool Conversa;


    void Start() {
        setSprite();

        Player = GameObject.Find("Player").gameObject;
        GameObject objAvo = Player.transform.Find("PlayerPoint").gameObject;
        GameObject objPai = objAvo.transform.Find("CamPoint").gameObject;
        Player_Cam = objPai.transform.Find("Camera").gameObject;

        Sprites = transform.Find("Anim").gameObject;
        sr_Cabeca = Sprites.transform.Find("Sprite_Cabeca").GetComponent<SpriteRenderer>();
        sr_Cabelo = Sprites.transform.Find("Sprite_Cabelo").GetComponent<SpriteRenderer>();
        sr_Calca  = Sprites.transform.Find("Sprite_Calca").GetComponent<SpriteRenderer>();
        sr_Camisa = Sprites.transform.Find("Sprite_Camisa").GetComponent<SpriteRenderer>();
        sr_Corpo  = Sprites.transform.Find("Sprite_Corpo").GetComponent<SpriteRenderer>();
        sr_Olhos  = Sprites.transform.Find("Sprite_Olhos").GetComponent<SpriteRenderer>();
        sr_Tenis  = Sprites.transform.Find("Sprite_Tenis").GetComponent<SpriteRenderer>();

        setColor();
        
        PC = Player.GetComponent<Player_Configuracoes>();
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
        Parado = true;
        //Detecta e olha para o Alvo
        Alvo = PivoPrincipal.transform.GetChild(1).gameObject;
        
        //Olha para o Alvo ou Player
        if (!Conversa) {
            transform.LookAt(new Vector3(
                Alvo.transform.position.x,
                transform.position.y,
                Alvo.transform.position.z));
        } else {
            transform.LookAt(new Vector3(
                Player.transform.position.x,
                transform.position.y,
                Player.transform.position.z));
        }
    }

    public void Ciclico() {
        //Detecta o Alvo
        Alvo = PivoPrincipal.transform.GetChild(Hieraquia).gameObject;
        CDis = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.z),
            new Vector2(Alvo.transform.position.x, Alvo.transform.position.z));

        //Move o NPC
        transform.position += transform.forward * VelTotal * Time.deltaTime;

        //Olha para o Alvo ou Player
        if (!Conversa) {
            transform.LookAt(new Vector3(
                Alvo.transform.position.x,
                transform.position.y,
                Alvo.transform.position.z));
        } else {
            transform.LookAt(new Vector3(
                Player.transform.position.x,
                transform.position.y,
                Player.transform.position.z));
        }

        TempoDeEspera();

        //Acao ao chegar no objetivo
        if (CDis < 0.4f) {
            if (GerarChance) {
                ChanceDeEspera = UnityEngine.Random.Range(0,4);
                GerarChance = false;
            }

            if (Alvo.name == "UltimoPivo") {
                Hieraquia = 0;
            } else {
                Hieraquia++;
            }
        } else {
            GerarChance = true;
        }

    }

    public void PontoAPonto() {
        //Detecta o Alvo // Calcula distancia
        Alvo = PivoPrincipal.transform.GetChild(Hieraquia).gameObject;
        CDis = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.z),
            new Vector2(Alvo.transform.position.x, Alvo.transform.position.z));

        //Move o NPC
        transform.position += transform.forward * VelTotal * Time.deltaTime;
        
        //Olha para o Alvo ou Player
        if (!Conversa) {
            transform.LookAt(new Vector3(
                Alvo.transform.position.x,
                transform.position.y,
                Alvo.transform.position.z));
        } else {
            transform.LookAt(new Vector3(
                Player.transform.position.x,
                transform.position.y,
                Player.transform.position.z));
        }

        if (Alvo.name == "UltimoPivo") {
            Vel = 2.5f;
        }

        //Acao ao chegar no objetivo
        if (CDis < 0.4f) {
            if (Alvo.name == "UltimoPivo") {
                gameObject.tag = "Untagged";
                Parado = true;
                Morte = true;
            } else {
                Hieraquia++;
            }
        }

        if (Morte) {
            setColor();
            setAlpha(TimerMorte / 1.2f);

            if (TimerMorte <= 0f) {
                Destroy(gameObject);
            } else {
                TimerMorte -= Time.deltaTime;
            }
        }
    }

    public void Angulacao() {
        Sprites.transform.LookAt(new Vector3(
            Player_Cam.transform.position.x,
            Sprites.transform.position.y,
            Player_Cam.transform.position.z));

        Vector3 dir = (Player_Cam.transform.position - transform.position).normalized;
        Vector3 localDir = transform.InverseTransformDirection(dir);

        float angulo = Mathf.Atan2(localDir.x, localDir.z) * Mathf.Rad2Deg;
        
        if (angulo >= -67.5f && angulo < -22.5f) {
            Dir = "FL";
            setFlip(false);
        }
        if (angulo >= -22.5f && angulo < 22.5f) {
            Dir = "F";
            setFlip(false);
        }
        if (angulo >= 22.5f && angulo < 67.5f) {
            Dir = "FL";
            setFlip(true);
        }

        if (angulo >= 112.5f && angulo < 157.5f) {
            Dir = "TL";
            setFlip(true);
        }
        if (angulo >= 157.5f || angulo < -157.5f) {
            Dir = "T";
            setFlip(false);
        }
        if (angulo >= -157.5f && angulo < -112.5f) {
            Dir = "TL";
            setFlip(false);
        }

        if (angulo >= 67.5f && angulo < 112.5f) {
            Dir = "L";
            setFlip(true);
        }
        if (angulo >= -112.5f && angulo < -67.5f) {
            Dir = "L";
            setFlip(false);
        }
    }

    public void TempoDeEspera() {
        if (ChanceDeEspera != 0f) {
            Parado = false;
        } else {
            Parado = true;
            TimerEspera += Time.deltaTime;
            if (TimerEspera >= 2.5f) {
                TimerEspera = 0f;
                ChanceDeEspera = -1;
            }
        }
    }

    public void setSprite() { //Pra organizacao msm
        string[] subPasta = new string[] {"F", "FL", "L", "TL", "T"};
        for (int i = 0; i < 5; i++) {
            Sprite[] novos;

            novos = Resources.LoadAll<Sprite>(folder_Cabeca + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Cabeca, i * 3, novos.Length);

            novos = Resources.LoadAll<Sprite>(folder_Cabelo + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Cabelo, i * 3, novos.Length);

            novos = Resources.LoadAll<Sprite>(folder_Calca + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Calca, i * 3, novos.Length);

            novos = Resources.LoadAll<Sprite>(folder_Camisa + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Camisa, i * 3, novos.Length);

            novos = Resources.LoadAll<Sprite>(folder_Corpo + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Corpo, i * 3, novos.Length);

            novos = Resources.LoadAll<Sprite>(folder_Olhos + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Olhos, i * 3, novos.Length);

            novos = Resources.LoadAll<Sprite>(folder_Tenis + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Tenis, i * 3, novos.Length);
        }
    }

    public void setFrame(int frame) {
        int ang = 0;

        switch (Dir) {
            case "F":
                ang = frame;
                break;
            case "FL":
                ang = frame + 3;
                break;
            case "L":
                ang = frame + 6;
                break;
            case "TL":
                ang = frame + 9;
                break;
            case "T":
                ang = frame + 12;
                break;
        }

        sr_Cabeca.sprite = sp_Cabeca[ang];
        sr_Cabelo.sprite = sp_Cabelo[ang];
        sr_Calca.sprite  = sp_Calca [ang];
        sr_Camisa.sprite = sp_Camisa[ang];
        sr_Corpo.sprite  = sp_Corpo [ang];
        sr_Olhos.sprite  = sp_Olhos [ang];
        sr_Tenis.sprite  = sp_Tenis [ang];
    }

    public void setFlip(bool Flips) {
        sr_Cabeca.flipX = Flips;
        sr_Cabelo.flipX = Flips;
        sr_Calca.flipX = Flips;
        sr_Camisa.flipX = Flips;
        sr_Corpo.flipX = Flips;
        sr_Olhos.flipX = Flips;
        sr_Tenis.flipX = Flips;
    }

    public void setColor() { //Pra organizacao msm
        sr_Cabeca.color = Cor_Cabeca;
        sr_Cabelo.color = Cor_Cabelo;
        sr_Calca.color  = Cor_Calca;
        sr_Camisa.color = Cor_Camisa;
        sr_Corpo.color  = Cor_Corpo;
        sr_Olhos.color  = Cor_Olhos;
        sr_Tenis.color  = Cor_Tenis;
    }

    public void setAlpha(float alpha) {
        Cor_Cabeca.a = alpha;
        Cor_Cabelo.a = alpha;
        Cor_Calca.a  = alpha;
        Cor_Camisa.a = alpha;
        Cor_Corpo.a  = alpha;
        Cor_Olhos.a  = alpha;
        Cor_Tenis.a  = alpha;
    }

    public void Animacoes() {
        Angulacao();

        if (!Conversa && !Parado) {
            timerAnim += Time.deltaTime;

            if (timerAnim <= TempoAnim) {
                setFrame(0);
            } else if (timerAnim <= TempoAnim * 2) {
                setFrame(1);
            } else if (timerAnim <= TempoAnim * 3) {
                setFrame(0);
            } else if (timerAnim <= TempoAnim * 4) {
                setFrame(2);
            } else {
                timerAnim = 0;
            }
        } else {
            setFrame(0);
        }
    }

    void Update() {
        if (Conversa || Parado) {
            VelTotal = 0;
        } else {
            VelTotal = Vel;
        }

        float DisPlayer = Vector3.Distance(transform.position, Player.transform.position);
        if (DisPlayer <= PC.getDisRender() + 5f) {
            Animacoes();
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