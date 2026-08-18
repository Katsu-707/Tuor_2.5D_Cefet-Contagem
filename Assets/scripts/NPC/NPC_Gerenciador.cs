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
        GameObject obj = GameObject.Find("World_Render");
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
        // Folder com os Sprites das cabecas
        int valor = Random.Range(0, 1);
        npc.folder_Cabeca = "Sprites_Partes/Cabecas/Cabeca_" + valor;

        // Folder com os Sprites dos cabelos
        valor = Random.Range(0, 2);
        npc.folder_Cabelo = "Sprites_Partes/Cabelos/Cabelo_" + valor;

        // Folder com os Sprites das calcas
        valor = Random.Range(0, 1);
        npc.folder_Calca = "Sprites_Partes/Calcas/Calca_" + valor;

        // Folder com os Sprites das camisas
        valor = Random.Range(0, 2);
        npc.folder_Camisa = "Sprites_Partes/Camisas/Camisa_" + valor;

        // Folder com os Sprites dos corpos
        valor = Random.Range(0, 1);
        npc.folder_Corpo = "Sprites_Partes/Corpos/Corpo_" + valor;

        // Folder com os Sprites dos olhos
        if (genero) {
            npc.folder_Olhos = "Sprites_Partes/Olhos/Olhos_Mas";
        } else {
            npc.folder_Olhos = "Sprites_Partes/Olhos/Olhos_Fem";
        }

        // Folder com os Sprites dos Tenis
        valor = Random.Range(0, 1);
        npc.folder_Tenis = "Sprites_Partes/Tenis/Tenis_" + valor;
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
            

            int velTotal = Random.Range(6, 15);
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