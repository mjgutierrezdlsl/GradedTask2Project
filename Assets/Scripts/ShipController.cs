using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShipController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float _thrustSpeed = 5f;
    [SerializeField] private float _rotationSpeed = 100f;

    [Header("Shooting Settings")]
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Bullet _bulletPrefab;

    private Rigidbody2D _rigidbody;
    private Vector2 _inputDirection;
    private InputSystem_Actions _inputs;


    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _inputs = new();
    }

    private void OnEnable()
    {
        _inputs.Player.Enable();
        _inputs.Player.Attack.performed += OnAttackPressed;
    }

    private void OnDisable()
    {
        _inputs.Player.Attack.performed -= OnAttackPressed;
        _inputs.Player.Disable();
    }

    private void OnAttackPressed(InputAction.CallbackContext context)
    {
        var bullet = Instantiate(_bulletPrefab, _spawnPoint.position, Quaternion.identity);
        bullet.SetDirection(transform.up);
    }

    private void Update()
    {
        _inputDirection = _inputs.Player.Move.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        _rigidbody.AddForce(_inputDirection.y * _thrustSpeed * transform.up);
        _rigidbody.MoveRotation(_rigidbody.rotation + _rotationSpeed * -_inputDirection.x * Time.fixedDeltaTime);

    }
}
