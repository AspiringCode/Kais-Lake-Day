using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LakeSafe.Kai
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference interactAction;
        [SerializeField, Min(0f)] private float speed = 4f;
        private Rigidbody2D body;
        private Vector2 input;

        public event Action InteractionRequested;

        private void Awake() => body = GetComponent<Rigidbody2D>();
        private void OnEnable()
        {
            moveAction?.action.Enable();
            interactAction?.action.Enable();
        }
        private void OnDisable()
        {
            moveAction?.action.Disable();
            interactAction?.action.Disable();
        }
        private void Update()
        {
            input = moveAction == null ? Vector2.zero : moveAction.action.ReadValue<Vector2>();
            if (interactAction != null && interactAction.action.WasPressedThisFrame()) RequestInteraction();
        }
        private void FixedUpdate() => body.linearVelocity = TopDownMotor.CalculateVelocity(input, speed);

        public void RequestInteraction() => InteractionRequested?.Invoke();
    }
}
