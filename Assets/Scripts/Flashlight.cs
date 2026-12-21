using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Flashlight : MonoBehaviour
{
    [SerializeField] float _maxBattery = 100;
    [SerializeField] float _currentBattery;
    [SerializeField] Slider _batterySlider;
    [SerializeField] float _batterySliderAnimSpeed = 15.0f;
    [SerializeField] Light _light;
    Coroutine _decreaseBatteryEnergy;
    //FlashlightBatteryUI _flashlightBatteryUI;
    bool _flashlightIsOn = true;
    float _delayTime = 3.0f;
    float _decreacedAmount = 10.0f;

    void Awake()
    {
        _currentBattery = _maxBattery;

        if (_batterySlider != null)
        {
            _batterySlider.maxValue = _maxBattery;
            _batterySlider.value = _currentBattery;
        }

        LightStateActualization();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            SwitchFlashlightOnOff();
        }

        if (_batterySlider != null && !Mathf.Approximately(_batterySlider.value, _currentBattery))
        {
            _batterySlider.value = Mathf.MoveTowards(_batterySlider.value, _currentBattery, _batterySliderAnimSpeed * Time.deltaTime);
        }
    }

    void SwitchFlashlightOnOff()
    {
        // Check if battery has power
        if (!_flashlightIsOn && _currentBattery <= 0.0f)
        {
            Debug.Log("Battery doesn't have any energy left!");
            return;
        }

        _flashlightIsOn = !_flashlightIsOn;
        LightStateActualization();
    }

    public void IncreaseFlashlightBattery(float amount)
    {
        _currentBattery += amount;
        _currentBattery = Mathf.Clamp(_currentBattery, 0.0f, _maxBattery);
        Debug.Log("You picked up !" + _currentBattery + " battery's energy!");
    }
    private void LightStateActualization()
    {
        if (_light != null)
        {
            _light.enabled = _flashlightIsOn;
        }

        if (_flashlightIsOn)
        {
            if (_decreaseBatteryEnergy == null)
                _decreaseBatteryEnergy = StartCoroutine(DecreaseFlashlightBattery());
        }
        else
        {
            if (_decreaseBatteryEnergy != null)
            { 
                StopCoroutine(_decreaseBatteryEnergy);
                _decreaseBatteryEnergy = null;
            }
        }
    }

    private IEnumerator DecreaseFlashlightBattery()
    {
        while (_currentBattery > 0)
        {
            yield return new WaitForSeconds(_delayTime);

            _currentBattery -= _decreacedAmount;
            _currentBattery = Mathf.Clamp(_currentBattery, 0.0f, _maxBattery);
        }

        yield return new WaitUntil(() => _batterySlider.value <= 0.01f);

        _flashlightIsOn = false;
        LightStateActualization();

        Debug.Log("Battery is out of power!");
    }

}
