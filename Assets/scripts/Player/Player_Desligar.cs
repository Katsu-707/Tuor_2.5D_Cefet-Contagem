using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Desligar : MonoBehaviour {
    //Funcs
    private bool DesligarFuncoes = false;

    //Scripts
    private Player_Animacao     AN;
    private Player_Camera       CM;
    private Player_Movimentacao MV;

    void Start() {
        MV = GetComponent<Player_Movimentacao>();
        CM = GetComponent<Player_Camera>();
        AN = GetComponent<Player_Animacao>();
    }

    void Update() {
        AN.setDes(DesligarFuncoes);
        CM.setDes(DesligarFuncoes);
        MV.setDes(DesligarFuncoes);
    }

    public bool getDes() {
        return DesligarFuncoes;
    }
    public void setDes(bool NewDes) {
        DesligarFuncoes = NewDes;
    }
}