using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player_Animacao : MonoBehaviour {

    //Player
    private bool Des = false;

    public Animator anim;
    public SpriteRenderer sr;


    private void ResetLayers() {
        anim.SetLayerWeight(0, 0);
        anim.SetLayerWeight(1, 0);
        anim.SetLayerWeight(2, 0);
        anim.SetLayerWeight(3, 0);
        anim.SetLayerWeight(4, 0);
    }

    private void Anim() {
        float x = 0;
        float y = 0;

        if(!Des) {
            x = Input.GetAxisRaw("Horizontal");
            y = Input.GetAxisRaw("Vertical");
        }
        
        if (x != 0 && x < 0) {
            sr.flipX = true;
        } else if (x != 0 && x > 0) {
            sr.flipX = false;
        }

        if (x == 0 && y < 0) {
            ResetLayers();
            anim.SetLayerWeight(0, 1);
        }
        if (x != 0 && y < 0) {
            ResetLayers();
            anim.SetLayerWeight(1, 1);
        }
        if (x != 0 && y == 0) {
            ResetLayers();
            anim.SetLayerWeight(2, 1);
        }
        if (x != 0 && y > 0) {
            ResetLayers();
            anim.SetLayerWeight(3, 1);
        }
        if (x == 0 && y > 0) {
            ResetLayers();
            anim.SetLayerWeight(4, 1);
        }

        if (x != 0 || y != 0) {
            anim.SetBool("Walking", true);
        } else {
            anim.SetBool("Walking", false);
        }
    }

    void Update() {
        Anim();
    }

    public bool getDes() {
        return Des;
    }
    public void setDes(bool NewDes) {
        Des = NewDes;
    }
}