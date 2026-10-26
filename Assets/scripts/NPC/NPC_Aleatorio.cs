using System;
using UnityEngine;

public class NPC_Aleatorio : MonoBehaviour {
    private NPC_Falas NF;
    private NPC_BancoDeDados NB;

    private GameObject Player_Cam;
    private GameObject Player;
    public GameObject Alvo;
    private Vector3 AlvoPos;
    private bool genero = false;

    //Sprites
    public SpriteRenderer[] SRs = new SpriteRenderer[7];
    private string[] folders = new string[7];
    private Color[] cores = new Color[7];
    
    private Sprite[] sp_Cabeca = new Sprite[5];
    private Sprite[] sp_Cabelo = new Sprite[5];
    private Sprite[] sp_Calca  = new Sprite[5];
    private Sprite[] sp_Camisa = new Sprite[5];
    private Sprite[] sp_Corpo  = new Sprite[5];
    private Sprite[] sp_Olhos  = new Sprite[5];
    private Sprite[] sp_Tenis  = new Sprite[5];

    public GameObject SpRender;
    private int Dir;                  // Direcao que as sprites vao ficar: 0 -> frente, ...

    //Rosto
    private Sprite[] SpriteRosto = new Sprite[6];
    private Color[] CoresRosto = new Color[6];


    void Start() {
        NB = GetComponent<NPC_BancoDeDados>();
        NF = GetComponent<NPC_Falas>();

        if (UnityEngine.Random.Range(0, 2) == 0) {
            genero = true;
        } else {
            genero = false;
        }

        NF.Nome = GerarNome();

        GerarSprites();
        GerarCores();
        setSprite();
        setImage();

        AlvoPos = Alvo.transform.position;

        Player = GameObject.Find("Player").gameObject;
        GameObject objAvo = Player.transform.Find("PlayerPoint").gameObject;
        GameObject objPai = objAvo.transform.Find("CamPoint").gameObject;
        Player_Cam = objPai.transform.Find("Camera").gameObject;

        setColor();
    }

    private string GerarNome() {
        int i = UnityEngine.Random.Range(0, 30);
        int j = UnityEngine.Random.Range(0, NB.Sobrenomes.Length);

        if (genero) {
            return NB.NomesMas[i] + " " + NB.Sobrenomes[j];
        } else {
            return NB.NomesFem[i] + " " + NB.Sobrenomes[j];
        }
    }

    private void GerarSprites() {
        Sprite[] Rostos;

        // Folder com os Sprites das cabecas
        int valor = UnityEngine.Random.Range(0, 1);
        folders[0] = "Sprites_Partes/Cabecas/Cabeca_" + valor;

        Rostos = Resources.LoadAll<Sprite>("Rostos_Partes/Cabecas");
        SpriteRosto[2] = Rostos[valor];

        // Folder com os Sprites dos cabelos
        Rostos = Resources.LoadAll<Sprite>("Rostos_Partes/Cabelos");
        if (genero) {
            folders[1] = "Sprites_Partes/Cabelos/Cabelo_0";
            SpriteRosto[5] = Rostos[0];
        } else {
            folders[1] = "Sprites_Partes/Cabelos/Cabelo_1";
            SpriteRosto[5] = Rostos[1];
        }

        // Folder com os Sprites das calcas
        valor = UnityEngine.Random.Range(0, 1);
        folders[2] = "Sprites_Partes/Calcas/Calca_" + valor;

        // Folder com os Sprites das camisas
        valor = UnityEngine.Random.Range(0, 1);
        folders[3] = "Sprites_Partes/Camisas/Camisa_" + valor;

        Rostos = Resources.LoadAll<Sprite>("Rostos_Partes/Camisas");
        SpriteRosto[4] = Rostos[valor];

        // Folder com os Sprites dos corpos
        valor = UnityEngine.Random.Range(0, 1);
        folders[4] = "Sprites_Partes/Corpos/Corpo_" + valor;

        Rostos = Resources.LoadAll<Sprite>("Rostos_Partes/Corpos");
        SpriteRosto[1] = Rostos[valor];

        // Folder com os Sprites dos olhos
        Rostos = Resources.LoadAll<Sprite>("Rostos_Partes/Olhos");
        if (genero) {
            folders[5] = "Sprites_Partes/Olhos/Olhos_Mas";
            SpriteRosto[3] = Rostos[0];
        } else {
            folders[5] = "Sprites_Partes/Olhos/Olhos_Fem";
            SpriteRosto[3] = Rostos[1];
        }

        // Folder com os Sprites dos Tenis
        valor = UnityEngine.Random.Range(0, 1);
        folders[6] = "Sprites_Partes/Tenis/Tenis_" + valor;

        // Set da img de fundo
        Rostos = Resources.LoadAll<Sprite>("Rostos_Partes/FundoIMG");
        if (genero) {
            SpriteRosto[0] = Rostos[0];
        } else {
            SpriteRosto[0] = Rostos[1];
        }
    }

