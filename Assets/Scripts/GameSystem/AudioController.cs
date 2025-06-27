using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioController : MonoBehaviour
{
    AudioSource audioSource;
    [SerializeField] AudioClip footsteps;
    [SerializeField] AudioClip trapSound;
    [SerializeField] AudioClip doorSound;
    [SerializeField] AudioClip doorNoise;
    [SerializeField] AudioClip alertSound;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayFootsteps()
    {
        audioSource.PlayOneShot(footsteps);
    }

    public void PlayTrapSound()
    {
        audioSource.PlayOneShot(trapSound);
    }

    public void PlayDoorSound()
    {
        audioSource.PlayOneShot(doorSound);
        audioSource.PlayOneShot(doorNoise);
    }

    public void PlayAlertSound()
    {
        StartCoroutine(ContinuePlaySoundAfterDelay(alertSound, 0.18f, 6));
    }

    IEnumerator ContinuePlaySoundAfterDelay(AudioClip audioClip, float delay, int count)
    {
        yield return new WaitForSeconds(0.7f);
        for (int i = 0; i < count; i++)
        {
            yield return new WaitForSeconds(delay);
            audioSource.PlayOneShot(audioClip);
        }
    }
}
