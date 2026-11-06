using UnityEngine;

public class Player_Sons : MonoBehaviour {
    public AudioSource Musica;
    public AudioSource Efeitos;

    public AudioClip Porta;
    public AudioClip Elevador;
    public AudioClip Teste1;
    public AudioClip Teste2;
    public AudioClip Teste3;

    void Start() {
        Musica.loop = true;
        Musica.Play();
    }

    public void TocarEfeito(string som) {
        switch (som) {
            case "Porta":
                Efeitos.PlayOneShot(Porta);
                break;

            case "Elevador":
                Efeitos.PlayOneShot(Elevador);
                break;

            case "Teste1":
                Efeitos.PlayOneShot(Teste1);
                break;

            case "Teste2":
                Efeitos.PlayOneShot(Teste2);
                break;

            case "Teste3":
                Efeitos.PlayOneShot(Teste3);
                break;
        }
    }

    void Update() {
        if(Input.GetKey(KeyCode.G)) {
            TocarEfeito("Porta");
        }
        if(Input.GetKey(KeyCode.H)) {
            TocarEfeito("Elevador");
        }
        if(Input.GetKey(KeyCode.J)) {
            TocarEfeito("Teste1");
        }
        if(Input.GetKey(KeyCode.K)) {
            TocarEfeito("Teste2");
        }
        if(Input.GetKey(KeyCode.L)) {
            TocarEfeito("Teste3");
        }
    }
}