using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [Header("index_game_scene")]
    [SerializeField] private int targetSceneIndex;

    public void LoadNextScene()
    {
        SceneManager.LoadScene(targetSceneIndex);
    }
}