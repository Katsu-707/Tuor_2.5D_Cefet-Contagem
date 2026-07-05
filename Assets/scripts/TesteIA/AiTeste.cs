using UnityEngine;

public class AITeste : MonoBehaviour {

    public AIService ai;
    private string perguntaAtual = "";
    private bool campoFocado = false;

    void Update() {
        // só executa atalhos se o campo de texto não estiver focado
        if (!campoFocado) {
            if (Input.GetKeyDown(KeyCode.R)) {
                ai.LimparHistorico();
                Debug.Log("Histórico limpo!");
            }
        }
    }

    void OnGUI() {
        GUILayout.BeginArea(new Rect(10, 10, 400, 80));
        GUILayout.Label("Pergunta:");

        GUI.SetNextControlName("campoPergunta");
        perguntaAtual = GUILayout.TextField(perguntaAtual, GUILayout.Width(380));

        // detecta se o campo está focado
        campoFocado = (GUI.GetNameOfFocusedControl() == "campoPergunta");

        if (GUILayout.Button("Enviar")) {
            if (perguntaAtual != "") {
                Debug.Log("Enviando: " + perguntaAtual);
                StartCoroutine(ai.Perguntar(perguntaAtual, (resposta) => {
                    Debug.Log("Resposta: " + resposta);
                }));
                perguntaAtual = "";
            }
        }

        GUILayout.EndArea();
    }
}