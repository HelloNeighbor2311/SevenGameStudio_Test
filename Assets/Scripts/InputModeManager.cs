using UnityEngine;

[DefaultExecutionOrder(-200)]
[DisallowMultipleComponent]
public class InputModeManager : MonoBehaviour
{
    public static InputModeManager instance { get; private set; }
    public bool IsUIMode { get; private set; }
    internal GameInput Actions { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            enabled = false;
            return;
        }

        instance = this;
        Actions = new GameInput();
    }

    private void OnEnable()
    {
        if (IsUIMode)
            EnterUIMode();
        else
            EnterGameplayMode();
    }

    private void OnDisable()
    {
        Actions?.Disable();
    }

    private void OnDestroy()
    {
        Actions?.Dispose();
        if (instance == this)
            instance = null;
    }

    public void SwitchMode()
    {
        if (IsUIMode)
            EnterGameplayMode();
        else
            EnterUIMode();
    }

    public void EnterGameplayMode()
    {
        IsUIMode = false;
        Actions.UI.Disable();
        Actions.Player.Enable();
    }

    public void EnterUIMode()
    {
        IsUIMode = true;
        Actions.Player.Disable();
        Actions.UI.Enable();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
