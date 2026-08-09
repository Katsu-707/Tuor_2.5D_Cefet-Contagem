using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;

public class AIService : MonoBehaviour {

    public string apiKey = "AQ.Ab8RN6Jb8NLVNGaSFJcwBv3qqz9inLyZX3q9MPQSe_muZoAUOg";
    private string url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.1-flash-lite:generateContent";
    private string modelo = "llama-3.1-8b-instant";

    private List<string> historicoUser = new List<string>();
    private List<string> historicoModel = new List<string>();

    private string systemPrompt = "Você é um NPC guia do CEFET-MG Contagem. " +
                                  "Responda apenas perguntas sobre o campus. " +
                                  "Seja breve e direto. " +
                                  "Se não souber, diga que não tem essa informação.";

    public void LimparHistorico() {
        historicoUser.Clear();
        historicoModel.Clear();
    }

    public IEnumerator Perguntar(string pergunta, System.Action<string> callback) {

        historicoUser.Add(pergunta);

        // limita o histórico às últimas 8 mensagens
        int inicio = Mathf.Max(0, historicoUser.Count - 8);

        string mensagens = "{\"role\":\"system\",\"content\":\"" + Escape(systemPrompt) + "\"}";

        for (int i = inicio; i < historicoUser.Count; i++) {
            mensagens += ",{\"role\":\"user\",\"content\":\"" + Escape(historicoUser[i]) + "\"}";
            if (i < historicoModel.Count) {
                mensagens += ",{\"role\":\"assistant\",\"content\":\"" + Escape(historicoModel[i]) + "\"}";
            }
        }

        string json = "{" +
            "\"model\":\"" + modelo + "\"," +
            "\"messages\":[" + mensagens + "]," +
            "\"max_tokens\":300," +
            "\"temperature\":0.7" +
        "}";

        byte[] body = System.Text.Encoding.UTF8.GetBytes(json);

        UnityWebRequest req = new UnityWebRequest(url, "POST");
        req.uploadHandler = new UploadHandlerRaw(body);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.SetRequestHeader("Authorization", "Bearer " + apiKey);

        yield return req.SendWebRequest();

        if (req.result == UnityWebRequest.Result.Success) {
            string resposta = ExtrairTexto(req.downloadHandler.text);
            historicoModel.Add(resposta);
            callback(resposta);
        } else {
            Debug.LogError("Erro na API: " + req.error);
            Debug.LogError("Resposta: " + req.downloadHandler.text);
            callback("Desculpe, não consegui me conectar agora.");
        }
    }

    private string ExtrairTexto(string json) {
        int idx = json.IndexOf("\"content\":");
        if (idx == -1) return "Sem resposta.";
        int inicio = json.IndexOf("\"", idx + 10) + 1;
        int fim = json.IndexOf("\"", inicio);
        return json.Substring(inicio, fim - inicio);
    }

    private string Escape(string texto) {
        return texto
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace("\n", "\\n")
            .Replace("\r", "");
    }
}