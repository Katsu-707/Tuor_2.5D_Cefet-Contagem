using UnityEngine;

public class IniciarTour : MonoBehaviour {
    public GameObject PivoTour;
    public GameObject CanvaTour;
    public GameObject Seta;

    void Update() {
        bool TourGuiado = DadosGlobais.Tour_Guiado;

        PivoTour.SetActive(TourGuiado);
        CanvaTour.SetActive(TourGuiado);
        Seta.SetActive(TourGuiado);
    }
}