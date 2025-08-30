using UnityEngine;

public class AudioController : MonoBehaviour
{
    private static AudioController instance;

    public static AudioController Instance { get { return instance; } }

    [SerializeField] private AudioClip _positivePickupAudio;
    [SerializeField] private AudioClip _negativePickupAudio;
    [SerializeField] private AudioClip _walkAudio;
    [SerializeField] private AudioClip _flagsActivateAudio;

    private AudioSource _audioSource;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        _audioSource = GetComponent<AudioSource>();
    }

    public void PlayPositivePickupAudio()
    {
        _audioSource.clip = _positivePickupAudio;
        _audioSource.Play();
    }

    public void PlayNegativePickupAudio()
    {
        _audioSource.clip = _negativePickupAudio;
        _audioSource.Play();
    }

    public void PlayFlagsActivateAudio()
    {
        _audioSource.clip = _flagsActivateAudio;
        _audioSource.Play();
    }
}
