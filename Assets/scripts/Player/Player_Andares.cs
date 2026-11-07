using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Andares : MonoBehaviour {

    //Script
    private World_Render    WR;
    private Player_Desligar DL;
    private Player_MiniMapa MM;
    private Player_Sons     PS;

    //Detectar
    private bool OnArea = false;
    private bool Troca = false;
    private bool Perto = false;
    private bool Mv = false;
    private bool EscFeita = false;
    
    private float Tlo = 0f;
    private float Tmv = 0f;

    public CanvasGroup CGLoad;
    public CanvasGroup EscAndar;
    private int Mover = 0;
    private int NewAndar = 0;

    void Start() {
        GameObject obj = GameObject.Find("World_Render");
        WR = obj.GetComponent<World_Render>();

        DL = GetComponent<Player_Desligar>();
        MM = GetComponent<Player_MiniMapa>();
        PS = GetComponent<Player_Sons>();
    }

    void OnTriggerEnter(Collider PArea) {
        if (PArea != null) {
            if (PArea.tag == "PortaDeAndar") {
                Perto = true;
                OnArea = true;
            }
        }
    }

    void OnTriggerExit(Collider PArea) {
        if (PArea != null) {
            if (PArea.tag == "PortaDeAndar") {
                Perto = false;
                OnArea = false;
            }
        }
    }

    public void CliqueMouse(GameObject obj) {
        switch(obj.name) {
            case "Bt0":
                NewAndar = 0;
                EscFeita = true;
                break;

            case "Bt1":
                NewAndar = 1;
                EscFeita = true;
                break;

            case "Bt2":
                NewAndar = 2;
                EscFeita = true;
                break;

            case "Bt3":
                NewAndar = 3;
                EscFeita = true;
                break;

            case "Bt4":
                NewAndar = 4;
                EscFeita = true;
                break;

            case "Bt5":
                NewAndar = 5;
                EscFeita = true;
                break;

        }
    }

    void Update() {
        if (OnArea) {
            if (Input.GetKeyDown(KeyCode.F)) {
                Troca = true;
                Tmv = 0f;
                OnArea = false;
            }
        }

        if (Troca) {
            DL.setDes(true);
            float MxTmv = 0.8f;
            float MxTlo = 1.2f;
            EscAndar.alpha = Tmv / MxTmv;
            CGLoad.alpha = Tlo / MxTlo;

            switch (Mover) {
                case 0: // Faz a tela de escolha de andar aparecer
                    EscAndar.gameObject.SetActive(true);
                    if (Tmv >= MxTmv) {
                        Mover = 1;
                        Tmv = MxTmv;
                    } else {
                        Tmv += Time.deltaTime;
                    }
                    break;

                case 1: // Tela de escolha do andar, com (Mouse) para escolher e (Esc) para sair
                    if (Input.GetKeyDown(KeyCode.Escape)) { //Sair
                        Mover = 6;
                    }
                    if (EscFeita) { //Confirmar
                        if (WR.getAndar() == NewAndar) {
                            Mover = 6;
                        } else {
                            Mover = 2;
                        }
                        EscFeita = false;
                    }
                    break;

                case 2: // Tira a tela de escolha da frente
                    if (Tmv < 0) {
                        EscAndar.gameObject.SetActive(false);
                        PS.TocarEfeito("Elevador");
                        Tmv = 0f;
                        Mover = 3;
                    } else {
                        Tmv -= Time.deltaTime;
                    }
                    break;

                case 3: // Escurecer da tela
                    if (Tlo >= MxTlo) { //Momento em que a tela esta totalmente escura
                        Tlo = MxTlo;
                        MM.setTroca(NewAndar);
                        Mv = true;
                        Mover = 4;
                    } else {            //Tela escurecendo
                        Tlo += Time.deltaTime;
                    }
                    break;

                case 4: // Tempo com a tela escura
                    if (Tlo >= 2.2f) {
                        Tlo = MxTlo;
                        Mover = 5;
                    } else {
                        Tlo += Time.deltaTime;
                    }
                    break;

                case 5: // Enclarecer da tela
                    if (Tlo <= 0f) {
                        if (Perto) {
                            OnArea = true;
                        } else {
                            OnArea = false;
                        }

                        Troca = false;
                        DL.setDes(false);
                        WR.setTDE(true);
                        Tlo = 0f;
                        Mover = 0;
                    } else {
                        Tlo -= Time.deltaTime;
                    }
                    break;
                case 6: // Fechando a tela sem ativar o resto
                    if (Tmv < 0) {
                        if (Perto) {
                            OnArea = true;
                        } else {
                            OnArea = false;
                        }

                        Tmv = 0f;
                        Troca = false;
                        DL.setDes(false);
                        EscAndar.gameObject.SetActive(false);
                        Mover = 0;
                    } else {
                        Tmv -= Time.deltaTime;
                    }
                    break;
            }
        }
    }

    public bool getMv() {
        return Mv;
    }
    public void setMv(bool NewMv) {
        Mv = NewMv;
    }
    public int getNewAndar() {
        return NewAndar;
    }
}