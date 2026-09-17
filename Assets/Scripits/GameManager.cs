using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI References")]
    public TMP_Text scoreText;       // Assign in Inspector
    public TMP_Text gameOverText;    // Assign in Inspector
    public TMP_Text restartHintText; // Optional: "Press R to Restart"

    private int score = 0;
    private bool isGameOver = false;

    void Awake()
    {
        // Ensure a single instance (Singleton pattern)
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        UpdateScoreUI();

        // Hide game over text at start
        if (gameOverText != null)
            gameOverText.gameObject.SetActive(false);

        if (restartHintText != null)
            restartHintText.gameObject.SetActive(false);

        Time.timeScale = 1f; // Make sure game runs normally
        isGameOver = false;
    }

    // -----------------------------
    //      SCORING SYSTEM
    // -----------------------------
    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    // -----------------------------
    //        GAME OVER
    // -----------------------------
    public void GameOver()
    {
        if (isGameOver) return; // Prevent multiple triggers
        isGameOver = true;

        Debug.Log("Game Over triggered!");

        if (gameOverText != null)
            gameOverText.gameObject.SetActive(true);

        if (restartHintText != null)
            restartHintText.gameObject.SetActive(true);

        Time.timeScale = 0f; // Pause the game
    }

    // -----------------------------
    //        RESTART GAME
    // -----------------------------
    public void RestartGame()
    {
        Debug.Log("Restarting the game...");
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void Update()
    {
        // Allow restart when paused (after Game Over)
        if (isGameOver && Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }
}
