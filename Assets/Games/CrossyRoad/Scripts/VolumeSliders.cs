using UnityEngine;
using UnityEngine.UI;

// Menghubungkan slider Musik dan Efek ke AudioManager.
// Pasang di objek yang sama dengan AudioManager (objek ini selalu aktif).
namespace CrossyRoad
{
public class VolumeSliders : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        AudioManager audio = AudioManager.Instance;
        if (audio == null) return;

        if (musicSlider != null)
        {
            // Tampilkan nilai tersimpan tanpa memicu event
            musicSlider.SetValueWithoutNotify(audio.MusicVolume);
            musicSlider.onValueChanged.AddListener(audio.SetMusicVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(audio.SfxVolume);
            sfxSlider.onValueChanged.AddListener(audio.SetSfxVolume);
        }
    }
}
}