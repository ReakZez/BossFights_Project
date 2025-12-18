using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameUIManager : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public TMP_Text resultText;
    public AudioSource uiAudio;
    public AudioClip victoryClip;

    private bool isPaused = false;
    private bool isGameOver = false;

    void Start()
    {
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        // Don't allow pausing when game over
        if (isGameOver) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isPaused) Pause();
            else Resume();
        }
    }

    public void Pause()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        gameOverPanel.SetActive(false);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        isGameOver = true;
        isPaused = false;

        pausePanel.SetActive(false);
        gameOverPanel.SetActive(true);

        if (resultText != null)
            resultText.text = "GAME OVER";

        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void Victory()
    {
        isGameOver = true;
        isPaused=false;

        pausePanel.SetActive(false);
        gameOverPanel.SetActive(true);

        if (resultText != null)
            resultText.text = "VICTORY!";

        Time.timeScale = 0f;

        if (uiAudio != null && victoryClip != null)
            uiAudio.PlayOneShot(victoryClip);
    }
}
