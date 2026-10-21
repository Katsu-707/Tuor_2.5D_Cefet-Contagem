using UnityEngine;

public class GerenciaMissao : MonoBehaviour {
    private Player_Desligar DL;
    private bool Des;
    
    // Detectar
    private string ConvName = "";
    private string NpcNam = "";
    private bool Perto = false;
    private bool SemPapo = false;

    void Start() {
        DL = GetComponent<Player_Desligar>();
    }

    void OnTriggerEnter(Collider PArea) {
        if (PArea != null) {
            if (PArea.tag == "NPC") {// Se tiver perto de um npc, não ativa missão
                SemPapo = true;
            }
            if (PArea.tag == "Missao") {
                Perto = true;
            }
        }
    }

    void OnTriggerExit(Collider PArea) {
        if (PArea != null) {
            if (PArea.tag == "NPC") {// Se tiver perto de um npc, não ativa missão
                SemPapo = false;
            }
            if (PArea.tag == "Missao") {
                Perto = false;
            }
        }
    }

    void Update() {
        if (!Des) {
            if (Input.GetKeyDown(KeyCode.F) && Perto && !SemPapo) {
                Debug.Log("teste");
            }
        }
    }

    public void setDes(bool NewDes) {
        Des = NewDes;
    }
}
