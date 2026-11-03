using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using TMPro;

public class TelaInicial : MonoBehaviour {
    public UniversalRenderPipelineAsset urp;

    public CanvasGroup TL; // Tela de Loading
    public bool Funcionando = true;
    public float TempTL = 0f;
    public float MxTemp = 1.6f;

    // Cam
    public GameObject PivoCam;
    public float angulo = 90;


    // Iniciar
    public CanvasGroup TI; // Tela Inicial
    public bool Acao_Iniciar = false;
    public float TempTI = 1f;

    // Opções
    public CanvasGroup TO; // Tela de Opções
    public bool Acao_Opcoes = false;
    public bool Habilitar_Opcoes = true;
    public float TempTO = 0f;

    // Creditos
    public CanvasGroup TC; // Tela de Creditos
    public bool Acao_Creditos = false;
    public bool Habilitar_Creditos = true;
    public float TempTC = 0f;

    // Voltar
    public bool Acao_Voltar = false;

    // Sair
    public bool Acao_Sair = false;

    void Start() {
        urp.renderScale = 0.8f;
    }

    private void TrocarMundo(string mundo) {
        SceneManager.LoadScene(mundo, LoadSceneMode.Single);
    }
    private void CarregarMundo(string mundo) {
        SceneManager.LoadScene(mundo, LoadSceneMode.Additive);
    }
    private void Descarregar_TelaInicial() {
        SceneManager.UnloadSceneAsync("TelaInicial");
    }

    public void CliqueBotao(GameObject botao) {
        if (Funcionando) {
            switch (botao.name) {
                case "BotaoIniciar":
                    Acao_Iniciar = true;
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

    private bool HabilitarTI(bool ativar) {
        if (ativar) {
            if (TempTI >= MxTemp) {
                TempTI = MxTemp;
                return true;
            } else {
                TempTI += Time.deltaTime;
            }
            return false;
        } else {
            if (TempTI <= 0) {
                TempTI = 0;
                return true;
            } else {
                TempTI -= Time.deltaTime;
            }
            return false;
        }
    }

    void Update() {
        angulo += 6 * Time.deltaTime;
        angulo %= 360;
        PivoCam.transform.localRotation = Quaternion.Euler(0f, angulo, 0f);

        TI.alpha = TempTI/MxTemp;
        TL.alpha = TempTL/MxTemp;
        TO.alpha = TempTO/MxTemp;
        TC.alpha = TempTC/MxTemp;

        if (Acao_Iniciar) {
            if (TempTL >= MxTemp + 1f) {
                Acao_Iniciar = false;
                TempTL = MxTemp;
                TrocarMundo("Jogo");
            } else {
                TempTL += Time.deltaTime;
            }
        }
        

        if (Acao_Opcoes) {
            if (Habilitar_Opcoes) {
                if (HabilitarTI(false)) {
                    if (TempTO >= MxTemp) {
                        TempTO = MxTemp;
                        Funcionando = true;

                        if (Acao_Voltar) {
                            Acao_Voltar = false;
                            Habilitar_Opcoes = false;
                        }
                    } else {
                        TempTO += Time.deltaTime;
                        Funcionando = false;
                        TI.gameObject.SetActive(false);
                    }
                }
            } else {
                if (TempTO <= 0) {
                    TempTO = 0;

                    if (HabilitarTI(true)) {
                        Habilitar_Opcoes = true;
                        Acao_Opcoes = false;
                        Funcionando = true;
                        TO.gameObject.SetActive(false);
                    }
                } else {
                    TempTO -= Time.deltaTime;
                    Funcionando = false;
                }
            }
        }

        if (Acao_Creditos) {
            if (Habilitar_Creditos) {
                if (HabilitarTI(false)) {
                    if (TempTC >= MxTemp) {
                        TempTC = MxTemp;
                        Funcionando = true;

                        if (Acao_Voltar) {
                            Acao_Voltar = false;
                            Habilitar_Creditos = false;
                        }
                    } else {
                        TempTC += Time.deltaTime;
                        Funcionando = false;
                        TI.gameObject.SetActive(false);
                    }
                }
            } else {
                if (TempTC <= 0) {
                    TempTC = 0;

                    if (HabilitarTI(true)) {
                        Habilitar_Creditos = true;
                        Acao_Creditos = false;
                        Funcionando = true;
                        TC.gameObject.SetActive(false);
                    }
                } else {
                    TempTC -= Time.deltaTime;
                    Funcionando = false;
                }
            }
        }

        if (Acao_Sair) {
            Acao_Sair = false;
        }
    }
}