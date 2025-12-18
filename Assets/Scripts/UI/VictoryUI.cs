using System.Collections;
using UnityEngine;
using TMPro;

public class VictoryUI : MonoBehaviour
{
    public TMP_Text finishText;
    public AudioSource audioSource;
    public AudioClip victoryClip;

    public float showDelay = 0.1f;
    public float freezeDelay = 0.1f; 

    void Awake()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (finishText != null) finishText.gameObject.SetActive(false);
    }

    public void ShowVictory()
    {
        StopAllCoroutines();
        StartCoroutine(VictoryRoutine());
    }

    private IEnumerator VictoryRoutine()
    {
        yield return new WaitForSeconds(showDelay);

        if (finishText != null)
            finishText.gameObject.SetActive(true);

        if (audioSource != null && victoryClip != null)
            audioSource.PlayOneShot(victoryClip);

        /*// optional: freeze game after it pops
        yield return new WaitForSeconds(freezeDelay);
        Time.timeScale = 0f;*/
    }
}
