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
    private Player_Tutorial      TT;
    private Player_Configuracoes CF;
    private Missoes              MS;

    void Start() {
        MV = GetComponent<Player_Movimentacao>();
        PF = GetComponent<Player_Falas>();
        CM = GetComponent<Player_Camera>();
        AN = GetComponent<Player_Animacao>();
        MM = GetComponent<Player_MiniMapa>();
        RL = GetComponent<Player_Relogio>();
        IA = GetComponent<Player_IA>();
        TT = GetComponent<Player_Tutorial>();
        CF = GetComponent<Player_Configuracoes>();
        MS = GetComponent<Missoes>();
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
        TT.setDes(NewDes);
        CF.setDes(NewDes);
        MS.setDes(NewDes);
    }
}