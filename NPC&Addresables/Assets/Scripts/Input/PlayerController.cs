using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class PlayerController : MonoBehaviour
{
    private InputActions _inputActions;
    private CharacterController _characterController;
    private Animator _animator;

    private float _moveSpeed = 5f;
    private float _turnSpeed = 150f;
    private float _moveInput;
    private float _turnInput;

    private float _gravity = -9.8f;
    private Vector3 _velocity;

    private void Awake()
    {
        _inputActions = new InputActions();
        _characterController = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
        GetControls();
    }

    private void GetControls()
    {
        _inputActions.PlayerActions.Move.performed += ctx => _moveInput = ctx.ReadValue<float>();
        _inputActions.PlayerActions.Move.canceled += ctx => _moveInput = 0f;

        _inputActions.PlayerActions.Turn.performed += ctx => _turnInput = ctx.ReadValue<float>();
        _inputActions.PlayerActions.Turn.canceled += ctx => _turnInput = 0f;
    }

    private void OnEnable()
    {
        _inputActions.Enable();
    }

    private void OnDisable()
    {
        _inputActions.Disable();
    }

    private void Update()
    {
        MoveCharacter();
        RotateCharacter();
        ApplyGravity();
    }

    private void ApplyGravity()
    {
        _velocity.y = -2f;
        _characterController.Move(_velocity * Time.deltaTime);
    }

    private void RotateCharacter()
    {
        transform.Rotate(Vector3.up, _turnInput * _turnSpeed * Time.deltaTime);
    }

    private void MoveCharacter()
    {
        Vector3 move = transform.forward * _moveInput * _moveSpeed * Time.deltaTime;
        if (_moveInput > 0)
            _animator.SetBool("IsRunning", true);
        else
            _animator.SetBool("IsRunning", false);

        _characterController.Move(move);
    }
}
