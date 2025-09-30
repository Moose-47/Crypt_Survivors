using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderValueDisplay : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text valueText;

    private void Start()
    {
        // Initialize text with current slider value
        UpdateText(slider.value);
        Debug.Log(valueText);
        Debug.Log(slider.value);
        // Listen to slider value changes
        slider.onValueChanged.AddListener(UpdateText);
    }

    private void UpdateText(float value)
    {
        valueText.text = ((int)value).ToString(); 
    }

    private void OnDestroy()
    {
        slider.onValueChanged.RemoveListener(UpdateText); // Clean up listener
    }
}
