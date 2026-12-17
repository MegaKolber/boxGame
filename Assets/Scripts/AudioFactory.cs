using UnityEngine;

public class RandomAudioStart : MonoBehaviour
{
    public AudioSource audioSource;

    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource.clip == null) return;

        audioSource.time = Random.Range(0f, audioSource.clip.length);
        audioSource.Play();
    }
}