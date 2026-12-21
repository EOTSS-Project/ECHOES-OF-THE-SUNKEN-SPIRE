using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CheckpointAudio : MonoBehaviour
{
    [SerializeField] private AudioClip checkpointSound;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        GameEvents.CheckpointReached += PlayCheckpointSound;
    }

    private void OnDisable()
    {
        GameEvents.CheckpointReached -= PlayCheckpointSound;
    }

    private void PlayCheckpointSound()
    {
        if (checkpointSound != null)
        {
            audioSource.PlayOneShot(checkpointSound);
        }
    }
}
