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
    public SpriteRenderer[] SRs = new SpriteRenderer[7];
    public string[] folders = new string[7];
    public Color[] cores = new Color[7];

    public Sprite[] sp_Cabeca = new Sprite[15];
    public Sprite[] sp_Cabelo = new Sprite[15];
    public Sprite[] sp_Calca  = new Sprite[15];
    public Sprite[] sp_Camisa = new Sprite[15];
    public Sprite[] sp_Corpo  = new Sprite[15];
    public Sprite[] sp_Olhos  = new Sprite[15];
    public Sprite[] sp_Tenis  = new Sprite[15];

    public GameObject Sprites;
    public int Ang; // Angulo da relacao, Player e Objetivo
    public int Dir; // Direcao que as sprites vao ficar: 0 -> frente, ...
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

    //Rosto
    public Sprite[] SpriteRosto = new Sprite[6];
    public Color[] CoresRosto = new Color[6];


    void Start() {
        Player = GameObject.Find("Player").gameObject;
        GameObject objAvo = Player.transform.Find("PlayerPoint").gameObject;
        GameObject objPai = objAvo.transform.Find("CamPoint").gameObject;
        Player_Cam = objPai.transform.Find("Camera").gameObject;

        PC = Player.GetComponent<Player_Configuracoes>();
        NF = GetComponent<NPC_Falas>();
        NF.Nome = Nome;
        NF.Falas[0] = Falas;

        setSprite();
        setImage();

        Sprites = transform.Find("Anim").gameObject;
        SRs[0] = Sprites.transform.Find("Sprite_Cabeca").GetComponent<SpriteRenderer>();
        SRs[1] = Sprites.transform.Find("Sprite_Cabelo").GetComponent<SpriteRenderer>();
        SRs[2] = Sprites.transform.Find("Sprite_Calca").GetComponent<SpriteRenderer>();
        SRs[3] = Sprites.transform.Find("Sprite_Camisa").GetComponent<SpriteRenderer>();
        SRs[4] = Sprites.transform.Find("Sprite_Corpo").GetComponent<SpriteRenderer>();
        SRs[5] = Sprites.transform.Find("Sprite_Olhos").GetComponent<SpriteRenderer>();
        SRs[6] = Sprites.transform.Find("Sprite_Tenis").GetComponent<SpriteRenderer>();

        setColor();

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
        if (!NF.Conversando) {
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
        if (!NF.Conversando) {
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
        if (!NF.Conversando) {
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
            Dir = 1;
            setFlip(false);
        }
        if (angulo >= -22.5f && angulo < 22.5f) {
            Dir = 0;
            setFlip(false);
        }
        if (angulo >= 22.5f && angulo < 67.5f) {
            Dir = 1;
            setFlip(true);
        }

        if (angulo >= 112.5f && angulo < 157.5f) {
            Dir = 3;
            setFlip(true);
        }
        if (angulo >= 157.5f || angulo < -157.5f) {
            Dir = 4;
            setFlip(false);
        }
        if (angulo >= -157.5f && angulo < -112.5f) {
            Dir = 3;
            setFlip(false);
        }

        if (angulo >= 67.5f && angulo < 112.5f) {
            Dir = 2;
            setFlip(true);
        }
        if (angulo >= -112.5f && angulo < -67.5f) {
            Dir = 2;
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

            novos = Resources.LoadAll<Sprite>(folders[0] + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Cabeca, i * 3, novos.Length);

            novos = Resources.LoadAll<Sprite>(folders[1] + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Cabelo, i * 3, novos.Length);

            novos = Resources.LoadAll<Sprite>(folders[2] + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Calca, i * 3, novos.Length);

            novos = Resources.LoadAll<Sprite>(folders[3] + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Camisa, i * 3, novos.Length);

            novos = Resources.LoadAll<Sprite>(folders[4] + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Corpo, i * 3, novos.Length);

            novos = Resources.LoadAll<Sprite>(folders[5] + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Olhos, i * 3, novos.Length);

            novos = Resources.LoadAll<Sprite>(folders[6] + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Tenis, i * 3, novos.Length);
        }
    }

    public void setFrame(int frame) {
        int ang = frame + (Dir * 3);

        SRs[0].sprite = sp_Cabeca[ang];
        SRs[1].sprite = sp_Cabelo[ang];
        SRs[2].sprite = sp_Calca[ang];
        SRs[3].sprite = sp_Camisa[ang];
        SRs[4].sprite = sp_Corpo[ang];
        SRs[5].sprite = sp_Olhos[ang];
        SRs[6].sprite = sp_Tenis[ang];
    }

    public void setFlip(bool Flips) {
        for ( int i = 0; i < 7; i++) {
            SRs[i].flipX = Flips;
        }
    }

    public void setColor() { //Pra organizacao msm
        for ( int i = 0; i < 7; i++) {
            SRs[i].color = cores[i];
        }
    }

    public void setAlpha(float alpha) {
        for ( int i = 0; i < 7; i++) {
            cores[i].a = alpha;
        }
    }

    private void setImage() {
        for (int i = 0; i < 6; i++) {
            NF.Imgs[i] = SpriteRosto[i];
            NF.cores[i] = CoresRosto[i];
        }
    }

    public void Animacoes() {
        Angulacao();

        if (!NF.Conversando && !Parado) {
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
        if (NF.Conversando || Parado) {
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