using UnityEngine;

public class NPC_Gerenciador : MonoBehaviour {
    public World_Render WR;
    public NPC_BancoDeDados NB;

    //NPCs
    public int Andar;
    public int QNPCs = 0;   //Quantidade de NPCs
    public int MNPCs = 10;  //Quantidade Maxima de NPCs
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

    public string GerarNome() {
        int i = Random.Range(0, NB.Nomes.Length);
        int j = Random.Range(0, NB.Sobrenomes.Length);
        return NB.Nomes[i] + " " + NB.Sobrenomes[j];
    }

    public string GerarFalas() {
        int i = Random.Range(0, NB.Falas.Length);
        return NB.Falas[i];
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

            npc.name = "NPC_" + i;
            npc.Nome = GerarNome();
            npc.Falas = GerarFalas();
            npc.ID = i;
            npc.Andar = andar;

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

        npc.name = "NPC_PAP_" + QNPCs_PAP;
        npc.Nome = GerarNome();
        npc.Falas = GerarFalas();
        npc.ID = QNPCs + 1;
        npc.Andar = Andar;
        npc.TipoDeMovi = 2; //Ponto a Ponto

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