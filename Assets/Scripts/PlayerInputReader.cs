using System;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class PlayerInputReader : MonoBehaviour
{
    public static PlayerInputReader Instance;
    private GameInput gameInput;
    public Vector2 Move => gameInput.Player.Move.ReadValue<Vector2>();
    public Vector2 Look => gameInput.Player.Look.ReadValue<Vector2>();
    public bool JumpHold => gameInput.Player.Jump.IsPressed();
    public bool JumpPressed => gameInput.Player.Jump.WasPressedThisFrame();
    public bool LookHold => gameInput.Player.LookHold.IsPressed();

    public event Action InteractPressed;
    public event Action LookHoldStarted;
    public event Action LookHoldCanceled;

    private void Awake()
    {
        Instance = this;
        var modes = InputModeManager.instance;
        if (modes == null)
            modes = gameObject.AddComponent<InputModeManager>();
        gameInput = modes.Actions;
    }
    private void OnEnable()
    {
        gameInput.Player.Interact.performed += OnInteract;
        gameInput.Player.LookHold.started += OnLookHoldStarted;
        gameInput.Player.LookHold.canceled += OnLookHoldCanceled;
    }
    private void OnDisable()
    {
        gameInput.Player.Interact.performed -= OnInteract;
        gameInput.Player.LookHold.started -= OnLookHoldStarted;
        gameInput.Player.LookHold.canceled -= OnLookHoldCanceled;
    }

    private void OnLookHoldCanceled(InputAction.CallbackContext context)
    {
        LookHoldCanceled?.Invoke();
    }

    private void OnLookHoldStarted(InputAction.CallbackContext context)
    {
        LookHoldStarted?.Invoke();
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        InteractPressed?.Invoke();
    }
}
