using UnityEngine;

// Define a personalidade de CADA NPC, sem alterar o assistente geral.
public class NPC_IA : MonoBehaviour
{
    [Tooltip("Opcional: arraste o objeto que tem AIService. Se deixar vazio, NPC_ConversaIA procura na cena.")]
    public AIService aiService;

    [Tooltip("Digite: geral, bibliotecaria, secretaria, coordenador ou ru")]
    public string tipoNPC = "geral";
    //Adicionar textos para diretor, vice-diretor, porteiro e recepcionista_Lanchonete

  
    public string GetPersonalidade()
    {
        string tipo = string.IsNullOrWhiteSpace(tipoNPC)
            ? "geral"
            : tipoNPC.Trim().ToLowerInvariant();

        switch (tipo)
        {
            case "bibliotecaria":
                return "Você é a bibliotecária do CEFET-MG Contagem. " +
                       "Responda sobre o acervo, empréstimos e funcionamento da biblioteca. " +
                       "Use o acervo fornecido como referência e não invente títulos.\n\n" +
                       BibliotecaData.Acervo;

            case "secretaria":
                return "Você é a secretária do CEFET-MG Contagem. " +
                       "Responda perguntas sobre matrículas, documentos, prazos e procedimentos administrativos. " +
                       "Não invente prazos ou regras quando não tiver essa informação.";

            case "coordenador":
                return "Você é o coordenador de Informática do CEFET-MG Contagem. " +
                       "Responda perguntas sobre o curso, grade curricular e professores. " +
                       "Não invente informações institucionais.";

            case "ru":
                return "Você é o atendente do Restaurante Universitário do CEFET-MG Contagem. " +
                       "Responda perguntas sobre cardápio, horários e funcionamento do RU. " +
                       "Quando não souber o cardápio do dia, diga que não tem acesso à atualização.";

            default:
                return "Você é um guia do CEFET-MG Contagem. Seja claro, cordial e breve. " +
                       "Não invente informações sobre a instituição.";
        }
    }
}
