using UnityEngine;

public class NPC_Gerenciador : MonoBehaviour {
    public World_Render WR;
    public NPC_BancoDeDados NB;

    //NPCs
    public int Andar;
    public int QNPCs = 0;   //Quantidade de NPCs
    public int MNPCs = 10;  //Quantidade Maxima de NPCs
    public bool genero = false;
    public GameObject prefab;
    private NPC npc;

    //NPC Estatico
    public bool[] CaminhoEstatico = new bool[8];
    public int MaxCaminhosEstaticos = 8; //Quantidade maxima de caminhos Estaticos
    public int NPCs_Estaticos = 4;

    //NPC Ciclico
    public bool[] CaminhoCiclico = new bool[8];
    public int MaxCaminhosCiclicos = 8;  //Quantidade maxima de caminhos ciclicos
    public int NPCs_Ciclicos = 6;

    //NPC Ponto a Ponto
    public float QNPCs_PAP = 0;   //Quantidade de NPCs Ponto a Ponto
    public float TempSpawn;
    public float MaxTempSpawn = 18f;


    void Start() {
        GameObject obj = gameObject.scene.GetRootGameObjects()[0];
        WR = obj.GetComponent<World_Render>();
        NB = GetComponent<NPC_BancoDeDados>();

        resetEscolhas();
    }

    public string GerarNome(bool gen) {
        int i = Random.Range(0, 30);
        int j = Random.Range(0, NB.Sobrenomes.Length);

        if (gen) {
            return NB.NomesMas[i] + " " + NB.Sobrenomes[j];
        } else {
            return NB.NomesFem[i] + " " + NB.Sobrenomes[j];
        }
    }

    public string GerarFalas() {
        int i = Random.Range(0, NB.Falas.Length);
        return NB.Falas[i];
    }

    public void GerarSprites() {
        Sprite[] Rostos;

        // Folder com os Sprites das cabecas
        int valor = Random.Range(0, 1);
        npc.folders[0] = "Sprites_Partes/Cabecas/Cabeca_" + valor;
        
        Rostos = Resources.LoadAll<Sprite>("Rostos_Partes/Cabecas");
        npc.SpriteRosto[2] = Rostos[valor];

        // Folder com os Sprites dos cabelos
        Rostos = Resources.LoadAll<Sprite>("Rostos_Partes/Cabelos");
        if (genero) {
            npc.folders[1] = "Sprites_Partes/Cabelos/Cabelo_0";
            npc.SpriteRosto[5] = Rostos[0];
        } else {
            npc.folders[1] = "Sprites_Partes/Cabelos/Cabelo_1";
            npc.SpriteRosto[5] = Rostos[1];
        }

        // Folder com os Sprites das calcas
        valor = Random.Range(0, 1);
        npc.folders[2] = "Sprites_Partes/Calcas/Calca_" + valor;

        // Folder com os Sprites das camisas
        valor = Random.Range(0, 1);
        npc.folders[3] = "Sprites_Partes/Camisas/Camisa_" + valor;

        Rostos = Resources.LoadAll<Sprite>("Rostos_Partes/Camisas");
        npc.SpriteRosto[4] = Rostos[valor];

        // Folder com os Sprites dos corpos
        valor = Random.Range(0, 1);
        npc.folders[4] = "Sprites_Partes/Corpos/Corpo_" + valor;

        Rostos = Resources.LoadAll<Sprite>("Rostos_Partes/Corpos");
        npc.SpriteRosto[1] = Rostos[valor];

        // Folder com os Sprites dos olhos
        Rostos = Resources.LoadAll<Sprite>("Rostos_Partes/Olhos");
        if (genero) {
            npc.folders[5] = "Sprites_Partes/Olhos/Olhos_Mas";
            npc.SpriteRosto[3] = Rostos[0];
        } else {
            npc.folders[5] = "Sprites_Partes/Olhos/Olhos_Fem";
            npc.SpriteRosto[3] = Rostos[1];
        }

        // Folder com os Sprites dos Tenis
        valor = Random.Range(0, 1);
        npc.folders[6] = "Sprites_Partes/Tenis/Tenis_" + valor;

        // Set da img de fundo
        Rostos = Resources.LoadAll<Sprite>("Rostos_Partes/FundoIMG");
        if (genero) {
            npc.SpriteRosto[0] = Rostos[0];
        } else {
            npc.SpriteRosto[0] = Rostos[1];
        }
    }

