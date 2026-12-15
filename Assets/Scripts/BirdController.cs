using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class BirdController : MonoBehaviour {
    public float jumpForce = 7f;
    Rigidbody2D rb; bool jump;
    void Awake() { rb = GetComponent<Rigidbody2D>(); }
    void Update() {
        if (!GameManager.Instance.IsRunning) return;
        // Ввод запоминается до следующего физического шага.
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) jump = true;
    }
    void FixedUpdate() {
        if (jump && GameManager.Instance.IsRunning) rb.linearVelocity = Vector2.up * jumpForce;
        jump = false;
    }
    public void StopBird() { rb.linearVelocity = Vector2.zero; rb.simulated = false; }
    void OnCollisionEnter2D(Collision2D c) { GameManager.Instance.GameOver(); }
}
