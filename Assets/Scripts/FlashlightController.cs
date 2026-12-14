using UnityEngine;
using UnityEngine.InputSystem;

public class FlashlightController : MonoBehaviour
{
    [SerializeField] private GameObject _light;
    bool _isLightOn = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (_isLightOn)
            {
                FlashlightIsOff();
            }
            else
            {
                FlashlightIsOn();
            }
        }
    }

    void FlashlightIsOff()
    {
        _isLightOn = false;
        _light.SetActive(false);
    }

    void FlashlightIsOn()
    {
        _isLightOn = true;
        _light.SetActive(true);
    }
}
