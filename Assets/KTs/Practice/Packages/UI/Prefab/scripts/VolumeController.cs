using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public AudioMixer audioMixer;

    public Slider musicSlider;
    public Slider sfxSlider;

    void Start()
    {
        if (PlayerPrefs.HasKey("musicVolume"))
        {
            LoadVolume();
        }
        else
        {
            PlayerPrefs.SetFloat("musicVolume", 1);
            PlayerPrefs.SetFloat("sfxVolume", 1);
            LoadVolume();
        }
    }

    public void SetMusicVolume()
    {
        float volume = musicSlider.value;
        float decibels = volume > 0 ? Mathf.Log10(volume) * 20 : -80f;
        audioMixer.SetFloat("musicVolume", decibels);
    }

    public void SetSFXVolume()
    {
        float volume = sfxSlider.value;
        float decibels = volume > 0 ? Mathf.Log10(volume) * 20 : -80f;
        audioMixer.SetFloat("sfxVolume", decibels);
    }

    public void SaveVolume()
    {
        PlayerPrefs.SetFloat("musicVolume", musicSlider.value);
        PlayerPrefs.SetFloat("sfxVolume", sfxSlider.value);
    }

    public void LoadVolume()
    {
        float musicVol = PlayerPrefs.GetFloat("musicVolume", 1);
        float sfxVol = PlayerPrefs.GetFloat("sfxVolume", 1);

        musicSlider.value = musicVol;
        sfxSlider.value = sfxVol;

        float musicDb = musicVol > 0 ? Mathf.Log10(musicVol) * 20 : -80f;
        float sfxDb = sfxVol > 0 ? Mathf.Log10(sfxVol) * 20 : -80f;

        audioMixer.SetFloat("musicVolume", musicDb);
        audioMixer.SetFloat("sfxVolume", sfxDb);
    }
}