using UnityEngine;

namespace StarfallRush
{
    /// <summary>
    /// AudioManager persisten (DontDestroyOnLoad). Semua SFX dan musik latar dibuat secara prosedural
    /// (tanpa file audio eksternal) dengan nada lembut agar sesuai nuansa natural game.
    /// Anda tetap bisa mengganti klip lewat Inspector jika ingin memakai file audio sendiri.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private static AudioManager instance;
        private static bool isQuitting;

        public static AudioManager Instance
        {
            get
            {
                if (instance == null && !isQuitting)
                {
                    GameObject go = new GameObject("AudioManager");
                    instance = go.AddComponent<AudioManager>();
                }
                return instance;
            }
        }

        [Header("Optional Custom Clips (kosongkan = pakai suara prosedural)")]
        [SerializeField] private AudioClip starClip;
        [SerializeField] private AudioClip novaClip;
        [SerializeField] private AudioClip powerUpClip;
        [SerializeField] private AudioClip hitClip;
        [SerializeField] private AudioClip shieldBreakClip;
        [SerializeField] private AudioClip waveClip;
        [SerializeField] private AudioClip laserWarnClip;
        [SerializeField] private AudioClip clickClip;
        [SerializeField] private AudioClip countdownClip;
        [SerializeField] private AudioClip goClip;
        [SerializeField] private AudioClip winClip;
        [SerializeField] private AudioClip loseClip;
        [SerializeField] private AudioClip dashClip;
        [SerializeField] private AudioClip healClip;
        [SerializeField] private AudioClip musicClip;

        [Header("Volume")]
        [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.8f;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.28f;

        private AudioSource sfxSource;
        private AudioSource musicSource;

        private const int SampleRate = 22050;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = musicVolume;

            BuildFallbackClips();
            musicSource.clip = musicClip;
            ApplySettings();
        }

        private void OnApplicationQuit()
        {
            isQuitting = true;
        }

        public static void DestroyIfExists()
        {
            if (instance != null)
            {
                Destroy(instance.gameObject);
                instance = null;
            }
        }

        public void ApplySettings()
        {
            if (sfxSource != null) sfxSource.mute = !GameSettings.SfxOn;
            if (musicSource == null) return;

            musicSource.volume = musicVolume * GameSettings.MusicVolume * 2f;
            if (GameSettings.MusicOn && GameSettings.MusicVolume > 0.001f)
            {
                if (!musicSource.isPlaying && musicSource.clip != null) musicSource.Play();
            }
            else
            {
                musicSource.Stop();
            }
        }

        public void PlayStar(bool nova) { Play(nova ? novaClip : starClip, nova ? 0.75f : 0.6f); }
        public void PlayPowerUp() { Play(powerUpClip, 0.7f); }
        public void PlayHit() { Play(hitClip, 0.85f); }
        public void PlayShieldBreak() { Play(shieldBreakClip, 0.7f); }
        public void PlayWave() { Play(waveClip, 0.6f); }
        public void PlayLaserWarn() { Play(laserWarnClip, 0.35f); }
        public void PlayClick() { Play(clickClip, 0.5f); }
        public void PlayCountdown() { Play(countdownClip, 0.55f); }
        public void PlayGo() { Play(goClip, 0.65f); }
        public void PlayWin() { Play(winClip, 0.75f); }
        public void PlayLose() { Play(loseClip, 0.7f); }
        public void PlayDash() { Play(dashClip, 0.48f); }
        public void PlayHeal() { Play(healClip, 0.7f); }

        private void Play(AudioClip clip, float volume)
        {
            if (clip == null || sfxSource == null || !GameSettings.SfxOn) return;
            sfxSource.PlayOneShot(clip, volume * sfxVolume * GameSettings.SfxVolume);
        }

        // ------------------------------------------------------------------
        // Procedural sound generation
        // ------------------------------------------------------------------

        private void BuildFallbackClips()
        {
            if (starClip == null) starClip = Tone("Star", 660f, 990f, 0.12f, 0.15f);
            if (novaClip == null) novaClip = Arpeggio("Nova", new[] { 660f, 880f, 1100f }, 0.07f, 0.12f);
            if (powerUpClip == null) powerUpClip = Arpeggio("PowerUp", new[] { 392f, 523f, 659f, 784f }, 0.08f, 0.12f);
            if (hitClip == null) hitClip = Noise("Hit", 0.28f, 140f);
            if (shieldBreakClip == null) shieldBreakClip = Tone("ShieldBreak", 620f, 260f, 0.22f, 0.25f);
            if (waveClip == null) waveClip = Arpeggio("Wave", new[] { 440f, 554f, 659f }, 0.12f, 0.2f);
            if (laserWarnClip == null) laserWarnClip = Tone("LaserWarn", 520f, 500f, 0.18f, 0.08f);
            if (clickClip == null) clickClip = Tone("Click", 520f, 600f, 0.05f, 0.4f);
            if (countdownClip == null) countdownClip = Tone("Count", 440f, 440f, 0.14f, 0.1f);
            if (goClip == null) goClip = Tone("Go", 660f, 660f, 0.3f, 0.12f);
            if (winClip == null) winClip = Arpeggio("Win", new[] { 523f, 659f, 784f, 1046f }, 0.14f, 0.35f);
            if (loseClip == null) loseClip = Arpeggio("Lose", new[] { 440f, 392f, 330f, 262f }, 0.16f, 0.35f);
            if (dashClip == null) dashClip = Tone("Dash", 320f, 620f, 0.11f, 0.3f);
            if (healClip == null) healClip = Arpeggio("Heal", new[] { 523f, 659f, 784f }, 0.08f, 0.2f);
            if (musicClip == null) musicClip = CheerfulTheme();
        }

