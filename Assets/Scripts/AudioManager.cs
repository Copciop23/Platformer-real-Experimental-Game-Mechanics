using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Music")]
    public AudioClip musicClip;
    [Range(0f, 1f)] public float musicVolume = 0.8f;

    private AudioSource audioSource;

    void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); 

        audioSource = GetComponent<AudioSource>();

        audioSource.loop = true;
        audioSource.volume = musicVolume;

        if (musicClip != null)
        {
            audioSource.clip = musicClip;
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("AudioManager: No musicClip assigned.");
        }
    }
}