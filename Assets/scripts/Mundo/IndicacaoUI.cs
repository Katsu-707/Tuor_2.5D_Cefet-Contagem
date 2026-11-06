using UnityEngine;

public class IndicacaoUI : MonoBehaviour {
    private CanvasGroup Indicacao;
    private float Temp;

    void Start() {
        Indicacao = GetComponent<CanvasGroup>();
    }

    void Update() {
        Temp += Time.deltaTime * 1.5f;
        Indicacao.alpha = Mathf.Abs(Temp);

        if (Temp >= 1.2f) {
            Temp = -1.2f;
        }
    }
}