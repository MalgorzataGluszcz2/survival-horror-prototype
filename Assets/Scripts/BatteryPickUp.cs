using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class BatteryPickUp : MonoBehaviour
{
    [SerializeField] private Flashlight _flashlightSystem;
    private float _batteryEnergy = 15.0f;
    private bool _isPlayerInRange = false;

    void Start()
    {
        if (_flashlightSystem == null)
        {
            _flashlightSystem = FindAnyObjectByType<Flashlight>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isPlayerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isPlayerInRange = false;
        }
    }

    void Update()
    {
        if (_isPlayerInRange && Keyboard.current.eKey.wasPressedThisFrame)
            PickUp();
    }

    void PickUp()
    {
        if (_flashlightSystem != null)
        {
            Debug.Log("In PickUp Function!");
            _flashlightSystem.IncreaseFlashlightBattery(_batteryEnergy);
        }

        Destroy(gameObject);
    }
}
