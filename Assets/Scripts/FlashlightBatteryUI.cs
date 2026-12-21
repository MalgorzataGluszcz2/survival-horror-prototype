using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FlashlightBatteryUI : MonoBehaviour
{
    [SerializeField] private Slider _batterySlider;
    [SerializeField] private TMP_Text _batteryText;

    public void UpdateBatteryChargery(float currentBatteryValu, float maxBatteryValue)
    { 
        _batterySlider.maxValue = maxBatteryValue;
        _batterySlider.value = currentBatteryValu;
        _batteryText.text = _batterySlider.value + " / " + _batterySlider.maxValue;
    }
}
