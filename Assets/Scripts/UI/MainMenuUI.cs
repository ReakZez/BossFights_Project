using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private string tutorialSceneName = "Tutorial";

    public void StartGame()
    {
        SceneManager.LoadScene(tutorialSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
