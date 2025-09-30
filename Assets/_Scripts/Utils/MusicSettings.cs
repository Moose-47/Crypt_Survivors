using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class MusicSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer musicMixer;
    [SerializeField] private Slider musicSlider;
    void Start() {
        if (PlayerPrefs.HasKey("musicVol")) {
            LoadVolume();
        }
        else {
            setSoundVolume();
        }
    }

    public void setSoundVolume() {
        float volume = musicSlider.value;
        musicMixer.SetFloat("soundVolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("soundVol", volume);
    }

    private void LoadVolume() {
        musicSlider.value = PlayerPrefs.GetFloat("soundVol");
        setSoundVolume();
    }
}
