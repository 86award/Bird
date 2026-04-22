using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _jumpForce;

    private Rigidbody2D _rb;
    private PlayerInput _playerInput;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _playerInput = GetComponent<PlayerInput>();
    }
    private void OnEnable()
    {
        _playerInput.actions["Jump"].started += OnJumpStarted;
    }

    private void OnDisable()
    {
        _playerInput.actions["Jump"].started -= OnJumpStarted;
    }

    private void OnJumpStarted(InputAction.CallbackContext obj)
    {
        _rb.AddForceY(_jumpForce, ForceMode2D.Impulse);
    }
}