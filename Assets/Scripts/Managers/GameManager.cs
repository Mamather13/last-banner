using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Stats")]
    public int startingLives = 20;
    public int startingGold = 100;

    [Header("UI")]
    public TMP_Text livesText;
    public TMP_Text goldText;
    public GameObject gameOverPanel;
    public GameObject winPanel;

    public int Lives { get; private set; }
    public int Gold { get; private set; }
    public bool IsGameOver { get; private set; }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        Lives = startingLives;
        Gold = startingGold;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        UpdateUI();
    }
    
    public void Win()
    {
    if (IsGameOver) return;
    IsGameOver = true;

    if (winPanel == null)
        Debug.LogError("Win Panel is NOT assigned on the GameManager!");
    else
        winPanel.SetActive(true);

    Time.timeScale = 0f;
    }

    public void LoseLife(int amount)
    {
        if (IsGameOver) return;

        Lives = Mathf.Max(0, Lives - amount);
        UpdateUI();

        if (Lives <= 0) GameOver();
    }

    public void AddGold(int amount)
    {
        Gold += amount;
        UpdateUI();
    }

    public bool SpendGold(int amount)
    {
        if (Gold < amount) return false;
        Gold -= amount;
        UpdateUI();
        return true;
    }

    void GameOver()
    {
    IsGameOver = true;

    if (gameOverPanel == null)
        Debug.LogError("Game Over Panel is NOT assigned on the GameManager!");
    else
        gameOverPanel.SetActive(true);

    Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void UpdateUI()
    {
        if (livesText != null) livesText.text = "Lives: " + Lives;
        if (goldText != null) goldText.text = "Gold: " + Gold;
    }
    public void LoadMainMenu()
    {
    Time.timeScale = 1f;
    SceneManager.LoadScene("MainMenu");
    }
}