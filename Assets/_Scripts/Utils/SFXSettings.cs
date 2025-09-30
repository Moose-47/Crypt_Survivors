using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SFXSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer sfxMixer;
    [SerializeField] private Slider sfxSlider;
    void Start() {
        if (PlayerPrefs.HasKey("sfxVol")) {
            LoadVolume();
        }
        else {
            setSoundVolume();
        }
    }

    public void setSoundVolume() {
        float volume = sfxSlider.value;
        sfxMixer.SetFloat("sfxVolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("soundVol", volume);
    }

    private void LoadVolume() {
        sfxSlider.value = PlayerPrefs.GetFloat("soundVol");
        setSoundVolume();
    }
}
