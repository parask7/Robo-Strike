using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int score = 0;
    public TextMeshProUGUI scoreText; // Or TMP_Text if you use TextMeshPro
    public TextMeshProUGUI HighScoreText; // Optional: To display high score

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
       
    }
    void Update()
    {
        // Optional: Update high score display
        if (HighScoreText != null)
        {
            int highScore = PlayerPrefs.GetInt("HighScore", 0);
            if (score > highScore)
            {
                PlayerPrefs.SetInt("HighScore", score);
                highScore = score;
            }
            HighScoreText.text = "High Score: " + highScore;
        }
    }
}
