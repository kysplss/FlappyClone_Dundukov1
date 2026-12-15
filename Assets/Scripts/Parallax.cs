using UnityEngine;
public class Parallax : MonoBehaviour {
    public float speed=0.4f, width=8f;
    void Update() {
        if (!GameManager.Instance.IsRunning) return;
        transform.position += Vector3.left * speed * Time.deltaTime;
        if (transform.position.x < -width) transform.position += Vector3.right * width * 2f;
    }
}
