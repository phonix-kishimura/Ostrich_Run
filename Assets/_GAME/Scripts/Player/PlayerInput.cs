using UnityEngine;
using InputAction = UnityEngine.InputSystem.InputAction;
using InputActionType = UnityEngine.InputSystem.InputActionType;
using InputActionSetupExtensions = UnityEngine.InputSystem.InputActionSetupExtensions;

[RequireComponent(typeof(PlayerController))]
public class PlayerInput : MonoBehaviour
{
    [SerializeField] private PlayerController player;

    private InputAction jumpAction;
    private InputAction slideAction;

    private void Awake()
    {
        if (player == null) player = GetComponent<PlayerController>();

        jumpAction = new InputAction("Jump", InputActionType.Button);
        InputActionSetupExtensions.AddBinding(jumpAction, "<Keyboard>/space");
        InputActionSetupExtensions.AddBinding(jumpAction, "<Keyboard>/upArrow");

        slideAction = new InputAction("Slide", InputActionType.Button);
        InputActionSetupExtensions.AddBinding(slideAction, "<Keyboard>/downArrow");
    }

    private void OnEnable()
    {
        jumpAction.performed += OnJumpPerformed;
        slideAction.started += OnSlideStarted;
        slideAction.canceled += OnSlideCanceled;

        jumpAction.Enable();
        slideAction.Enable();
    }

    private void OnDisable()
    {
        jumpAction.performed -= OnJumpPerformed;
        slideAction.started -= OnSlideStarted;
        slideAction.canceled -= OnSlideCanceled;

        jumpAction.Disable();
        slideAction.Disable();
    }

    private void OnDestroy()
    {
        jumpAction?.Dispose();
        slideAction?.Dispose();
    }

    private void OnJumpPerformed(InputAction.CallbackContext ctx) => player.TryJump();
    private void OnSlideStarted(InputAction.CallbackContext ctx) => player.SetSlide(true);
    private void OnSlideCanceled(InputAction.CallbackContext ctx) => player.SetSlide(false);
}
