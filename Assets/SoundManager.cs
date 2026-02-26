using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Source")]
    [SerializeField] private AudioSource audioSource;

    [Header("Clips")]
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip failureClip;
    [SerializeField] private AudioClip waitingClip;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void PlayWin()
    {
        PlaySound(winClip);
    }

    public void PlayFailure()
    {
        PlaySound(failureClip);
    }

    public void PlayWaiting()
    {
        PlaySound(waitingClip);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null) return;

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.Play();
    }
}