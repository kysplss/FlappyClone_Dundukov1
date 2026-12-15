using UnityEngine;
public class Pipe : MonoBehaviour {
    public float moveSpeed = 3f;
    Rigidbody2D rb; bool scored;
    void Awake() { rb = GetComponent<Rigidbody2D>(); }
    void OnEnable() { scored = false; }
    void FixedUpdate() {
        if (!GameManager.Instance.IsRunning) return;
        rb.MovePosition(rb.position + Vector2.left * moveSpeed * Time.fixedDeltaTime);
        if (rb.position.x < -5f) gameObject.SetActive(false);
    }
    void OnTriggerEnter2D(Collider2D other) {
        // Каждая пара приносит только одно очко.
        if (!scored && other.CompareTag("Player") && GameManager.Instance.IsRunning) {
            scored = true; GameManager.Instance.AddScore(1);
        }
    }
}
