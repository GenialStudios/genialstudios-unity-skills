using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GenialStudios.Input
{
    public class ModernInputController : MonoBehaviour
    {
        PlayerInputActions _playerInputActions;
        Vector2 _moveInput;

        public event Action OnJumpPerformed;

        public Vector2 GetMoveInput() => _moveInput;

        void Awake() => _playerInputActions = new PlayerInputActions();

        void OnEnable()
        {
            _playerInputActions.Gameplay.Enable();
            _playerInputActions.Gameplay.Jump.performed += HandleJumpPerformed;
        }

        void Update() => _moveInput = _playerInputActions.Gameplay.Move.ReadValue<Vector2>();

        void OnDisable()
        {
            _playerInputActions.Gameplay.Jump.performed -= HandleJumpPerformed;
            _playerInputActions.Gameplay.Disable();
        }

        void HandleJumpPerformed(InputAction.CallbackContext context) => OnJumpPerformed?.Invoke();
    }
}

