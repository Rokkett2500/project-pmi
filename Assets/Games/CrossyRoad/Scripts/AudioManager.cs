using UnityEngine;

// Mengatur musik latar dan efek suara, termasuk volume musik & efek
// yang bisa diatur terpisah (balance) dan tersimpan di PlayerPrefs.
namespace CrossyRoad
{
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Klip suara")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip moveClip;   // bunyi saat menekan W/A/S/D
    [SerializeField] private AudioClip deathClip;  // bunyi saat tertabrak

    [Header("Volume bawaan (0 - 1)")]
    [SerializeField, Range(0f, 1f)] private float defaultMusicVolume = 0.4f;
    [SerializeField, Range(0f, 1f)] private float defaultSfxVolume = 0.8f;

    [Header("Variasi nada langkah")]
    [SerializeField] private Vector2 movePitchRange = new Vector2(0.95f, 1.1f);

    private const string MusicKey = "MusicVolume";
    private const string SfxKey = "SfxVolume";

    private AudioSource musicSource;
    private AudioSource sfxSource;

    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }

    private void Awake()
    {
        Instance = this;

        // AudioSource dibuat otomatis, tidak perlu dipasang manual
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        MusicVolume = PlayerPrefs.GetFloat(MusicKey, defaultMusicVolume);
        SfxVolume = PlayerPrefs.GetFloat(SfxKey, defaultSfxVolume);
        musicSource.volume = MusicVolume;
        sfxSource.volume = SfxVolume;
    }

    private void Start()
    {
        // Musik latar mulai saat game dimulai
        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    public void PlayMove()
    {
        if (moveClip == null) return;
        sfxSource.pitch = Random.Range(movePitchRange.x, movePitchRange.y);
        sfxSource.PlayOneShot(moveClip);
    }

    public void PlayDeath()
    {
        if (deathClip == null) return;
        sfxSource.pitch = 1f;
        sfxSource.PlayOneShot(deathClip);
    }

    // Dipanggil slider Musik
    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        musicSource.volume = MusicVolume;
        PlayerPrefs.SetFloat(MusicKey, MusicVolume);
    }

    // Dipanggil slider Efek
    public void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        sfxSource.volume = SfxVolume;
        PlayerPrefs.SetFloat(SfxKey, SfxVolume);
    }

    private void OnDestroy()
    {
        PlayerPrefs.Save();
    }
}
}