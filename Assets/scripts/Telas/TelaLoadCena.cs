using UnityEngine;

public class TelaLoadCena : MonoBehaviour {
    private CanvasGroup cg;
    private float Timer = 1.2f;
    private int mult = -1;

    void Start() {
        cg = GetComponent<CanvasGroup>();
    }

    public void ReduzTimer() {
        mult = -1;
        Timer = 1.8f;
    }
    public void ContaTimer() {
        mult = 1;
        Timer = -0.4f;
    }

    void Update() {
        Timer += Time.deltaTime * mult;
        cg.alpha = Timer/1.2f;
    }

    public float getTimer() {
        return Timer;
    }
}