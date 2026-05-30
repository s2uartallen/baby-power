using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource backgroundMusicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip explosionSFX;
    [SerializeField] private AudioClip damageSFX;
    [SerializeField] private AudioClip coinSFX;
    [SerializeField] private AudioClip bossBattleMusic;
    [SerializeField] private AudioClip[] screamingSounds; // Array of screaming sound effects

    [SerializeField] private float musicVolume = 0.5f;
    [SerializeField] private float sfxVolume = 0.8f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (backgroundMusicSource != null && backgroundMusic != null)
        {
            backgroundMusicSource.clip = backgroundMusic;
            backgroundMusicSource.volume = musicVolume;
            backgroundMusicSource.loop = true;
            backgroundMusicSource.Play();
            Debug.Log("Background music started playing");
        }
    }

    /// <summary>
    /// Play explosion sound effect with screaming
    /// </summary>
    public void PlayExplosion()
    {
        if (sfxSource != null && explosionSFX != null)
        {
            sfxSource.volume = sfxVolume;
            sfxSource.PlayOneShot(explosionSFX);
            PlayScream(); // Add screaming to explosion
            Debug.Log("Explosion sound played with screaming!");
        }
    }

    /// <summary>
    /// Play screaming sound effect (randomly selected from array)
    /// </summary>
    public void PlayScream()
    {
        if (sfxSource != null && screamingSounds != null && screamingSounds.Length > 0)
        {
            AudioClip randomScream = screamingSounds[Random.Range(0, screamingSounds.Length)];
            sfxSource.volume = sfxVolume;
            sfxSource.PlayOneShot(randomScream);
            Debug.Log("Screaming sound played!");
        }
    }

    /// <summary>
    /// Play damage sound effect
    /// </summary>
    public void PlayDamage()
    {
        if (sfxSource != null && damageSFX != null)
        {
            sfxSource.volume = sfxVolume;
            sfxSource.PlayOneShot(damageSFX);
        }
    }

    /// <summary>
    /// Play coin/money pickup sound
    /// </summary>
    public void PlayCoin()
    {
        if (sfxSource != null && coinSFX != null)
        {
            sfxSource.volume = sfxVolume;
            sfxSource.PlayOneShot(coinSFX);
        }
    }

    /// <summary>
    /// Switch to boss battle music
    /// </summary>
    public void PlayBossBattleMusic()
    {
        if (backgroundMusicSource != null && bossBattleMusic != null)
        {
            backgroundMusicSource.clip = bossBattleMusic;
            backgroundMusicSource.Play();
            Debug.Log("Boss battle music started");
        }
    }

    /// <summary>
    /// Return to background music
    /// </summary>
    public void ReturnToBackgroundMusic()
    {
        if (backgroundMusicSource != null && backgroundMusic != null)
        {
            backgroundMusicSource.clip = backgroundMusic;
            backgroundMusicSource.Play();
            Debug.Log("Returned to background music");
        }
    }

    /// <summary>
    /// Set music volume
    /// </summary>
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (backgroundMusicSource != null)
        {
            backgroundMusicSource.volume = musicVolume;
        }
    }

    /// <summary>
    /// Set SFX volume
    /// </summary>
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
    }
}