    private void GerarCores() {
        cores[0] = new Color(1f, 1f, 1f, 1f);
        CoresRosto[2] = new Color(1f, 1f, 1f, 1f);
        CoresRosto[0] = new Color(1f, 1f, 1f, 1f);
        
        Color[] cores_Cabelo = {
            new Color(0.15f, 0.1f, 0.09f, 1f),    // Preto
            new Color(0.11f, 0.08f, 0.08f, 1f),   // Preto
            new Color(0.08f, 0.04f, 0.03f, 1f),   // Preto
            new Color(0.05f, 0.02f, 0.02f, 1f),   // Preto
            new Color(0.11f, 0.05f, 0.025f, 1f),  // Marrom
            new Color(0.16f, 0.09f, 0.06f, 1f),   // Marrom
            new Color(0.67f, 0.23f, 0.09f, 1f),   // Laranja
            new Color(1f, 0.93f, 0.56f, 1f)};     // Loiro
        int valor = UnityEngine.Random.Range(0, cores_Cabelo.Length);
        cores[1] = cores_Cabelo[valor];
        CoresRosto[5] = cores_Cabelo[valor];
        
        Color[] cores_Calca = {
            new Color(0.22f, 0.22f, 0.22f, 1f),   // Preto
            new Color(0.25f, 0.25f, 0.25f, 1f),   // Preto
            new Color(0.05f, 0.035f, 0.21f, 1f),  // Azul escuro
            new Color(0.12f, 0.10f, 0.27f, 1f),   // Azul escuro
            new Color(0.7f, 0.7f, 0.7f, 1f),      // Branco
            new Color(0.15f, 0.3f, 0.15f, 1f),    // Verde escuro
            new Color(0.83f, 0.72f, 0.44f, 1f),   // Bege
            new Color(0.28f, 0.44f, 0.83f, 1f)};  // Azul
        valor = UnityEngine.Random.Range(0, cores_Calca.Length);
        cores[2] = cores_Calca[valor];
        
        Color[] cores_Camisa = {
            new Color(0.8f, 0.15f, 0.15f, 1f),    // Vermelha
            new Color(0.55f, 0.55f, 0.55f, 1f),   // Cinza
            new Color(0.17f, 0.12f, 0.6f, 1f),    // Azul escuro
            new Color(0.32f, 0.46f, 0.8f, 1f),    // Azul claro
            new Color(0.45f, 0.12f, 0.61f, 1f),   // Roxo
            new Color(0.3f, 0.62f, 0.3f, 1f),     // Verde meio escuro
            new Color(0.15f, 0.15f, 0.15f, 1f),   // Preto
            new Color(0.7f, 0.1f, 0.2f, 1f)};     // Vinho
        valor = UnityEngine.Random.Range(0, cores_Camisa.Length);
        cores[3] = cores_Camisa[valor];
        CoresRosto[4] = cores_Camisa[valor];
        
        Color[] cores_Corpo = {
            new Color(1.00f, 0.82f, 0.68f, 1f),   //Claro
            new Color(0.92f, 0.68f, 0.52f, 1f),   //Claro
            new Color(0.78f, 0.52f, 0.36f, 1f),   //Pardo
            new Color(0.62f, 0.38f, 0.25f, 1f),   //Pardo
            new Color(0.45f, 0.26f, 0.16f, 1f),   //Escuro
            new Color(0.28f, 0.15f, 0.09f, 1f)};  //Escuro
        valor = UnityEngine.Random.Range(0, cores_Corpo.Length);
        cores[4] = cores_Corpo[valor];
        CoresRosto[1] = cores_Corpo[valor];
        
        Color[] cores_Olhos = {
            new Color(0.72f, 0.32f, 0.07f, 1f),   //Marrom
            new Color(0.72f, 0.32f, 0.07f, 1f),   //Marrom
            new Color(0.72f, 0.32f, 0.07f, 1f),   //Marrom
            new Color(1f, 0.7f, 0.36f, 1f),       //Marrom
            new Color(1f, 0.7f, 0.36f, 1f),       //Marrom
            new Color(0.6f, 1f, 1f, 1f),          //Azul
            new Color(0.5f, 1f, 0.5f, 1f)};       //Verde
        valor = UnityEngine.Random.Range(0, cores_Olhos.Length);
        cores[5] = cores_Olhos[valor];
        CoresRosto[3] = cores_Olhos[valor];
        
        Color[] cores_Tenis = {
            new Color(0.4f, 0.4f, 0.85f, 1f),     // Azul
            new Color(1f, 0.45f, 0.45f, 1f),      // Vermelho
            new Color(0.6f, 0.3f, 1f, 1f),        // Roxo
            new Color(0.6f, 0.6f, 0.45f, 1f),     // Amarelo escuro
            new Color(0.7f, 0.7f, 0.7f, 1f)};     // Roxo
        valor = UnityEngine.Random.Range(0, cores_Tenis.Length);
        cores[6] = cores_Tenis[valor];
    }

