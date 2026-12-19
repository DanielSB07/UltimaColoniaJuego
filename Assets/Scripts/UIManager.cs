using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Textos UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private TextMeshProUGUI livesText;

    [Header("Pantalla Game Over")]
    [SerializeField] private GameObject gameOverPanel;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged += UpdateScore;
            GameManager.Instance.OnHighScoreChanged += UpdateHighScore;
            GameManager.Instance.OnLivesChanged += UpdateLives;
            GameManager.Instance.OnGameOver += ShowGameOver;

            // Inicializar textos
            UpdateScore(GameManager.Instance.Score);
            UpdateHighScore(GameManager.Instance.HighScore);
            UpdateLives(GameManager.Instance.Lives);
        }

        gameOverPanel.SetActive(false);
    }

    private void UpdateScore(int score)
    {
        scoreText.text = "Puntaje: " + score;
    }

    private void UpdateHighScore(int highScore)
    {
        highScoreText.text = "Récord: " + highScore;
    }

    private void UpdateLives(int lives)
    {
        livesText.text = "Vidas: " + lives;
    }

    private void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
    }
}