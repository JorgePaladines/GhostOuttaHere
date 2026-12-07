using UnityEngine;
using Unity.Cinemachine;
using System;

public class Possessor : MonoBehaviour
{
    private static Possessor instance;
    public static Possessor Instance => instance;

    [SerializeField] private Camera currentCamera;
    public Camera CurrentCamera => currentCamera;

    [SerializeField] private CinemachineCamera virtualCamera;

    [SerializeField] private Ball _mainPossession;
    public Ball MainPossession => _mainPossession;
    public IPossessable CurrentPossession;
    private float _possessionTimeRemaining;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    void Start()
    {
        if (currentCamera == null)
        {
            currentCamera = Camera.main;
        }

        // For testing, immediately possess the main possession at start
        //SetMainPossession();
    }

    void Update()
    {
        // Handle possession timer
        if (CurrentPossession != null && _possessionTimeRemaining > 0)
        {
            _possessionTimeRemaining -= Time.deltaTime;

            if (_possessionTimeRemaining <= 0)
            {
                Debug.Log("Possession time expired!");
                Unpossess(); // Return to main possession when time expires
            }
        }
    }

    private void OnEnable()
    {
        InputController.Instance.OnZonePressed += HandleZonePressed;
        InputController.Instance.OnZoneHeld += HandleZoneHeld;
        InputController.Instance.OnZoneReleased += HandleZoneReleased;

        InputController.Instance.MoveInputReceived += HandleMoveInputReceived;
        InputController.Instance.MoveInputStopped += HandleMoveInputStopped;
        InputController.Instance.JumpInputReceived += HandleJumpInputReceived;
        InputController.Instance.JumpInputStopped += HandleJumpInputStopped;
    }

    private void OnDisable()
    {
        InputController.Instance.OnZonePressed -= HandleZonePressed;
        InputController.Instance.OnZoneHeld -= HandleZoneHeld;
        InputController.Instance.OnZoneReleased -= HandleZoneReleased;

        InputController.Instance.MoveInputReceived -= HandleMoveInputReceived;
        InputController.Instance.MoveInputStopped -= HandleMoveInputStopped;
        InputController.Instance.JumpInputReceived -= HandleJumpInputReceived;
        InputController.Instance.JumpInputStopped -= HandleJumpInputStopped;
    }

    public IPossessable GetCurrentPossession()
    {
        return CurrentPossession;
    }

    /// <summary>
    /// Set the ball as the main possesion
    /// </summary>
    public void SetMainPossession()
    {
        if (_mainPossession != null)
        {
            _mainPossession.gameObject.SetActive(true);
            CurrentPossession = _mainPossession;

            // Set initial camera target
            if (virtualCamera != null)
            {
                virtualCamera.Follow = _mainPossession.transform;
            }
        }
    }

    /// <summary>
    /// Check if an object can be possessed (PossessionTimeLimit != 0)
    /// </summary>
    public bool CanPossess(IPossessable target)
    {
        if (target == null) return false;
        return target.PossessionTimeLimit != 0;
    }

    public void Possess(IPossessable newPossession)
    {
        // Check if the object can be possessed
        if (newPossession != null && !CanPossess(newPossession))
        {
            Debug.LogWarning("Cannot possess object: PossessionTimeLimit is 0");
            return;
        }

        Rigidbody rb = _mainPossession.GetComponent<Rigidbody>();

        Vector3 velocityBefore = rb.linearVelocity;
        rb.linearVelocity = Vector3.zero; // Stop the ball's movement when it enters the trigger

        // Unpossess current
        if (CurrentPossession != null)
            CurrentPossession.OnUnpossess();

        if (_mainPossession != null)
            _mainPossession.gameObject.SetActive(false);

        // Possess new object
        CurrentPossession = newPossession;

        if (CurrentPossession != null)
        {
            // Detach from parent to prevent deletion when parent is destroyed
            CurrentPossession.transform.SetParent(null);

            CurrentPossession.OnPossess(velocityBefore);
            CurrentPossession.transform.gameObject.tag = "Player"; // Change tag to Player for the possessed object

            // Change camera to follow new possession
            if (virtualCamera != null)
            {
                virtualCamera.Follow = CurrentPossession.transform;
            }

            // Setup timer
            float timeLimit = CurrentPossession.PossessionTimeLimit;
            if (timeLimit > 0)
            {
                _possessionTimeRemaining = timeLimit;
            }
            else if (timeLimit < 0)
            {
                _possessionTimeRemaining = -1; // Infinite
            }

            CameraOrbiter.Instance.SetCurrentPossession(CurrentPossession);
        }
    }

    /// <summary>
    /// Unpossess the current object
    /// </summary>
    public void Unpossess()
    {
        if (CurrentPossession != null)
        {
            CurrentPossession.OnUnpossess();

            Vector3 launchDir = CurrentPossession.transform.TransformDirection(CurrentPossession.LaunchDirection);
            Vector3 launchPos = CurrentPossession.transform.TransformPoint(CurrentPossession.LaunchPosition);
            float launchForce = CurrentPossession.LaunchForce;

            _possessionTimeRemaining = _mainPossession.PossessionTimeLimit;

            _mainPossession.transform.position = launchPos;
            _mainPossession.gameObject.SetActive(true);
            CurrentPossession = _mainPossession;
            CurrentPossession.OnPossess(Vector3.zero);
            _mainPossession.LaunchInDirection(launchDir, launchForce);

            // Change camera back to main possession
            if (virtualCamera != null)
            {
                virtualCamera.Follow = _mainPossession.transform;
            }
        }
    }

    private void HandleZonePressed(ScreenZone zone)
    {
        switch (zone)
        {
            case ScreenZone.Left: CurrentPossession?.OnLeftZonePressed(); break;
            case ScreenZone.Right: CurrentPossession?.OnRightZonePressed(); break;
            case ScreenZone.Middle: CurrentPossession?.OnMiddleZonePressed(); break;

        }
    }

    private void HandleZoneHeld(ScreenZone zone)
    {
        switch (zone)
        {
            case ScreenZone.Left: CurrentPossession?.OnLeftZoneHeld(); break;
            case ScreenZone.Right: CurrentPossession?.OnRightZoneHeld(); break;
            case ScreenZone.Middle: CurrentPossession?.OnMiddleZoneHeld(); break;

        }
    }

    private void HandleZoneReleased(ScreenZone zone)
    {
        switch (zone)
        {
            case ScreenZone.Left: CurrentPossession?.OnLeftZoneReleased(); break;
            case ScreenZone.Right: CurrentPossession?.OnRightZoneReleased(); break;
            case ScreenZone.Middle: CurrentPossession?.OnMiddleZoneReleased(); break;

        }
    }

    private void HandleMoveInputReceived(Vector2 move)
    {
        if (CurrentPossession != null)
        {
            if (move.x >= 0.5f)
            {
                // Debug.Log("Right move input received");
                CurrentPossession.OnRightZoneHeld();
            }
            else if (move.x <= -0.5f)
            {
                CurrentPossession.OnLeftZoneHeld();
            }
        }
    }

    private void HandleMoveInputStopped(Vector2 move)
    {
        if (CurrentPossession != null)
        {
            CurrentPossession.OnLeftZoneReleased();
            CurrentPossession.OnRightZoneReleased();
        }
    }

    private void HandleJumpInputReceived()
    {
        if (CurrentPossession != null)
        {
            CurrentPossession.OnMiddleZonePressed();
        }
    }

    private void HandleJumpInputStopped()
    {
        if (CurrentPossession != null)
        {
            CurrentPossession.OnMiddleZoneReleased();
        }
    }
}