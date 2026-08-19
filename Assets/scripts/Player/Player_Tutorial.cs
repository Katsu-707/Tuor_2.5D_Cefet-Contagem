using UnityEngine;

public class Player_Tutorial : MonoBehaviour {
    private Player_Desligar DL;

    public CanvasGroup Tutorial;
    private bool Des = false;
    private int Tutor = 0;
    private float TTr = 0;

    void Start() {
        DL = GetComponent<Player_Desligar>();
    }

    void Update() {
        float MTTr = 1.2f;
        Tutorial.alpha = TTr / MTTr;

        switch (Tutor) {
            case 0: // Apertar T para entrar na tela
                if (Input.GetKeyDown(KeyCode.T) && !Des) {
                    Tutor = 1;
                    DL.setDes(true);
                }
                break;

            case 1: // Faz a tela aparecer
                if (TTr >= MTTr) {
                    Tutor = 2;
                    TTr = MTTr;
                } else {
                    TTr += Time.deltaTime;
                }
                break;

            case 2: // Apertar T ou esc para sair
                if (Input.GetKeyDown(KeyCode.T) || Input.GetKeyDown(KeyCode.Escape)) {
                    Tutor = 3;
                }
                break;

            case 3: // Tira a tela de escolha da frente
                if (TTr < 0) {
                    DL.setDes(false);
                    TTr = 0f;
                    Tutor = 0;
                } else {
                    TTr -= Time.deltaTime;
                }
                break;
        }
    }
    public void setDes(bool newDes) {
        Des = newDes;
    }
}