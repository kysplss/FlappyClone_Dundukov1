using UnityEngine;
using System.Collections.Generic;
public class PipeSpawner : MonoBehaviour {
    public Pipe pipePrefab;
    public float spawnInterval = 1.5f;
    readonly List<Pipe> pool = new List<Pipe>();
    float timer = 0.6f;
    void Start() {
        // Предварительно создаём пул; во время игры объекты переиспользуются.
        for (int i=0;i<12;i++) { var p=Instantiate(pipePrefab, transform); p.gameObject.SetActive(false); pool.Add(p); }
    }
    void Update() {
        if (!GameManager.Instance.IsRunning) return;
        timer -= Time.deltaTime;
        if (timer > 0) return;
        timer = Mathf.Max(1.05f, spawnInterval - (GameManager.Instance.Score / 5)*0.1f);
        foreach (var p in pool) if (!p.gameObject.activeSelf) {
            Vector2 pos = new Vector2(4.5f, Random.Range(-1.5f, 2f));
            p.transform.position = pos; p.GetComponent<Rigidbody2D>().position = pos;
            p.gameObject.SetActive(true); break;
        }
    }
}
