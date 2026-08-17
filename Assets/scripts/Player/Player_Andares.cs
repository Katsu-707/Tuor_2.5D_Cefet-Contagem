using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Andares : MonoBehaviour {

    //Script
    private World_Render WR;
    private Player_Desligar DL;
    private Player_MiniMapa MM;

    //Detectar
    private bool OnArea = false;
    private bool Troca = false;
    private bool Perto = false;
    private bool Mv = false;
    
    private float Tlo = 0f;
    private float Tmv = 0f;

    public CanvasGroup CGLoad;
    public CanvasGroup EscAndar;
    public GameObject[] EscBotao = new GameObject[6];
    private int Mover = 0;
    private int EscAndarX = 0;
    private int EscAndarY = 0;
    private int NewAndar = 0;

    void Start() {
        GameObject obj = GameObject.Find("World_Render");
        WR = obj.GetComponent<World_Render>();

        DL = GetComponent<Player_Desligar>();
        MM = GetComponent<Player_MiniMapa>();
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
                    if (Tmv >= MxTmv) {
                        Mover = 1;
                        Tmv = MxTmv;
                    } else {
                        Tmv += Time.deltaTime;
                    }
                    break;

                case 1: // Tela de escolha do andar, com (F) para confirmar e (T) para sair
                    for (int i = 0; i <= 5; i++) {
                        if (i == EscAndarX + (EscAndarY * 2)) {
                            EscBotao[i].SetActive(true);
                        } else {
                            EscBotao[i].SetActive(false);
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.W)) {
                        if (EscAndarY == 1) {
                            EscAndarY = 0;
                        } else {
                            EscAndarY++;
                        }
                    }
                    if (Input.GetKeyDown(KeyCode.S)) {
                        if (EscAndarY == 0) {
                            EscAndarY = 1;
                        } else {
                            EscAndarY--;
                        }
                    }
                    if (Input.GetKeyDown(KeyCode.A)) {
                        if (EscAndarX == 0) {
                            EscAndarX = 1;
                        } else {
                            EscAndarX = 0;
                        }
                    }
                    if (Input.GetKeyDown(KeyCode.D)) {
                        if (EscAndarX == 1) {
                            EscAndarX = 0;
                        } else {
                            EscAndarX = 1;
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.Escape)) { //Sair
                        Mover = 6;
                    }
                    if (Input.GetKeyDown(KeyCode.F)) { //Confirmar
                        if (WR.getAndar() == EscAndarX + (EscAndarY * 2)) {
                            Mover = 6;
                        } else {
                            NewAndar = EscAndarX + (EscAndarY * 2);
                            Mover = 2;
                        }
                    }
                    break;

                case 2: // Tira a tela de escolha da frente
                    if (Tmv < 0) {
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