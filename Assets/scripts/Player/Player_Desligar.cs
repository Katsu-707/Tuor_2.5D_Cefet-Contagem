using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Desligar : MonoBehaviour {
    //Funcs
    private bool DesligarFuncoes = false;

    //Scripts
    private Player_Animacao      AN;
    private Player_Falas         PF;
    private Player_Camera        CM;
    private Player_Movimentacao  MV;
    private Player_MiniMapa      MM;
    private Player_Relogio       RL;
    private Player_IA            IA;
    private Player_Tutorial      PT;
    private Player_Configuracoes CF;

    void Start() {
        MV = GetComponent<Player_Movimentacao>();
        PF = GetComponent<Player_Falas>();
        CM = GetComponent<Player_Camera>();
        AN = GetComponent<Player_Animacao>();
        MM = GetComponent<Player_MiniMapa>();
        RL = GetComponent<Player_Relogio>();
        IA = GetComponent<Player_IA>();
        PT = GetComponent<Player_Tutorial>();
        CF = GetComponent<Player_Configuracoes>();
    }

    public bool getDes() {
        return DesligarFuncoes;
    }
    public void setDes(bool NewDes) {
        DesligarFuncoes = NewDes;
        AN.setDes(NewDes);
        PF.setDes(NewDes);
        CM.setDes(NewDes);
        MV.setDes(NewDes);
        MM.setDes(NewDes);
        RL.setDes(NewDes);
        IA.setDes(NewDes);
        PT.setDes(NewDes);
        CF.setDes(NewDes);
    }
}