using UnityEngine;

public class NPC_SeguirCam : MonoBehaviour {
    public Transform Pivo;
    private Vector3 Dir;

    void Update() {
        Dir = Pivo.position - transform.position;
        Dir.y = 0;
        transform.rotation = Quaternion.LookRotation(Dir);
    }
}