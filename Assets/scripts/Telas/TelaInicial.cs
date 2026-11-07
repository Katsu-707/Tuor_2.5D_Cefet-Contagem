using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using TMPro;

public class TelaInicial : MonoBehaviour {
    public UniversalRenderPipelineAsset urp;

    public CanvasGroup TL; // Tela de Loading
    private bool Funcionando = true;
    private float TempTL = 0f;
    private float MxTemp = 0.8f;

    // Cam
    public GameObject PivoCam;
    private float angulo = 90;


    // Iniciar
    public CanvasGroup TI; // Tela Inicial
    private bool Acao_Iniciar = false;
    private float TempTI = 1f;

    // Modos de Jogo
    public CanvasGroup MJ; // Modos de jogo
    private bool Acao_Escolher = false;
    private bool Acao_Desligar = false;
    private int id_esc = -1;
    private float TempMJ = 0f;

    // Opções
    public CanvasGroup TO; // Tela de Opções
    private bool Acao_Opcoes = false;
    private bool Habilitar_Opcoes = true;
    private float TempTO = 0f;

    public Slider SldrQualidade;        //Qualidade da imagem
    public Slider SldrDisRender;        //Distancia de renderizacao de, sombras, npcs, luzes, etc.
    public Toggle Check_TourGuiado;     // Com Tour ou sem
    public Slider SldrMusica;           // Volume da Musica
    public Slider SldrSonsFundo;        // Volume dos Sons de Fundo
    public Slider SldrEfeitos;          // Volume dos Efeitos Sonoros

    public TMP_Text QualidadeTexto;
    public TMP_Text QualidadeBorda;
    public TMP_Text RenderTexto;
    public TMP_Text RenderBorda;

    public TMP_Text MusicaTexto;
    public TMP_Text MusicaBorda;
    public TMP_Text SomFundoTexto;
    public TMP_Text SomFundoBorda;
    public TMP_Text EfeitoTexto;
    public TMP_Text EfeitoBorda;

    // Creditos
    public CanvasGroup TC; // Tela de Creditos
    private bool Acao_Creditos = false;
    private bool Habilitar_Creditos = true;
    private float TempTC = 0f;

    // Voltar
    private bool Acao_Voltar = false;

    // Sair
    private bool Acao_Sair = false;

    void Start() {
        urp.renderScale = 0.8f;
    }

    public void CliqueBotao(GameObject botao) {
        if (Funcionando) {
            switch (botao.name) {
                case "BotaoIniciar":
                    Acao_Iniciar = true;
                    break;

                case "BotaoExploracao":
                    id_esc = 0;
                    Acao_Escolher = true;
                    break;

                case "BotaoTourGuiado":
                    id_esc = 1;
                    Acao_Escolher = true;
                    break;

                case "BotaoVoltar_Esc":
                    id_esc = 2;
                    Acao_Escolher = true;
                    break;

                case "BotaoOpcoes":
                    Acao_Opcoes = true;
                    TO.gameObject.SetActive(true);
                    break;

                case "BotaoCreditos":
                    Acao_Creditos = true;
                    TC.gameObject.SetActive(true);
                    break;

                case "BotaoVoltar":
                    Acao_Voltar = true;
                    TI.gameObject.SetActive(true);
                    break;

                case "BotaoSair":
                    Acao_Sair = true;
                    break;
            }
        }
    }

    private bool HabilitarTela(bool ativar, ref float Temp) {
        if (ativar) {
            if (Temp >= MxTemp) {
                Temp = MxTemp;
                return true;
            } else {
                Temp += Time.deltaTime;
            }
            return false;
        } else {
            if (Temp <= 0) {
                Temp = 0;
                return true;
            } else {
                Temp -= Time.deltaTime;
            }
            return false;
        }
    }
    private void CarregarCena() {
        if (TempTL >= MxTemp + 1f) {
            Acao_Iniciar = false;
            TempTL = MxTemp;
            id_esc = -1;

            if (GerenciarCenas.VerificarCena("Jogo")) {
                GerenciarCenas.Descarregar_TelaInicial();

                foreach (GameObject obj in DadosGlobais.ObjsDes) {
                    obj.SetActive(true);
                }
            } else {
                GerenciarCenas.TrocarMundo("Jogo");
            }
        } else {
            TempTL += Time.deltaTime;
        }
    }

