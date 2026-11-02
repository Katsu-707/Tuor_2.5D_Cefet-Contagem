using UnityEngine;

public class IniciarTour : MonoBehaviour {
    public bool TourGuiado = true;

    public GameObject PivoTour;
    public GameObject CanvaTour;
    public GameObject Seta;

    void Update() {
        PivoTour.SetActive(TourGuiado);
        CanvaTour.SetActive(TourGuiado);
        Seta.SetActive(TourGuiado);
    }
}