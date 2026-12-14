using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuUI : MonoBehaviour {
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;

    private void Start() {
        pausePanel.SetActive(false);

        resumeButton.onClick.AddListener(ResumeGame);
        mainMenuButton.onClick.AddListener(LoadMainMenu);
    }

    private void Update() {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame) {
            if (GameManager.Instance == null)
                return;

            if (GameManager.Instance.CurrentState == GameState.Playing)
                GameManager.Instance.PauseGame();
            else if (GameManager.Instance.CurrentState == GameState.Paused)
                GameManager.Instance.ResumeGame();
        }

        if (GameManager.Instance != null)
            pausePanel.SetActive(GameManager.Instance.CurrentState == GameState.Paused);
    }

    private void ResumeGame() {
        GameManager.Instance.ResumeGame();
    }

    private void LoadMainMenu() {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }

    private void OnDestroy() {
        if (resumeButton != null)
            resumeButton.onClick.RemoveListener(ResumeGame);

        if (mainMenuButton != null)
            mainMenuButton.onClick.RemoveListener(LoadMainMenu);
    }
}