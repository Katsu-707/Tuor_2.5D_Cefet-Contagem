using UnityEngine;

public class AplicarCor : MonoBehaviour {
    public Dia_Noite DN;
    private SpriteRenderer Sprite;

    void Start() {
        Sprite = GetComponent<SpriteRenderer>();
    }
    
    void Update() {
        float[] cores = DN.getCoresArv();
        Sprite.color = new Color(cores[0], cores[1], cores[2], 1f);
    }
}