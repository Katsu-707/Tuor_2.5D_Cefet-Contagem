using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;

public class AIService : MonoBehaviour {

    public string apiKey = "AQ.Ab8RN6Jb8NLVNGaSFJcwBv3qqz9inLyZX3q9MPQSe_muZoAUOg";
    private string url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.1-flash-lite:generateContent";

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

        int inicio = Mathf.Max(0, historicoUser.Count - 8);

        string contents = "";

        for (int i = inicio; i < historicoUser.Count; i++) {
            if (contents != "") contents += ",";
            contents += "{\"role\":\"user\",\"parts\":[{\"text\":\"" + Escape(historicoUser[i]) + "\"}]}";
            if (i < historicoModel.Count) {
                contents += ",{\"role\":\"model\",\"parts\":[{\"text\":\"" + Escape(historicoModel[i]) + "\"}]}";
            }
        }

        string json = "{" +
            "\"system_instruction\":{\"parts\":[{\"text\":\"" + Escape(systemPrompt) + "\"}]}," +
            "\"contents\":[" + contents + "]" +
        "}";

        byte[] body = System.Text.Encoding.UTF8.GetBytes(json);
        string urlFinal = url + "?key=" + apiKey;

        UnityWebRequest req = new UnityWebRequest(urlFinal, "POST");
        req.uploadHandler = new UploadHandlerRaw(body);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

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
        int idx = json.IndexOf("\"text\":");
        if (idx == -1) return "Sem resposta.";
        int inicio = json.IndexOf("\"", idx + 7) + 1;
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