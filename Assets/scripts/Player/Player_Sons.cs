using UnityEngine;

public class Player_Sons : MonoBehaviour {
    private World_Render WR;
    public bool ConvFundo = false;

    public AudioSource Musica;
    public AudioSource Efeitos;

    public AudioSource SomFundo;

    public AudioClip Porta;
    public AudioClip Elevador;
    public AudioClip Certo;
    public AudioClip Errado;
    public AudioClip Sucesso;
    public AudioClip PassosPiso;

    void Start() {
        if (ConvFundo) {
            GameObject obj = GameObject.Find("World_Render");
            WR = obj.GetComponent<World_Render>();
            SomFundo.loop = true;
            SomFundo.Play();
        }
        
        Musica.volume = 0.25f * DadosGlobais.VolumeMusica;
        Musica.loop = true;
        Musica.Play();

    }

    public void TocarEfeito(string som) {
        switch (som) {
            case "Porta":
                Efeitos.PlayOneShot(Porta, 2.5f * DadosGlobais.VolumeEfeitos);
                break;

            case "Elevador":
                Efeitos.PlayOneShot(Elevador, 2.5f * DadosGlobais.VolumeEfeitos);
                break;

            case "Certo":
                Efeitos.PlayOneShot(Certo, 0.7f * DadosGlobais.VolumeEfeitos);
                break;

            case "Errado":
                Efeitos.PlayOneShot(Errado, 0.7f * DadosGlobais.VolumeEfeitos);
                break;

            case "Sucesso":
                Efeitos.PlayOneShot(Sucesso, 1.5f * DadosGlobais.VolumeEfeitos);
                break;
                
            case "Passos":
                Efeitos.PlayOneShot(PassosPiso, 0.1f * DadosGlobais.VolumeEfeitos);
                break;
        }
    }

    void Update() {
        if (ConvFundo) {
            float SomConvFundo = (1f - (WR.getDisCefet() / 100)) * 0.25f;
            if (WR.getCorredor()) {
                SomFundo.volume = SomConvFundo * DadosGlobais.VolumeSonsFundo;
            } else {
                SomFundo.volume = SomConvFundo / 2.5f * DadosGlobais.VolumeSonsFundo;
            }
        }
        Musica.volume = 0.25f * DadosGlobais.VolumeMusica;
    }
}