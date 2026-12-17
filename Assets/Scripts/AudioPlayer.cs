using UnityEngine;

public class PlayerFlopSounds : MonoBehaviour
{
    public AudioClip[] flopClips;
    public AudioSource audioSource;
    public Rigidbody rb;

    public float minMoveSpeed = 0.2f;
    public float minSpinSpeed = 1f;
    public float minTimeBetweenSounds = 0.35f;

    private float lastSoundTime;

    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (rb == null)
            rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (rb == null || audioSource == null || flopClips.Length == 0) return;

        bool isMoving = rb.velocity.magnitude > minMoveSpeed;
        bool isTumbling = rb.angularVelocity.magnitude > minSpinSpeed;

        if (isMoving && isTumbling && Time.time - lastSoundTime > minTimeBetweenSounds)
        {
            int index = Random.Range(0, flopClips.Length);
            audioSource.PlayOneShot(flopClips[index]);

            lastSoundTime = Time.time;
        }
    }
}