    public void GerarCores() {
        Color cores_Cabeca = new Color(1f, 1f, 1f, 1f);
        npc.cores[0] = cores_Cabeca;
        npc.CoresRosto[2] = cores_Cabeca;
        npc.CoresRosto[0] = cores_Cabeca;
        
        Color[] cores_Cabelo = {
            new Color(0.15f, 0.1f, 0.09f, 1f),    // Preto
            new Color(0.11f, 0.08f, 0.08f, 1f),   // Preto
            new Color(0.08f, 0.04f, 0.03f, 1f),   // Preto
            new Color(0.05f, 0.02f, 0.02f, 1f),   // Preto
            new Color(0.11f, 0.05f, 0.025f, 1f),  // Marrom
            new Color(0.16f, 0.09f, 0.06f, 1f),   // Marrom
            new Color(0.67f, 0.23f, 0.09f, 1f),   // Laranja
            new Color(1f, 0.93f, 0.56f, 1f)};     // Loiro
        int valor = Random.Range(0, cores_Cabelo.Length);
        npc.cores[1] = cores_Cabelo[valor];
        npc.CoresRosto[5] = cores_Cabelo[valor];
        
        Color[] cores_Calca = {
            new Color(0.22f, 0.22f, 0.22f, 1f),   // Preto
            new Color(0.25f, 0.25f, 0.25f, 1f),   // Preto
            new Color(0.05f, 0.035f, 0.21f, 1f),  // Azul escuro
            new Color(0.12f, 0.10f, 0.27f, 1f),   // Azul escuro
            new Color(0.7f, 0.7f, 0.7f, 1f),      // Branco
            new Color(0.15f, 0.3f, 0.15f, 1f),    // Verde escuro
            new Color(0.83f, 0.72f, 0.44f, 1f),   // Bege
            new Color(0.28f, 0.44f, 0.83f, 1f)};  // Azul
        valor = Random.Range(0, cores_Calca.Length);
        npc.cores[2] = cores_Calca[valor];
        
        Color[] cores_Camisa = {
            new Color(0.8f, 0.15f, 0.15f, 1f),    // Vermelha
            new Color(0.55f, 0.55f, 0.55f, 1f),   // Cinza
            new Color(0.17f, 0.12f, 0.6f, 1f),    // Azul escuro
            new Color(0.32f, 0.46f, 0.8f, 1f),    // Azul claro
            new Color(0.45f, 0.12f, 0.61f, 1f),   // Roxo
            new Color(0.3f, 0.62f, 0.3f, 1f),     // Verde meio escuro
            new Color(0.15f, 0.15f, 0.15f, 1f),   // Preto
            new Color(0.7f, 0.1f, 0.2f, 1f)};     // Vinho
        valor = Random.Range(0, cores_Camisa.Length);
        npc.cores[3] = cores_Camisa[valor];
        npc.CoresRosto[4] = cores_Camisa[valor];
        
        Color[] cores_Corpo = {
            new Color(1.00f, 0.82f, 0.68f, 1f),  //Claro
            new Color(0.92f, 0.68f, 0.52f, 1f),  //Claro
            new Color(0.78f, 0.52f, 0.36f, 1f),  //Pardo
            new Color(0.62f, 0.38f, 0.25f, 1f),  //Pardo
            new Color(0.45f, 0.26f, 0.16f, 1f),  //Escuro
            new Color(0.28f, 0.15f, 0.09f, 1f)}; //Escuro
        valor = Random.Range(0, cores_Corpo.Length);
        npc.cores[4] = cores_Corpo[valor];
        npc.CoresRosto[1] = cores_Corpo[valor];
        
        Color[] cores_Olhos = {
            new Color(0.72f, 0.32f, 0.07f, 1f), //Marrom
            new Color(0.72f, 0.32f, 0.07f, 1f), //Marrom
            new Color(0.72f, 0.32f, 0.07f, 1f), //Marrom
            new Color(1f, 0.7f, 0.36f, 1f), //Marrom
            new Color(1f, 0.7f, 0.36f, 1f), //Marrom
            new Color(0.6f, 1f, 1f, 1f), //Azul
            new Color(0.5f, 1f, 0.5f, 1f)}; //Verde
        valor = Random.Range(0, cores_Olhos.Length);
        npc.cores[5] = cores_Olhos[valor];
        npc.CoresRosto[3] = cores_Olhos[valor];
        
        Color[] cores_Tenis = {
            new Color(0.4f, 0.4f, 0.85f, 1f), // Azul
            new Color(1f, 0.45f, 0.45f, 1f),  // Vermelho
            new Color(0.6f, 0.3f, 1f, 1f),    // Roxo
            new Color(0.6f, 0.6f, 0.45f, 1f), // Amarelo escuro
            new Color(0.7f, 0.7f, 0.7f, 1f)}; // Roxo
        valor = Random.Range(0, cores_Tenis.Length);
        npc.cores[6] = cores_Tenis[valor];
    }

