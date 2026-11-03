using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Relogio : MonoBehaviour {

    private World_Render WR;
    private Player_Desligar DL;
    private bool Des = false;
    
    private float TimerVG;
    private bool verRelogio = false;
    private int SwtRelogio = 1;              //Swicth Case para abrir e fechar o relogio
    public CanvasGroup CanvasRelogioG;      //Canvas Group do relogio Grande
    public Image BarraProg;

    void Start() {
        GameObject obj = gameObject.scene.GetRootGameObjects()[0];
        WR = obj.GetComponent<World_Render>();
        DL = GetComponent<Player_Desligar>();
    }

    public void Mapa() {
        float MxTimer = 0.5f;
        CanvasRelogioG.alpha = TimerVG / (MxTimer - 0.15f);
        Color cor = BarraProg.color;
        cor.a = TimerVG / MxTimer;
        BarraProg.color = cor;

        switch (SwtRelogio) {
            case 1:
                if (TimerVG >= MxTimer) {
                    SwtRelogio = 2;
                    TimerVG = MxTimer;
                } else {
                    TimerVG += Time.deltaTime;
                }
                break;
            case 2:
                if (Input.GetKeyDown(KeyCode.N) || Input.GetKeyDown(KeyCode.Escape)) {
                    SwtRelogio = 3;
                }
                break;
            case 3:
                if (TimerVG <= 0f) {
                    SwtRelogio = 1;
                    verRelogio = false;
                    DL.setDes(false);
                    TimerVG = 0;
                } else {
                    TimerVG -= Time.deltaTime;
                }
                break;
        }
    }

    void Update() {
        if (verRelogio) {
            Mapa();
        } else {
            if (Input.GetKeyDown(KeyCode.N) && !Des) {
                verRelogio = true;
                DL.setDes(true);
            }
        }
    }

    public bool getDes() {
        return Des;
    }
    public void setDes(bool NewDes) {
        Des = NewDes;
    }
}