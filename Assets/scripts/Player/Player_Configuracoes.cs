using UnityEngine;

using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class Player_Configuracoes : MonoBehaviour {
    private Player_Desligar DL;
    public TelaLoadCena TLC;
    public UniversalRenderPipelineAsset urp;

    public CanvasGroup Conf;
    public CanvasGroup Conf_Principal;
    public CanvasGroup Conf_Opcoes;
    public Slider SldrQualidade;        //Qualidade da imagem
    public Slider SldrDisRender;        //Distancia de renderizacao de, sombras, npcs, luzes, etc.
    public TMP_Text QualidadeTexto;
    public TMP_Text QualidadeBorda;
    public TMP_Text RenderTexto;
    public TMP_Text RenderBorda;
    public Toggle Check_TourGuiado;

    private bool Des = false;
    private bool CarregarOpcoes = false;
    private int SwtConf = 0;
    private float Timer = 0;
    private float TimerTelas = 0;

    void Start() {
        DL = GetComponent<Player_Desligar>();
    }

    public void CliqueMouse(GameObject obj) {
        switch(obj.name) {
            case "BtVoltar":
                SwtConf = 3;
                break;

            case "BtOpcoes":
                CarregarOpcoes = true;
                break;

            case "BtVoltar_Opcoes":
                CarregarOpcoes = false;
                break;

            case "BtSair":
                SwtConf = 4;
                break;
        }
    }
    public void DesligarObjs() {
        GameObject[] objs = GerenciarCenas.PegarRaizCena("Jogo");

        foreach (GameObject obj in objs) {
            if (obj.activeSelf) {
                DadosGlobais.ObjsDes.Add(obj);
                obj.SetActive(false);
            }
        }
    }

    void Update() {
        float MaxTimer = 1.2f;
        Conf.alpha = Timer / MaxTimer;

        switch (SwtConf) {
            case 0: // Apertar esc para entrar na tela
                if (Input.GetKeyDown(KeyCode.Escape) && !Des) {
                    SwtConf = 1;
                    Conf_Principal.gameObject.SetActive(true);
                    DL.setDes(true);
                }
                break;

            case 1: // Faz a tela aparecer
                if (Timer >= MaxTimer) {
                    SwtConf = 2;
                    Timer = MaxTimer;
                } else {
                    Timer += Time.deltaTime;
                }
                break;

            case 2: // Apertar esc para sair
                Conf_Opcoes.alpha = TimerTelas / 0.6f;
                Conf_Principal.alpha =  1f - (TimerTelas / 0.6f);

                if (Input.GetKeyDown(KeyCode.Escape)) {
                    SwtConf = 3;
                }

                if (CarregarOpcoes) {
                    if (TimerTelas < 0.6f) {
                        Conf_Opcoes.gameObject.SetActive(true);
                        TimerTelas += Time.deltaTime;

                        SldrDisRender.value = DadosGlobais.DisRender;
                        SldrQualidade.value = DadosGlobais.Qualidade;
                        Check_TourGuiado.isOn = DadosGlobais.Tour_Guiado;
                    } else {
                        TimerTelas = 0.6f;
                        Conf_Principal.gameObject.SetActive(false);

                        DadosGlobais.DisRender = SldrDisRender.value;
                        DadosGlobais.Qualidade = SldrQualidade.value;
                        urp.renderScale = SldrQualidade.value / 10;
                        urp.shadowDistance = DadosGlobais.DisRender + 100;
                        DadosGlobais.Tour_Guiado = Check_TourGuiado.isOn;
                    }
                    QualidadeTexto.text = (SldrQualidade.value * 5) + "%";
                    QualidadeBorda.text = (SldrQualidade.value * 5) + "%";
                    RenderTexto.text = SldrDisRender.value + "M";
                    RenderBorda.text = SldrDisRender.value + "M";
                } else {
                    if (TimerTelas > 0f) {
                        TimerTelas -= Time.deltaTime;
                        Conf_Principal.gameObject.SetActive(true);
                    } else {
                        TimerTelas = 0f;
                        Conf_Opcoes.gameObject.SetActive(false);
                    }
                }
                break;

            case 3: // Tira a tela de escolha da frente
                if (Timer < 0) {
                    DL.setDes(false);
                    CarregarOpcoes = false;
                    Conf_Principal.gameObject.SetActive(false);
                    TimerTelas = 0f;
                    Timer = 0f;
                    SwtConf = 0;
                } else {
                    Timer -= Time.deltaTime;
                }
                break;

            case 4: // Voltar pro menu principal
                if (Timer < 0) {
                    if (TLC.getTimer() >= 1.2f) {
                        DL.setDes(false);
                        CarregarOpcoes = false;
                        Conf_Principal.gameObject.SetActive(false);
                        TimerTelas = 0f;
                        Timer = 0f;
                        SwtConf = 0;

                        GerenciarCenas.CarregarMundo("TelaInicial");
                        TLC.ReduzTimer();
                        DesligarObjs();
                    }
                } else {
                    TLC.ContaTimer();
                    Timer -= Time.deltaTime;
                }
                break;
        }
    }
    public void setDes(bool newDes) {
        Des = newDes;
    }
    public float getDisRender() {
        return DadosGlobais.DisRender;
    }
}