    public void SpawnInicial(int andar) {
        if (andar == 0) {
            MNPCs = 10;

            MaxCaminhosEstaticos = 8;
            NPCs_Estaticos = 4;

            MaxCaminhosCiclicos = 8;
            NPCs_Ciclicos = 6;
        } else {
            MNPCs = 8;

            MaxCaminhosEstaticos = 8;
            NPCs_Estaticos = 6;

            MaxCaminhosCiclicos = 6;
            NPCs_Ciclicos = 2;
        }

        for (int i = 0; i < MNPCs; i++) {
            npc = Instantiate(prefab, new Vector3(0, andar * 8 + 3, 0), Quaternion.identity).GetComponent<NPC>();
            if (Random.Range(0, 2) == 0) {
                genero = true;
            } else {
                genero = false;
            }

            npc.name = "NPC_" + i;
            npc.Nome = GerarNome(genero);
            npc.Falas = GerarFalas();
            npc.ID = i;
            npc.Andar = andar;
            GerarSprites();
            GerarCores();
            

            int velTotal = Random.Range(6, 12);
            npc.Vel = velTotal / 2f;

            GameObject PaiPivo;
            if (andar == 0) {
                PaiPivo = GameObject.Find("PivoAndarTerreo").gameObject;
            } else {
                PaiPivo = GameObject.Find("PivoAndares").gameObject;
            }

            if (i < NPCs_Ciclicos) {
                npc.TipoDeMovi = 1; //Ciclico

                int Esc;
                do {
                    Esc = Random.Range(0, MaxCaminhosCiclicos); //de 0 a 7(8-1) ou 0 a 5(6-1)
                } while(CaminhoCiclico[Esc] == true);
                CaminhoCiclico[Esc] = true;
                
                npc.PivoPrincipal = PaiPivo.transform.GetChild(Esc).gameObject;
            } else {
                npc.TipoDeMovi = 0; //Estatico

                int Esc;
                int MinCaminhosEstaticos = MaxCaminhosCiclicos; // 8 ou 6
                do {
                    Esc = Random.Range(MinCaminhosEstaticos, MinCaminhosEstaticos + MaxCaminhosEstaticos); //de 8 a 15(16-1) ou 6 a 13(14-1)
                } while(CaminhoEstatico[Esc - MinCaminhosEstaticos] == true);
                CaminhoEstatico[Esc - MinCaminhosEstaticos] = true;

                npc.PivoPrincipal = PaiPivo.transform.GetChild(Esc).gameObject;
            }
            QNPCs++;
        }
    }

    public void SpawnContinuo() {
        npc = Instantiate(prefab, new Vector3(0, Andar * 8 + 3, 0), Quaternion.identity).GetComponent<NPC>();
        if (Random.Range(0, 2) == 0) {
            genero = true;
        } else {
            genero = false;
        }

        npc.name = "NPC_PAP_" + QNPCs_PAP;
        npc.Nome = GerarNome(genero);
        npc.Falas = GerarFalas();
        npc.ID = QNPCs + 1;
        npc.Andar = Andar;
        npc.TipoDeMovi = 2; //Ponto a Ponto
        GerarSprites();
        GerarCores();

        int velTotal = Random.Range(6, 15);
        npc.Vel = velTotal / 2f;

        GameObject PaiPivo;
        if (Andar == 0) {
            PaiPivo = GameObject.Find("PivoAndarTerreo").gameObject;
        } else {
            PaiPivo = GameObject.Find("PivoAndares").gameObject;
        }
        
        int MinCaminhosPAP = MaxCaminhosCiclicos + MaxCaminhosEstaticos;
        npc.PivoPrincipal = PaiPivo.transform.GetChild(Random.Range(MinCaminhosPAP, MinCaminhosPAP + 3)).gameObject;
        QNPCs_PAP++;
    }

    public void ResetNPCs() {
        GameObject[] npcs = FindObjectsByType<GameObject>(FindObjectsSortMode.None);

        foreach (GameObject npc in npcs) {
            if (npc.name.StartsWith("NPC_")) {
                Destroy(npc);
            }
        }

        QNPCs = 0;
        TempSpawn = 0f;
        resetEscolhas();
    }

    public void resetEscolhas() {
        for (int i = 0; i < 8; i++) {
            CaminhoCiclico[i] = false;
            CaminhoEstatico[i] = false;
        }
    }

    void Update() {
        if (TempSpawn >= MaxTempSpawn) { //Momento de Spawnar um NPC novo
            Andar = WR.getAndar();
            SpawnContinuo();
            TempSpawn = 0f;
        } else { //Cooldown de Spawn
            TempSpawn += Time.deltaTime;
        }
    }
}