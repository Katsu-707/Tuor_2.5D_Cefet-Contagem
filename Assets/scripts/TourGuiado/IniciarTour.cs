using UnityEngine;

public class IniciarTour : MonoBehaviour {
    public bool TourGuiado = true;

    public GameObject CanvaTour;
    public GameObject Seta;

    void Update() {
        CanvaTour.SetActive(TourGuiado);
        Seta.SetActive(TourGuiado);
    }
}