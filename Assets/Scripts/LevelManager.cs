using System.Collections;
using UnityEngine;
using TMPro;

public class LevelCountdown : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text countdownText;

    [Header("Countdown")]
    public int startNumber = 3;
    public float stepSeconds = 1f;

    [Header("Disable gameplay scripts during countdown")]
    public MonoBehaviour[] disableDuringCountdown;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip countdownClip; // single 3-2-1-GO clip

    private void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        StartCoroutine(CountdownRoutine());
    }

    private IEnumerator CountdownRoutine()
    {
        // Disable gameplay
        foreach (var m in disableDuringCountdown)
            if (m) m.enabled = false;

        Time.timeScale = 0f;

        countdownText.gameObject.SetActive(true);

        // Play sound ONCE at the start
        if (audioSource && countdownClip)
            audioSource.PlayOneShot(countdownClip);

        for (int i = startNumber; i >= 1; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSecondsRealtime(stepSeconds);
        }

        countdownText.text = "GO!";
        yield return new WaitForSecondsRealtime(0.5f);

        countdownText.gameObject.SetActive(false);

        Time.timeScale = 1f;

        // Re-enable gameplay
        foreach (var m in disableDuringCountdown)
            if (m) m.enabled = true;
    }
}
