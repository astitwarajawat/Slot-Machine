using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Audio
{
    // Music and SFX volume controls in the Settings popup. Values are saved with PlayerPrefs.
    public class VolumeSettings : MonoBehaviour
    {
        private const string MusicVolumeKey = "MusicVolume";
        private const string SfxVolumeKey = "SfxVolume";

        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource[] sfxSources;
        [SerializeField] private float step = 0.1f;

        [Header("Music")]
        [SerializeField] private Button musicDownButton;
        [SerializeField] private Button musicUpButton;
        [SerializeField] private TMP_Text musicValueText;

        [Header("SFX")]
        [SerializeField] private Button sfxDownButton;
        [SerializeField] private Button sfxUpButton;
        [SerializeField] private TMP_Text sfxValueText;

        private float musicVolume;
        private float sfxVolume;
        private float musicBaseVolume;
        private float[] sfxBaseVolumes;

        // Loads the saved volumes, hooks up the arrow buttons and applies the volumes.
        private void Awake()
        {
            // The volume set on each AudioSource in the Inspector counts as its 100%.
            // The setting scales that, so the mix stays the same (the spin loop stays quieter than the win sound).
            musicBaseVolume = musicSource.volume;
            sfxBaseVolumes = new float[sfxSources.Length];
            for (int i = 0; i < sfxSources.Length; i++)
                sfxBaseVolumes[i] = sfxSources[i].volume;

            musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 0.8f);
            sfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, 1f);

            musicDownButton.onClick.AddListener(() => ChangeMusicVolume(-step));
            musicUpButton.onClick.AddListener(() => ChangeMusicVolume(step));
            sfxDownButton.onClick.AddListener(() => ChangeSfxVolume(-step));
            sfxUpButton.onClick.AddListener(() => ChangeSfxVolume(step));

            ApplyVolumes();
        }

        // Turns the music up or down and saves it.
        private void ChangeMusicVolume(float delta)
        {
            musicVolume = StepVolume(musicVolume, delta);
            PlayerPrefs.SetFloat(MusicVolumeKey, musicVolume);
            ApplyVolumes();
        }

        // Turns the sound effects up or down and saves it.
        private void ChangeSfxVolume(float delta)
        {
            sfxVolume = StepVolume(sfxVolume, delta);
            PlayerPrefs.SetFloat(SfxVolumeKey, sfxVolume);
            ApplyVolumes();
        }

        // Adds the step and keeps the value between 0 and 1.
        private static float StepVolume(float volume, float delta)
        {
            // Rounded to 1 decimal, otherwise adding 0.1 again and again drifts (0.30000004)
            // and the text ends up showing 29% or 31%.
            return Mathf.Clamp01(Mathf.Round((volume + delta) * 10f) / 10f);
        }

        // Sets the volume on every AudioSource and updates the % texts.
        private void ApplyVolumes()
        {
            musicSource.volume = musicBaseVolume * musicVolume;

            for (int i = 0; i < sfxSources.Length; i++)
                sfxSources[i].volume = sfxBaseVolumes[i] * sfxVolume;

            musicValueText.text = $"{Mathf.RoundToInt(musicVolume * 100)}%";
            sfxValueText.text = $"{Mathf.RoundToInt(sfxVolume * 100)}%";
        }
    }
}