    private void Angulacao() {
        SpRender.transform.LookAt(new Vector3(Player_Cam.transform.position.x, SpRender.transform.position.y, Player_Cam.transform.position.z));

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

    private void setSprite() { //Pra organizacao msm
        string[] subPasta = new string[] {"F", "FL", "L", "TL", "T"};

        for (int i = 0; i < 5; i++) {
            Sprite[] novos;

            novos = Resources.LoadAll<Sprite>(folders[0] + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Cabeca, i, 1);

            novos = Resources.LoadAll<Sprite>(folders[1] + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Cabelo, i, 1);

            novos = Resources.LoadAll<Sprite>(folders[2] + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Calca, i, 1);

            novos = Resources.LoadAll<Sprite>(folders[3] + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Camisa, i, 1);

            novos = Resources.LoadAll<Sprite>(folders[4] + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Corpo, i, 1);

            novos = Resources.LoadAll<Sprite>(folders[5] + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Olhos, i, 1);

            novos = Resources.LoadAll<Sprite>(folders[6] + "/" + subPasta[i]);
            Array.Copy(novos, 0, sp_Tenis, i, 1);
        }
    }

    private void setFrame() {
        SRs[0].sprite = sp_Cabeca[Dir];
        SRs[1].sprite = sp_Cabelo[Dir];
        SRs[2].sprite = sp_Calca[Dir];
        SRs[3].sprite = sp_Camisa[Dir];
        SRs[4].sprite = sp_Corpo[Dir];
        SRs[5].sprite = sp_Olhos[Dir];
        SRs[6].sprite = sp_Tenis[Dir];
    }

    private void setFlip(bool Flips) {
        for ( int i = 0; i < 7; i++) {
            SRs[i].flipX = Flips;
        }
    }

    private void setColor() { //Pra organizacao msm
        for ( int i = 0; i < 7; i++) {
            SRs[i].color = cores[i];
        }
    }

    private void setImage() {
        for (int i = 0; i < 6; i++) {
            NF.Imgs[i] = SpriteRosto[i];
            NF.cores[i] = CoresRosto[i];
        }
    }

    void Update() {
        Angulacao();
        setFrame();
        
        //Olha para o Alvo ou Player
        if (NF.Conversando) {
            transform.LookAt(new Vector3(
                Player.transform.position.x,
                transform.position.y,
                Player.transform.position.z));
        } else {
            transform.LookAt(new Vector3(
                AlvoPos.x,
                transform.position.y,
                AlvoPos.z));
        }
    }
}