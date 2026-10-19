using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class AIService : MonoBehaviour
{
    public Player_IA IA;
    public string apiKey = "AQ.Ab8RN6Jb8NLVNGaSFJcwBv3qqz9inLyZX3q9MPQSe_muZoAUOg";
    public bool estaAguardando;
    public string npcPersonalidade = "Você é um guia do CEFET-MG Contagem.";

    private const string Url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.1-flash-lite:generateContent";
    private readonly List<MensagemIA> historicoAssistente = new List<MensagemIA>();

    [Serializable]
    public class MensagemIA
    {
        public string role;
        public string text;

        public MensagemIA(string papel, string texto)
        {
            role = papel;
            text = texto;
        }
    }

    public void LimparHistorico()
    {
        historicoAssistente.Clear();
    }

    public IEnumerator Perguntar(string pergunta)
    {
        if (estaAguardando || string.IsNullOrWhiteSpace(pergunta))
            yield break;

        estaAguardando = true;
        string respostaFinal = "Não foi possível consultar o Gemini.";

        yield return EnviarPergunta(
            pergunta,
            npcPersonalidade,
            historicoAssistente,
            (resposta, sucesso) => respostaFinal = resposta
        );

        estaAguardando = false;
        if (IA != null)
            IA.setResp(respostaFinal);
    }

    public IEnumerator PerguntarNPC(
        string pergunta,
        string personalidade,
        List<MensagemIA> historicoDoNPC,
        Action<string, bool> aoResponder)
    {
        if (historicoDoNPC == null)
        {
            aoResponder?.Invoke("Histórico do NPC não configurado.", false);
            yield break;
        }

        if (string.IsNullOrWhiteSpace(pergunta))
        {
            aoResponder?.Invoke("Digite uma pergunta para conversar.", false);
            yield break;
        }

        yield return EnviarPergunta(pergunta, personalidade, historicoDoNPC, aoResponder);
    }

    private IEnumerator EnviarPergunta(
        string pergunta,
        string personalidade,
        List<MensagemIA> historico,
        Action<string, bool> aoResponder)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            aoResponder?.Invoke("Configure a chave Gemini no AIService.", false);
            yield break;
        }

        List<Conteudo> mensagens = new List<Conteudo>();
        for (int i = Mathf.Max(0, historico.Count - 16); i < historico.Count; i++)
            mensagens.Add(new Conteudo(historico[i].role, historico[i].text));

        mensagens.Add(new Conteudo("user", pergunta));

        Requisicao dados = new Requisicao
        {
            system_instruction = new Instrucao((personalidade ?? "") + "\n\n" + CEFETData.SystemPrompt),
            contents = mensagens
        };

        byte[] corpo = Encoding.UTF8.GetBytes(JsonUtility.ToJson(dados));

        using (UnityWebRequest req = new UnityWebRequest(Url + "?key=" + UnityWebRequest.EscapeURL(apiKey), "POST"))
        {
            req.uploadHandler = new UploadHandlerRaw(corpo);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");
            req.timeout = 60;

            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning("Gemini: HTTP " + req.responseCode + " - " + req.error);
                string erro = req.responseCode == 429
                    ? "Limite de requisições atingido. Tente novamente em instantes."
                    : req.responseCode == 503
                        ? "O Gemini está sobrecarregado. Tente novamente."
                        : "Não foi possível consultar o Gemini (HTTP " + req.responseCode + ").";
                aoResponder?.Invoke(erro, false);
                yield break;
            }

            string resposta = ExtrairResposta(req.downloadHandler.text);
            if (string.IsNullOrWhiteSpace(resposta))
            {
                aoResponder?.Invoke("O Gemini não retornou uma resposta em texto.", false);
                yield break;
            }

            historico.Add(new MensagemIA("user", pergunta));
            historico.Add(new MensagemIA("model", resposta));
            if (historico.Count > 16)
                historico.RemoveRange(0, historico.Count - 16);

            aoResponder?.Invoke(resposta, true);
        }
    }

    private static string ExtrairResposta(string json)
    {
        try
        {
            Resposta dados = JsonUtility.FromJson<Resposta>(json);
            if (dados?.candidates == null || dados.candidates.Count == 0 ||
                dados.candidates[0]?.content?.parts == null)
                return null;

            StringBuilder texto = new StringBuilder();
            foreach (ParteResposta parte in dados.candidates[0].content.parts)
            {
                if (parte == null || parte.thought || string.IsNullOrEmpty(parte.text))
                    continue;
                if (texto.Length > 0)
                    texto.Append('\n');
                texto.Append(parte.text);
            }
            return texto.ToString();
        }
        catch (Exception e)
        {
            Debug.LogWarning("Erro ao interpretar resposta do Gemini: " + e.Message);
            return null;
        }
    }

    [Serializable]
    private class Parte
    {
        public string text;
        public Parte(string valor) { text = valor; }
    }

    [Serializable]
    private class Instrucao
    {
        public List<Parte> parts;
        public Instrucao(string texto) { parts = new List<Parte> { new Parte(texto) }; }
    }

    [Serializable]
    private class Conteudo
    {
        public string role;
        public List<Parte> parts;
        public Conteudo(string papel, string texto)
        {
            role = papel;
            parts = new List<Parte> { new Parte(texto) };
        }
    }

    [Serializable]
    private class Requisicao
    {
        public Instrucao system_instruction;
        public List<Conteudo> contents;
    }

    [Serializable]
    private class ParteResposta
    {
        public string text;
        public bool thought;
    }

    [Serializable]
    private class ConteudoResposta { public List<ParteResposta> parts; }

    [Serializable]
    private class Candidato { public ConteudoResposta content; }

    [Serializable]
    private class Resposta { public List<Candidato> candidates; }
}