    void Update() {
        angulo += 6 * Time.deltaTime;
        angulo %= 360;
        PivoCam.transform.localRotation = Quaternion.Euler(0f, angulo, 0f);

        TI.alpha = TempTI/MxTemp;
        MJ.alpha = TempMJ/MxTemp;
        TL.alpha = TempTL/MxTemp;
        TO.alpha = TempTO/MxTemp;
        TC.alpha = TempTC/MxTemp;

        if (Acao_Iniciar) {
            if (HabilitarTela(false, ref TempTI)) {
                TI.gameObject.SetActive(false);
                MJ.gameObject.SetActive(true);

                if (HabilitarTela(true, ref TempMJ)) {
                    Funcionando = true;

                    if (Acao_Escolher) {
                        Funcionando = false;
                        Acao_Desligar = true;
                        Acao_Iniciar = false;
                        Acao_Escolher = false;
                    }
                }
            } else {
                Funcionando = false;
            }
        }
        
        if (Acao_Desligar) {
            if (HabilitarTela(false, ref TempMJ)) {
                switch (id_esc) {
                    case 0:
                        DadosGlobais.Tour_Guiado = false;
                        CarregarCena();
                        break;
                    case 1:
                        DadosGlobais.Tour_Guiado = true;
                        CarregarCena();
                        break;
                    case 2:
                        TI.gameObject.SetActive(true);
                        MJ.gameObject.SetActive(false);
                        if (HabilitarTela(true, ref TempTI)) {
                            Acao_Desligar = false;
                            Funcionando = true;
                            id_esc = -1;
                        }
                        break;
                }
            }
        }

        if (Acao_Opcoes) {
            if (Habilitar_Opcoes) {
                if (HabilitarTela(false, ref TempTI)) {
                    if (HabilitarTela(true, ref TempTO)) {
                        Funcionando = true;
                        
                        DadosGlobais.DisRender       = SldrDisRender.value;
                        DadosGlobais.Qualidade       = SldrQualidade.value;
                        DadosGlobais.Tour_Guiado     = Check_TourGuiado.isOn;

                        urp.renderScale              = DadosGlobais.Qualidade / 10;
                        urp.shadowDistance           = DadosGlobais.DisRender + 100;
                        
                        DadosGlobais.VolumeMusica    = SldrMusica.value / 100;
                        DadosGlobais.VolumeSonsFundo = SldrSonsFundo.value / 100;
                        DadosGlobais.VolumeEfeitos   = SldrEfeitos.value / 100;

                        if (Acao_Voltar) {
                            Acao_Voltar = false;
                            Habilitar_Opcoes = false;
                        }
                    } else {
                        SldrDisRender.value   = DadosGlobais.DisRender;
                        SldrQualidade.value   = DadosGlobais.Qualidade;
                        Check_TourGuiado.isOn = DadosGlobais.Tour_Guiado;
                        SldrMusica.value      = DadosGlobais.VolumeMusica * 100;
                        SldrSonsFundo.value   = DadosGlobais.VolumeSonsFundo * 100;
                        SldrEfeitos.value     = DadosGlobais.VolumeEfeitos * 100;
                        
                        Funcionando = false;
                        TI.gameObject.SetActive(false);
                    }

                    QualidadeTexto.text = (SldrQualidade.value * 5) + "%";
                    QualidadeBorda.text = (SldrQualidade.value * 5) + "%";
                    RenderTexto.text = SldrDisRender.value + "M";
                    RenderBorda.text = SldrDisRender.value + "M";
                    
                    MusicaTexto.text   = SldrMusica.value    + "%";
                    MusicaBorda.text   = SldrMusica.value    + "%";
                    SomFundoTexto.text = SldrSonsFundo.value + "%";
                    SomFundoBorda.text = SldrSonsFundo.value + "%";
                    EfeitoTexto.text   = SldrEfeitos.value   + "%";
                    EfeitoBorda.text   = SldrEfeitos.value   + "%";
                }
            } else {
                if (HabilitarTela(false, ref TempTO)) {
                    if (HabilitarTela(true, ref TempTI)) {
                        Habilitar_Opcoes = true;
                        Acao_Opcoes = false;
                        Funcionando = true;
                        TO.gameObject.SetActive(false);
                    }
                } else {
                    Funcionando = false;
                }
            }
        }

        if (Acao_Creditos) {
            if (Habilitar_Creditos) {
                if (HabilitarTela(false, ref TempTI)) {
                    if (HabilitarTela(true, ref TempTC)) {
                        Funcionando = true;

                        if (Acao_Voltar) {
                            Acao_Voltar = false;
                            Habilitar_Creditos = false;
                        }
                    } else {
                        Funcionando = false;
                        TI.gameObject.SetActive(false);
                    }
                }
            } else {
                if (HabilitarTela(false, ref TempTC)) {
                    if (HabilitarTela(true, ref TempTI)) {
                        Habilitar_Creditos = true;
                        Acao_Creditos = false;
                        Funcionando = true;
                        TC.gameObject.SetActive(false);
                    }
                } else {
                    Funcionando = false;
                }
            }
        }

        if (Acao_Sair) {
            Application.Quit();
        }
    }
}