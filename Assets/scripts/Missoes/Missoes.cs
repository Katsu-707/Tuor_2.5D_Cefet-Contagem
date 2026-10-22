using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Missoes : MonoBehaviour {
    private Player_Desligar DL;
    private bool Des;
    public bool[] Completado = new bool[6];

    public CanvasGroup cg;

    private int missao = -1;
    public int id_Missao = 0;

    public float TempTela = 0f;

    //MiniGames
    // #0

    // #1

    // #2

    // #3
    public Image Img;
    public RectTransform QuadradoAmarelo;
    public RectTransform[] Erros;
    public Color CorNormal = Color.yellow;
    public Color CorContato = Color.red;

    public Canvas CanvasUI;

    // #4

    // #5


    void Start() {
        DL = GetComponent<Player_Desligar>();

        // #0

        // #1

        // #2

        // #3

        // #4

        // #5

    }

    public void missao0() {

    }
    public void missao1() {
        
    }
    public void missao2() {
        
    }
    public void missao3() {
        cg.alpha = TempTela/0.6f;
        switch (id_Missao) {
            case 0:
                cg.gameObject.SetActive(true);
                DL.setDes(true);

                if (TempTela >= 0.6f) {
                    id_Missao = 1;
                    TempTela = 0.6f;
                } else {
                    TempTela += Time.deltaTime;
                }
                break;

            case 1:
                if (Input.GetKeyDown(KeyCode.Escape)) {
                    id_Missao = 2;
                }
                
                break;
 
            case 2:
                if (TempTela <= 0f) {
                    cg.gameObject.SetActive(false);
                    Completado[3] = true;

                    TempTela = 0f;
                    DL.setDes(false);
                } else {
                    TempTela -= Time.deltaTime;
                }
                break;
        }
    }
    public void missao4() {
        
    }
    public void missao5() {
        
    }

    void Update() {
        if (missao >= 0) {
            switch (missao) {
                case 0:
                    missao0();
                    break;
                case 1:
                    missao1();
                    break;
                case 2:
                    missao2();
                    break;
                case 3:
                    missao3();
                    break;
                case 4:
                    missao4();
                    break;
                case 5:
                    missao5();
                    break;
            }
        }
    }

    public void ArrastarVerificar(PointerEventData eventData) {
        QuadradoAmarelo.anchoredPosition += eventData.delta / CanvasUI.scaleFactor;

        bool Encostou = false;

        foreach (RectTransform erro in Erros) {
            if (RectTransformUtility.RectangleContainsScreenPoint(
                erro, RectTransformUtility.WorldToScreenPoint(CanvasUI.worldCamera, QuadradoAmarelo.position), CanvasUI.worldCamera)) {
                Encostou = true;
                break;
            }
        }

        if (Encostou) {
            Img.color = CorContato;
        } else {
            Img.color = CorNormal;
        }
    }

    public bool getCompletado(int indice) {
        return Completado[indice];
    }
    public void setMissao(int newMissao) {
        missao = newMissao;
    }
    public void setDes(bool NewDes) {
        Des = NewDes;
    }
}
