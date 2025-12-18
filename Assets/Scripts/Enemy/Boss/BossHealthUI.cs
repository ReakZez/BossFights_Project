using UnityEngine;
using UnityEngine.UI;

public class BossHealthUI : MonoBehaviour
{
    [Header("References")]
    public BossEngine boss;     // drag your boss here
    public Slider slider;       // drag the slider here (or leave empty if script is on slider)

    [Header("Options")]
    public bool hideWhenNoBoss = true;

    void Start()
    {
        if (slider == null)
            slider = GetComponent<Slider>();

        // Optional auto-find
        if (boss == null)
            boss = FindFirstObjectByType<BossEngine>();
    }

    void Update()
    {
        if (slider == null) return;

        if (boss == null)
        {
            if (hideWhenNoBoss) slider.gameObject.SetActive(false);
            return;
        }

        if (!slider.gameObject.activeSelf) slider.gameObject.SetActive(true);

        float pct = 1f;
        if (boss.maxHealth > 0f)
            pct = Mathf.Clamp01(boss.currentHealth / boss.maxHealth);

        slider.value = pct;

        // Optional: hide when boss is dead
        if (boss.currentHealth <= 0f && hideWhenNoBoss)
            slider.gameObject.SetActive(false);
    }
}
