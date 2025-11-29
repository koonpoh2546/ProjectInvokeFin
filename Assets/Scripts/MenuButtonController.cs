using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtonController : MonoBehaviour
{
    [Header("Scene Names Settings")]
    [Tooltip(" Scene Play")]
    public string playGameSceneName = "GameLevel1";

    [Tooltip(" Scene Main Menu")]
    public string mainMenuSceneName = "MainMenu";

    public void ResumeGameButton()
    {
        if (GameUI.Instance != null)
        {
            GameUI.Instance.TogglePause();
        }
    }

    public void RetryGameButton()
    {
        Time.timeScale = 1f;
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
        Debug.Log($"Retrying Scene: {currentSceneName}");
    }

    public void LoadMainMenuButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
        Debug.Log($"Loading Main Menu: {mainMenuSceneName}");
    }

    public void PlayGameButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(playGameSceneName);
        Debug.Log($"Starting Game: {playGameSceneName}");
    }

    public void QuitGameButton()
    {
        Debug.Log("Quitting Game...");

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}