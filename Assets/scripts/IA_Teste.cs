using UnityEngine;

public class IA_Teste : MonoBehaviour {
    public string Frase = "";
    public string[] Palavras;
    public string[] Comandos1 = {"Oi", "Ola", "Onde", "Quando", "Quem", "Quero"};
    public string Comando1;

    public bool Comecar = false;
    public bool PalavIgual = false;

    public int QuantPalavras;
    public int QuantLetras;
    public int ContLC;                  //Contador de letras certas

    void Start() {
    }

    bool Verificar(int Quant, string P1, string P2) {
        P1 = P1.ToLower().Trim();
        P2 = P2.ToLower().Trim();
        int tamanho = Mathf.Min(P1.Length, P2.Length);
        ContLC = 0;

        for (int x = 0; x < tamanho; x++) {
            if (P1[x] == P2[x]) {
                ContLC++;
            }
        }

        int MaxContLC = Quant;
        if (MaxContLC >= 4) {
            MaxContLC -= 2;
        } else if (MaxContLC == 3) {
            MaxContLC -= 1;
        }

        if (ContLC >= MaxContLC) {
            return true;
        } else {
            return false;
        }
    }

    void Update() {
        if (Comecar) {
            Palavras = Frase.Split(' ');
            QuantPalavras = Palavras.Length;
            
            for (int i = 0; i < Comandos1.Length; i++) {
                for (int j = 0; j < QuantPalavras; j++) {
                    QuantLetras = Palavras[j].Length;
                    if (QuantLetras <= Comandos1[i].Length + 1) {
                        if (Verificar(QuantLetras, Palavras[j], Comandos1[i])) {
                            PalavIgual = true;
                            Comando1 = Comandos1[i];
                        }
                    }
                }
            }

            Comecar = false;
        }
    }
}
