using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("GameOver_panel")]
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private GameObject _tutorialWindow;

    [SerializeField] private int targetSceneIndex;

    public bool IsGameOver { get; private set; }

    private PlayerInput _playerInput;

    private void Update()
    {
        if (!IsGameOver)
            return;

        // Keep the defeat screen usable even if a sub-panel (settings) tries to relock the cursor on close.
        if (Cursor.lockState != CursorLockMode.None || !Cursor.visible)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (_playerInput == null)
            _playerInput = FindAnyObjectByType<PlayerInput>();

        if (_playerInput != null && _playerInput.inputIsActive)
            _playerInput.DeactivateInput();
    }

    public void TriggerGameOver()
    {
        if (IsGameOver)
            return;

        IsGameOver = true;
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        _playerInput = FindAnyObjectByType<PlayerInput>();
        if (_playerInput != null && _playerInput.inputIsActive)
            _playerInput.DeactivateInput();

        if (_tutorialWindow != null)
            _tutorialWindow.SetActive(false);

        if (_gameOverPanel != null)
            _gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        IsGameOver = false;
        Time.timeScale = 1f;
        Soundness.ResetSavedState();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextScene()
    {
        IsGameOver = false;
        Time.timeScale = 1f;
        Soundness.ResetSavedState();
        SceneManager.LoadScene(targetSceneIndex);
    }
}
