using System;
using UnityEngine;
using UnityEngine.InputSystem;

enum ControlScheme
{
    Touch,
    Gamepad,
    KeyboardMouse
}

public class InputController : MonoBehaviour
{
    private static InputController instance;
    public static InputController Instance => instance;

    private InputSystemActions _inputActions;
    private MobileTouchController _touchController;
    [SerializeField] private ControlScheme _currentControlScheme;

    // Keyboard/gamepad input values
    private InputAction moveAction;
    private InputAction jumpAction;

    public Vector2 move;

    // Input events
    public event Action<Vector2> MoveInputReceived;
    public event Action<Vector2> MoveInputStopped;
    public event Action JumpInputReceived;
    public event Action JumpInputStopped;

    // Same events as MobileTouchController, but re-exposed for input type abstraction
    public event Action<ScreenZone> OnZonePressed;
    public event Action<ScreenZone> OnZoneHeld;
    public event Action<ScreenZone> OnZoneReleased;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        _inputActions = new InputSystemActions();
        _touchController = GetComponent<MobileTouchController>();

        moveAction = _inputActions.Player.Move;
        jumpAction = _inputActions.Player.Jump;
    }

    private void OnEnable()
    {
        _inputActions.Player.Enable();
        _touchController.OnZonePressed += HandleZonePressed;
        _touchController.OnZoneHeld += HandleZoneHeld;
        _touchController.OnZoneReleased += HandleZoneReleased;
    }

    private void OnDisable()
    {
        _inputActions.Player.Disable();
        _touchController.OnZonePressed -= HandleZonePressed;
        _touchController.OnZoneHeld -= HandleZoneHeld;
        _touchController.OnZoneReleased -= HandleZoneReleased;
    }

    private void Update()
    {
        if (_currentControlScheme == ControlScheme.KeyboardMouse || _currentControlScheme == ControlScheme.Gamepad)
        {
            move = moveAction.ReadValue<Vector2>();

            if (move.x != 0)
            {
                MoveInputReceived?.Invoke(move);
            }
            else
            {
                MoveInputStopped?.Invoke(Vector2.zero);
            }

            if (jumpAction.WasPressedThisFrame())
            {
                JumpInputReceived?.Invoke();
            }

            if (jumpAction.WasReleasedThisFrame())
            {
                JumpInputStopped?.Invoke();
            }
        }
    }

    public MobileTouchController GetTouchController()
    {
        return _touchController;
    }

    private void HandleZonePressed(ScreenZone zone)
    {
        if (_currentControlScheme == ControlScheme.Touch)
        {
            OnZonePressed?.Invoke(zone);
        }
    }

    private void HandleZoneHeld(ScreenZone zone)
    {
        if (_currentControlScheme == ControlScheme.Touch)
        {
            // Fires every frame
            OnZoneHeld?.Invoke(zone);
        }
    }

    private void HandleZoneReleased(ScreenZone zone)
    {
        if (_currentControlScheme == ControlScheme.Touch)
        {
            OnZoneReleased?.Invoke(zone);
        }
    }
}