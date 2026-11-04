using UnityEngine;

public class TourFalas : MonoBehaviour {
    public string[][] Textos = new string[10][];

    void Start() {
        Textos[0] = new string[3]; // Portaria
        Textos[0][0] = "Seja bem vindo ao Tour Virtual pelo Cefet Campus Contagem!";
        Textos[0][1] = "Aproveite o Tour, interaja com os estudantes e você pode acabar descobrindo coisas sobre o campus.";
        Textos[0][2] = "Está é a portaria, mais a frente está o prédio principal do Campus.";

        Textos[1] = new string[2]; // Refeitório
        Textos[1][0] = "O refeitório é um espaço destinado à alimentação dos estudantes e demais membros da comunidade escolar.";
        Textos[1][1] = "Além de oferecer refeições, proporciona um ambiente de convivência e interação durante os intervalos das atividades acadêmicas.";

        Textos[2] = new string[2]; // Lanchonete
        Textos[2][0] = "A lanchonete oferece opções rápidas de alimentação para os estudantes e funcionários.";
        Textos[2][1] = "É bastante utilizada durante os intervalos, permitindo a comunidade escolar comprar lanches e bebidas sem precisar sair da instituição.";

        Textos[3] = new string[3]; // Info
        Textos[3][0] = "Este é o espaço do curso de Informática.";
        Textos[3][1] = "Aqui os estudantes aprendem sobre programação, desenvolvimento de sites e sistemas, bancos de dados e funcionamento de computadores.";
        Textos[3][2] = "Durante a formação, esses conhecimentos são aplicados na criação de soluções utilizando a tecnologia.";

        Textos[4] = new string[3]; // Elelt
        Textos[4][0] = "Este é o espaço do curso de Eletroeletrônica.";
        Textos[4][1] = "Aqui os estudantes aprendem sobre circuitos elétricos, componentes eletrônicos, instalações e sistemas de automação.";
        Textos[4][2] = "A formação combina conhecimentos teóricos e atividades práticas para compreender o funcionamento de equipamentos e sistemas elétricos.";

        Textos[5] = new string[3]; // Biblioteca
        Textos[5][0] = "A biblioteca é um ambiente dedicado à leitura, pesquisa e aprendizagem.";
        Textos[5][1] = "Aqui, os estudantes podem consultar e emprestar livros, acessar materiais de estudo,";
        Textos[5][2] = "E encontrar um espaço tranquilo para desenvolver atividades acadêmicas.";

        Textos[6] = new string[2]; // Mini-Auditório
        Textos[6][0] = "O miniauditório é utilizado para apresentações, palestras, reuniões e eventos acadêmicos.";
        Textos[6][1] = "É um espaço importante para compartilhar conhecimentos, promover debates e realizar atividades que complementam a formação dos estudantes.";

        Textos[7] = new string[4]; // Camb
        Textos[7][0] = "Este é o espaço do curso de Controle Ambiental.";
        Textos[7][1] = "Aqui os estudantes aprendem sobre biologia, química, ecologia e preservação ambiental.";
        Textos[7][2] = "Também estudam métodos de análise e monitoramento ambiental,";
        Textos[7][3] = "Buscando compreender e desenvolver soluções para problemas como poluição e contaminação da água e do solo.";

        Textos[8] = new string[3]; // Secretaria
        Textos[8][0] = "A secretaria é responsável por diversos serviços administrativos relacionados à vida escolar dos estudantes.";
        Textos[8][1] = "Aqui, são realizados atendimentos, solicitações de documentos, consultas sobre registros acadêmicos,";
        Textos[8][2] = "E outros procedimentos importantes para a organização da instituição.";

        Textos[9] = new string[3]; // Salinhas dos Professores
        Textos[9][0] = "As salas dos professores são espaços destinados ao trabalho e atendimento dos alunos.";
        Textos[9][1] = "Aqui os estudantes podem procurar orientação, esclarecer dúvidas sobre os conteúdos das disciplinas,";
        Textos[9][2] = "E conversar com os professores sobre questões acadêmicas.";
        Textos[9][3] = "Este é o fim do Tour Guiado, você pode explorar o Campus por conta própria e descobrir seus desafios,";
        Textos[9][4] = "Ou utilizar nossa IA integrada, para ter acesso as respostas das suas perguntas";
    }
}