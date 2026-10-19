using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(NPC_IA))]
public class NPC_ConversaIA : MonoBehaviour
{
    private NPC_IA configuracao;
    private AIService servico;
    private string tipoAnterior;

    private readonly List<AIService.MensagemIA> historico = new List<AIService.MensagemIA>();

    public bool EstaRespondendo { get; private set; }

    private void Awake()
    {
        configuracao = GetComponent<NPC_IA>();
        ResolverServico();
    }

    private void ResolverServico()
    {
        if (configuracao == null)
            configuracao = GetComponent<NPC_IA>();

        if (configuracao != null && configuracao.aiService != null)
            servico = configuracao.aiService;
        else if (servico == null)
            servico = FindObjectOfType<AIService>();
    }

    public void Perguntar(string pergunta, Action<string> aoReceberResposta)
    {
        if (EstaRespondendo)
        {
            aoReceberResposta?.Invoke("Aguarde a resposta anterior deste personagem.");
            return;
        }

        if (string.IsNullOrWhiteSpace(pergunta))
        {
            aoReceberResposta?.Invoke("Digite uma pergunta para conversar.");
            return;
        }

        ResolverServico();
        if (configuracao == null || servico == null)
        {
            aoReceberResposta?.Invoke("A conversa com IA não está configurada neste personagem.");
            return;
        }

        string tipoAtual = (configuracao.tipoNPC ?? "geral").Trim().ToLowerInvariant();
        if (tipoAtual != tipoAnterior)
        {
            historico.Clear();
            tipoAnterior = tipoAtual;
        }

        StartCoroutine(ExecutarPergunta(pergunta, configuracao.GetPersonalidade(), aoReceberResposta));
    }

    private IEnumerator ExecutarPergunta(
        string pergunta,
        string personalidade,
        Action<string> aoReceberResposta)
    {
        EstaRespondendo = true;

        yield return StartCoroutine(servico.PerguntarNPC(
            pergunta,
            personalidade,
            historico,
            (resposta, sucesso) => aoReceberResposta?.Invoke(resposta)
        ));

        EstaRespondendo = false;
    }


    public void LimparHistorico()
    {
        if (!EstaRespondendo)
            historico.Clear();
    }

}
