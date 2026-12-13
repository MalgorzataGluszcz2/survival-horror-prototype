using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _mouseSensivity = 0.15f;
    [SerializeField] private Transform _cameraPosition;
    float _cameraRotationX = 0f;
    Vector2 _moveInput;
    Vector2 _lookInput;
    Rigidbody _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        CameraLook();
    }

    void FixedUpdate()
    {
        Movement();
    }

    void OnMove(InputValue value)
    {
        _moveInput = value.Get<Vector2>();
    }

    void OnLook(InputValue value)
    {
        _lookInput = value.Get<Vector2>();
    }

    void CameraLook()
    {
        // Player rotation (left/right) y coordinate
        float lookingAround = _lookInput.x * _mouseSensivity;
        transform.Rotate(Vector3.up * lookingAround);

        // Player rotation (up/down) x coordinate
        _cameraRotationX -= _lookInput.y * _mouseSensivity;
        _cameraRotationX = Mathf.Clamp(_cameraRotationX, -85, 85);
        _cameraPosition.localRotation = Quaternion.Euler(_cameraRotationX, 0, 0);
    }

    void Movement()
    {
        //If the player presses the W key, the character moves forward
        Vector3 moveDirection = transform.right * _moveInput.x + transform.forward * _moveInput.y;

        _rb.linearVelocity = new Vector3(moveDirection.x * _speed, _rb.linearVelocity.y, moveDirection.z * _speed);
        
    }
}
