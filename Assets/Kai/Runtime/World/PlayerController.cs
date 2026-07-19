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
        private bool controlsEnabled = true;
        private InputAction fallbackMove;
        private InputAction fallbackInteract;

        public event Action InteractionRequested;
        public bool ControlsEnabled => controlsEnabled;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            if (moveAction == null)
            {
                fallbackMove = new InputAction("Move", InputActionType.Value);
                fallbackMove.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
                fallbackMove.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow").With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
            }
            if (interactAction == null)
            {
                fallbackInteract = new InputAction("Interact", InputActionType.Button, "<Keyboard>/space");
                fallbackInteract.AddBinding("<Keyboard>/e");
            }
        }
        private void OnEnable()
        {
            moveAction?.action.Enable();
            interactAction?.action.Enable();
            fallbackMove?.Enable();
            fallbackInteract?.Enable();
        }
        private void OnDisable()
        {
            moveAction?.action.Disable();
            interactAction?.action.Disable();
            fallbackMove?.Disable();
            fallbackInteract?.Disable();
        }
        private void Update()
        {
            if (!controlsEnabled)
            {
                input = Vector2.zero;
                return;
            }

            input = moveAction == null ? fallbackMove.ReadValue<Vector2>() : moveAction.action.ReadValue<Vector2>();
            var pressed = interactAction == null ? fallbackInteract.WasPressedThisFrame() : interactAction.action.WasPressedThisFrame();
            if (pressed) RequestInteraction();
        }
        private void FixedUpdate()
        {
            body.linearVelocity = controlsEnabled ? TopDownMotor.CalculateVelocity(input, speed) : Vector2.zero;
        }

        public void SetControlsEnabled(bool enabled)
        {
            controlsEnabled = enabled;
            if (enabled) return;

            input = Vector2.zero;
            if (body == null) body = GetComponent<Rigidbody2D>();
            if (body != null) body.linearVelocity = Vector2.zero;
        }

        public void RequestInteraction()
        {
            if (controlsEnabled) InteractionRequested?.Invoke();
        }
    }
}
