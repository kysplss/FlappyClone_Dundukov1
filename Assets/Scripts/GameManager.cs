using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameManager : MonoBehaviour {
    public static GameManager Instance {get; private set;}
    public bool IsRunning {get; private set;}
    public int Score {get; private set;}
    public Text scoreText, resultText, hint;
    public GameObject gameOverPanel;
    public BirdController bird;
    void Awake() { if (Instance != null && Instance != this) { Destroy(gameObject); return; } Instance=this; IsRunning=true; }
    void Start() { gameOverPanel.SetActive(false); scoreText.text="0"; }
    void OnDestroy() { if (Instance == this) Instance=null; }
    public void AddScore(int value) { if (!IsRunning) return; Score+=value; scoreText.text=Score.ToString(); hint.gameObject.SetActive(false); }
    public void GameOver() {
        if (!IsRunning) return;
        IsRunning=false; bird.StopBird(); hint.gameObject.SetActive(false);
        int best=Mathf.Max(Score,PlayerPrefs.GetInt("Best",0)); PlayerPrefs.SetInt("Best",best); PlayerPrefs.Save();
        resultText.text="SCORE  "+Score+"\nBEST  "+best; gameOverPanel.SetActive(true);
    }
    public void RestartGame() { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
}
