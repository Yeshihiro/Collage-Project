using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("GameOver_panel")]
    [SerializeField] private GameObject _gameOverPanel;

    [SerializeField] private int targetSceneIndex;

    private static GameOverManager Instance;

    void Awake()
    {
        Instance = this;
        if (_gameOverPanel != null)
        {
            _gameOverPanel.SetActive(false);
        }
        
    }

    public void TriggerGameOver()
    {
        if (Instance == null) return;

        Time.timeScale = 0f;

        if (Instance._gameOverPanel != null)
        {
            Instance._gameOverPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextScene()
    {
        SceneManager.LoadScene(targetSceneIndex);
    }


}