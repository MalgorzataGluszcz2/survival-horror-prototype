using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _mouseSensivity = 0.15f;
    [SerializeField] private Transform _camerraPosition;
    Vector2 _moveInput;
    Vector2 _lookInput;
    Vector3 _direction;
    Rigidbody _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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

    void Movement()
    {
        //If the player presses the W key, the character moves forward
        Vector3 moveDirection = transform.right * _moveInput.x + transform.forward * _moveInput.y;

        _rb.linearVelocity = new Vector3(moveDirection.x * _speed, _rb.linearVelocity.y, moveDirection.z * _speed);
        
    }
}