        private static float SoftWave(float phase)
        {
            // Sine dengan sedikit harmonik agar terdengar hangat, tidak tajam.
            return Mathf.Sin(phase) * 0.8f + Mathf.Sin(phase * 2f) * 0.15f + Mathf.Sin(phase * 3f) * 0.05f;
        }

        private static AudioClip Tone(string name, float startFreq, float endFreq, float duration, float decayShape)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * duration));
            float[] data = new float[count];
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float freq = Mathf.Lerp(startFreq, endFreq, t);
                phase += 2f * Mathf.PI * freq / SampleRate;
                float attack = Mathf.Clamp01(i / (SampleRate * 0.008f));
                float env = attack * Mathf.Pow(1f - t, 1f + decayShape * 6f);
                data[i] = SoftWave(phase) * env * 0.45f;
            }
            AudioClip clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip Arpeggio(string name, float[] notes, float noteDuration, float tail)
        {
            float total = noteDuration * notes.Length + tail;
            int count = Mathf.RoundToInt(SampleRate * total);
            float[] data = new float[count];
            for (int n = 0; n < notes.Length; n++)
            {
                int start = Mathf.RoundToInt(n * noteDuration * SampleRate);
                int len = Mathf.RoundToInt((noteDuration + tail) * SampleRate);
                float phase = 0f;
                for (int i = 0; i < len && start + i < count; i++)
                {
                    float t = (float)i / len;
                    phase += 2f * Mathf.PI * notes[n] / SampleRate;
                    float attack = Mathf.Clamp01(i / (SampleRate * 0.006f));
                    float env = attack * Mathf.Pow(1f - t, 2.2f);
                    data[start + i] += SoftWave(phase) * env * 0.28f;
                }
            }
            AudioClip clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip Noise(string name, float duration, float lowFreq)
        {
            int count = Mathf.RoundToInt(SampleRate * duration);
            float[] data = new float[count];
            System.Random rng = new System.Random(7);
            float lp = 0f;
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = Mathf.Lerp(lp, white, 0.18f); // low-pass agar tidak kasar
                phase += 2f * Mathf.PI * Mathf.Lerp(lowFreq, lowFreq * 0.5f, t) / SampleRate;
                float env = Mathf.Pow(1f - t, 2.5f);
                data[i] = (lp * 0.55f + Mathf.Sin(phase) * 0.45f) * env * 0.55f;
            }
            AudioClip clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>
        /// Musik latar ceria & ringan bernada C Mayor (132 BPM, 8 bar loop)
        /// dengan melodi marimba/arcade lembut, bass memantul, dan ketukan ringan.
        /// </summary>
        private static AudioClip CheerfulTheme()
        {
            const float stepDur = 0.22f; // ~136 BPM eighth notes
            const int steps = 64;
            int stepSamples = Mathf.RoundToInt(SampleRate * stepDur);
            int count = stepSamples * steps;
            float[] data = new float[count];

            // Melodi utama ceria (C Mayor), 0 = jeda
            float[] lead =
            {
                659.25f, 783.99f, 1046.50f, 783.99f, 880.00f, 783.99f, 659.25f, 523.25f, // Bar 1 (C)
                587.33f, 783.99f, 493.88f,  587.33f, 783.99f, 698.46f, 587.33f, 493.88f, // Bar 2 (G)
                523.25f, 659.25f, 880.00f,  659.25f, 783.99f, 659.25f, 523.25f, 440.00f, // Bar 3 (Am)
                698.46f, 880.00f, 1046.50f, 880.00f, 783.99f, 659.25f, 587.33f, 0f,      // Bar 4 (F -> G)
                659.25f, 783.99f, 1046.50f, 783.99f, 659.25f, 523.25f, 587.33f, 659.25f, // Bar 5 (C)
                698.46f, 880.00f, 1046.50f, 880.00f, 698.46f, 880.00f, 783.99f, 698.46f, // Bar 6 (F)
                659.25f, 523.25f, 587.33f,  659.25f, 783.99f, 880.00f, 783.99f, 659.25f, // Bar 7 (C/G)
                587.33f, 659.25f, 698.46f,  783.99f, 880.00f, 783.99f, 659.25f, 587.33f  // Bar 8 (G)
            };

            // Bass memantul per bar: C, G, Am, F, C, F, G, G
            float[] barRoot = { 130.81f, 98.00f, 110.00f, 87.31f, 130.81f, 174.61f, 196.00f, 196.00f };
            float[] barFifth = { 196.00f, 146.83f, 164.81f, 130.81f, 196.00f, 261.63f, 293.66f, 293.66f };
            float[][] barArp =
            {
                new[] { 261.63f, 329.63f, 392.00f, 523.25f }, // C
                new[] { 196.00f, 246.94f, 293.66f, 392.00f }, // G
                new[] { 220.00f, 261.63f, 329.63f, 440.00f }, // Am
                new[] { 174.61f, 220.00f, 261.63f, 349.23f }, // F
                new[] { 261.63f, 329.63f, 392.00f, 523.25f }, // C
                new[] { 174.61f, 220.00f, 261.63f, 349.23f }, // F
                new[] { 261.63f, 329.63f, 392.00f, 523.25f }, // C/G
                new[] { 196.00f, 246.94f, 293.66f, 392.00f }  // G
            };

            System.Random rng = new System.Random(19);

            for (int s = 0; s < steps; s++)
            {
                int bar = s / 8;
                int beat = s % 8;
                int start = s * stepSamples;

                // 1. Melodi utama (marimba/kalimba lembut)
                float leadFreq = lead[s];
                if (leadFreq > 0f)
                {
                    int len = Mathf.RoundToInt(SampleRate * (stepDur * 1.45f));
                    float phase = 0f;
                    for (int i = 0; i < len; i++)
                    {
                        int idx = (start + i) % count;
                        float t = (float)i / len;
                        phase += 2f * Mathf.PI * leadFreq / SampleRate;
                        float att = Mathf.Clamp01(i / (SampleRate * 0.008f));
                        float env = att * Mathf.Pow(1f - t, 2.3f);
                        float timbre = Mathf.Sin(phase) * 0.78f + Mathf.Sin(phase * 2f) * 0.18f + Mathf.Sin(phase * 3f) * 0.04f;
                        data[idx] += timbre * env * 0.22f;
                    }
                }

                // 2. Arpeggio latar ringan tiap step
                float arpFreq = barArp[bar][beat % 4];
                {
                    int len = Mathf.RoundToInt(SampleRate * (stepDur * 1.1f));
                    float phase = 0f;
                    for (int i = 0; i < len; i++)
                    {
                        int idx = (start + i) % count;
                        float t = (float)i / len;
                        phase += 2f * Mathf.PI * arpFreq / SampleRate;
                        float att = Mathf.Clamp01(i / (SampleRate * 0.01f));
                        float env = att * Mathf.Pow(1f - t, 2.6f);
                        data[idx] += Mathf.Sin(phase) * env * 0.08f;
                    }
                }

                // 3. Bass memantul pada ketukan genap (0, 2, 4, 6)
                if (beat % 2 == 0)
                {
                    float bassFreq = (beat == 0 || beat == 4) ? barRoot[bar] : barFifth[bar];
                    int len = Mathf.RoundToInt(SampleRate * (stepDur * 1.6f));
                    float phase = 0f;
                    for (int i = 0; i < len; i++)
                    {
                        int idx = (start + i) % count;
                        float t = (float)i / len;
                        phase += 2f * Mathf.PI * bassFreq / SampleRate;
                        float att = Mathf.Clamp01(i / (SampleRate * 0.01f));
                        float env = att * Mathf.Pow(1f - t, 1.8f);
                        data[idx] += (Mathf.Sin(phase) * 0.85f + Mathf.Sin(phase * 2f) * 0.15f) * env * 0.19f;
                    }
                }

                // 4. Ketukan lembut: kick ringan di 0/4, shaker halus di ganjil
                if (beat == 0 || beat == 4)
                {
                    int kLen = Mathf.RoundToInt(SampleRate * 0.09f);
                    float kPhase = 0f;
                    for (int i = 0; i < kLen; i++)
                    {
                        int idx = (start + i) % count;
                        float t = (float)i / kLen;
                        float f = Mathf.Lerp(115f, 48f, t);
                        kPhase += 2f * Mathf.PI * f / SampleRate;
                        data[idx] += Mathf.Sin(kPhase) * Mathf.Pow(1f - t, 2.4f) * 0.14f;
                    }
                }
                else if (beat % 2 == 1)
                {
                    int sLen = Mathf.RoundToInt(SampleRate * 0.035f);
                    float hpPrev = 0f;
                    for (int i = 0; i < sLen; i++)
                    {
                        int idx = (start + i) % count;
                        float t = (float)i / sLen;
                        float w = (float)(rng.NextDouble() * 2.0 - 1.0);
                        float hp = w - hpPrev * 0.85f;
                        hpPrev = w;
                        data[idx] += hp * Mathf.Pow(1f - t, 2.8f) * 0.025f;
                    }
                }
            }

            // Soft limiter untuk menjaga audio tetap jernih tanpa clipping
            for (int i = 0; i < count; i++)
            {
                data[i] = Mathf.Clamp(data[i], -0.85f, 0.85f);
            }

            AudioClip clip = AudioClip.Create("CheerfulTheme", count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
