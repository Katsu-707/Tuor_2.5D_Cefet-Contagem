using UnityEngine;

public class NPC_Controler : MonoBehaviour {
    public int NumNPC = 0;          //Numero de NPCs
    public int NumPiv = 0;          //Numero de Pivos
    public int[] IDA;
    public int[] IDN;
    public bool[] esc;
    public float temp = 0f;
    public float MaxTI;             //Tempo Maximo de Intervalo
    public float MaxTA;             //Tempo Maximo de Aula
    public bool Horario = false;

    void Start() {
        IDA = new int[NumNPC];
        IDN = new int[NumNPC];
        esc = new bool[NumNPC];

        ResetEsc();

        for (int i = 0; i < NumNPC; i++) {
            IDN[i] = Random.Range(1, NumNPC + 1);

            if (esc[IDN[i] - 1] == true) {
                i--;
            } else {
                esc[IDN[i] - 1] = true;
            }
        }
    }
    
    void ResetEsc() {
        for (int i = 0; i < NumNPC; i++) {
            esc[i] = false;
        }
    }

    void Update() {
        if (Horario) {
            temp += Time.deltaTime;

            if (temp >= MaxTA) {
                for (int i = 0; i < NumNPC; i++) {
                    IDA[i] = IDN[i];
                }

                for (int i = 0; i < NumNPC; i++) {
                    GameObject obj = GameObject.Find("NPC" + (i+1));
                    obj.tag = "Sair";
                }
                Horario = false;
                temp = 0f;
            }

        } else {

            temp += Time.deltaTime;

            if (temp >= MaxTI) {
                ResetEsc();
                for (int i = 0; i < NumNPC; i++) {
                    IDN[i] = Random.Range(1, NumNPC + 1);

                    if (esc[IDN[i] - 1] == true) {
                        i--;
                    } else if (IDN[i] == IDA[i]) {
                        i--;
                    } else {
                        esc[IDN[i] - 1] = true;
                    }
                }

                for (int i = 0; i < NumNPC; i++) {
                    GameObject obj = GameObject.Find("NPC" + (i+1));
                    obj.tag = "Entrar";
                }
                Horario = true;
                temp = 0f;

            }
        }
    }
}
