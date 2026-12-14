using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button restartButton;

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);

        if (GameManager.Instance != null)
            GameManager.Instance.GameOverEvent += OnGameOver;
        else
            Debug.LogError("GameOverUI: Nie znaleziono GameManagera!");
    }

    private void OnGameOver(object sender, System.EventArgs e)
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    private void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.GameOverEvent -= OnGameOver;

        if (restartButton != null)
            restartButton.onClick.RemoveListener(RestartGame);
    }
}