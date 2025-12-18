using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "BossFight";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // Reset timeScale in case you paused / game over before
        Time.timeScale = 1f;

        SceneManager.LoadScene("GameScene");
    }
}
