using UnityEngine;
using UnityEngine.UI;

public class PlayerHeartsUI : MonoBehaviour
{
    [Header("References")]
    public PlayerHealth playerHealth;   // drag your Player here (PlayerHealth component)
    public Image[] hearts;              // size 3 (Heart1, Heart2, Heart3)

    [Header("Sprites")]
    public Sprite fullHeart;
    public Sprite emptyHeart;

    void Start()
    {
        // Optional auto-find if not assigned
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();
    }

    void Update()
    {
        if (playerHealth == null || hearts == null) return;

        int hp = Mathf.Clamp(playerHealth.currentHealth, 0, playerHealth.maxHealth);

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null) continue;

            hearts[i].sprite = (i < hp) ? fullHeart : emptyHeart;
            hearts[i].enabled = true; // keep visible
        }
    }
}
