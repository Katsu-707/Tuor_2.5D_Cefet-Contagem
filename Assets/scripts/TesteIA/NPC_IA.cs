using UnityEngine;

public class NPC_IA : MonoBehaviour {
    public AIService aiService;
    public string tipoNPC = "geral"; // digita no Inspector bibliotecaria, secretaria, coordenador, etc

    void Start() {
        aiService.npcPersonalidade = GetPersonalidade(tipoNPC);
    }

    private string GetPersonalidade(string tipo) {
        switch (tipo.ToLower()) {
            case "bibliotecaria":
                return "Você é a bibliotecária do CEFET-MG Contagem. " +
                       "Responda perguntas sobre o acervo, empréstimos e funcionamento da biblioteca.\n\n" +
                       BibliotecaData.Acervo + "\n\n" + CEFETData.SystemPrompt;

            case "secretaria":
                return "Você é a secretária do CEFET-MG Contagem. " +
                       "Responda perguntas sobre matrículas, documentos, prazos e procedimentos administrativos.\n\n" +
                       CEFETData.SystemPrompt;

            case "coordenador":
                return "Você é o coordenador de Informática do CEFET-MG Contagem. " +
                       "Responda perguntas sobre o curso, grade curricular e professores.\n\n" +
                       CEFETData.SystemPrompt;

            case "ru":
                return "Você é o atendente do Restaurante Universitário do CEFET-MG Contagem. " +
                       "Responda perguntas sobre cardápio, horários e funcionamento do RU.\n\n" +
                       CEFETData.SystemPrompt;

            default:
                return "Você é um guia do CEFET-MG Contagem. Seja breve e direto.\n\n" +
                       CEFETData.SystemPrompt;
        }
    }
}