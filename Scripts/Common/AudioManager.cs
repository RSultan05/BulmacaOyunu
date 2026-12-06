using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Kapı")]
    [SerializeField] private AudioClip lockedDoorClip;
    [SerializeField] private AudioClip doorUnlockClip;
    [SerializeField] private AudioClip doorOpenClip;
    [SerializeField] private float doorTransitionMaxDelay = 1.5f;

    [Header("Arayüz ve etkileşim")]
    [SerializeField] private AudioClip buttonClickClip;
    [SerializeField] private AudioClip itemPickupClip;
    [SerializeField] private AudioClip lampSwitchClip;

    [Header("Müzik")]
    [SerializeField] private AudioClip musicClip;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.4f;

    private AudioSource sfxSource;
    private AudioSource musicSource;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        sfxSource = gameObject.AddComponent<AudioSource>();

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;
    }

    private void Start()
    {
        if (musicClip == null) return;
        musicSource.clip = musicClip;
        musicSource.Play();
    }

    public void Play(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip);
    }

    public void PlayLockedDoor() => Play(lockedDoorClip);

    public void PlayDoorUnlock() => Play(doorUnlockClip);

    public float PlayDoorOpenForTransition()
    {
        Play(doorOpenClip);
        return doorOpenClip == null ? 0f : Mathf.Min(doorOpenClip.length, doorTransitionMaxDelay);
    }

    public void PlayButtonClick() => Play(buttonClickClip);

    public void PlayItemPickup() => Play(itemPickupClip);

    public void PlayLampSwitch() => Play(lampSwitchClip);
}
