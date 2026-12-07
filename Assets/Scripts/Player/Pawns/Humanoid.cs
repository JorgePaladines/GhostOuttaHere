using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Humanoid : MonoBehaviour, IPossessable
{
    [Header("Possession Settings")]
    private bool isPossessed = false;
    [SerializeField] private float possessionTimeLimit = -1f; // -1 = infinite, 0 = unpossessable, >0 = time limit
    [SerializeField] private Vector3 cameraOffset = Vector3.zero;
    [SerializeField] private Vector3 launchDirectionOnUnpossess = Vector3.zero;
    [SerializeField] private Vector3 launchPositionOnUnpossess = Vector3.zero;
    [SerializeField] private float launchForceOnUnpossess = 0f;

    // IPossessable properties
    public bool IsPossessed => isPossessed;
    public float PossessionTimeLimit => possessionTimeLimit;
    public Vector3 CameraOffset => cameraOffset;
    public Vector3 LaunchDirection => launchDirectionOnUnpossess;
    public Vector3 LaunchPosition => launchPositionOnUnpossess;
    public float LaunchForce => launchForceOnUnpossess;

    [Header("Player")]
    [Tooltip("Move speed of the character in m/s")]
    public float MoveSpeed = 2.0f;

    [Tooltip("Sprint speed of the character in m/s")]
    public float SprintSpeed = 5.335f;

    [Tooltip("How fast the character turns to face movement direction")]
    [Range(0.0f, 0.3f)]
    public float RotationSmoothTime = 0.12f;

    [Tooltip("Turn speed in degrees per second")]
    public float TurnSpeed = 120f;

    [Tooltip("Acceleration and deceleration")]
    public float SpeedChangeRate = 10.0f;

    [Space(10)]
    [Tooltip("The height the player can jump")]
    public float JumpHeight = 1.2f;

    [Tooltip("The character uses its own gravity value. The engine default is -9.81f")]
    public float Gravity = -15.0f;

    [Space(10)]
    [Tooltip("Time required to pass before being able to jump again. Set to 0f to instantly jump again")]
    public float JumpTimeout = 0.50f;

    [Tooltip("Time required to pass before entering the fall state. Useful for walking down stairs")]
    public float FallTimeout = 0.15f;

    [Header("Player Grounded")]
    [Tooltip("If the character is grounded or not. Not part of the CharacterController built in grounded check")]
    public bool Grounded = true;

    [Tooltip("Useful for rough ground")]
    public float GroundedOffset = -0.14f;

    [Tooltip("The radius of the grounded check. Should match the radius of the CharacterController")]
    public float GroundedRadius = 0.28f;

    [Tooltip("What layers the character uses as ground")]
    public LayerMask GroundLayers;

    private Vector2 move = Vector2.zero;
    private bool jump = false;
    private float _speed;
    private float _animationBlend;
    private float _verticalVelocity;
    private float _terminalVelocity = 53.0f;

    // timeout deltatime
    private float _jumpTimeoutDelta;
    private float _fallTimeoutDelta;

    // animation IDs
    private int _animIDSpeed;
    private int _animIDGrounded;
    private int _animIDJump;
    private int _animIDFreeFall;
    private int _animIDMotionSpeed;

    private CharacterController _controller;
    private Animator _animator;
    private bool _hasAnimator;

    private void Start()
    {
        _controller = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
        _hasAnimator = _animator != null;

        AssignAnimationIDs();

        InputController.Instance.JumpInputReceived += () => this.jump = true;
    }

    private void AssignAnimationIDs()
    {
        _animIDSpeed = Animator.StringToHash("Speed");
        _animIDGrounded = Animator.StringToHash("Grounded");
        _animIDJump = Animator.StringToHash("Jump");
        _animIDFreeFall = Animator.StringToHash("FreeFall");
        _animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
    }

    private void Update()
    {
        _hasAnimator = TryGetComponent(out _animator);
    }


    private void FixedUpdate()
    {
        JumpAndGravity();
        GroundedCheck();

        if (isPossessed)
        {
            Move();
        }
    }

    private void Move()
    {
        float targetSpeed = MoveSpeed;

        // a reference to the players current horizontal velocity
        float currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z).magnitude;

        float speedOffset = 0.1f;

        // accelerate or decelerate to target speed
        if (currentHorizontalSpeed < targetSpeed - speedOffset ||
            currentHorizontalSpeed > targetSpeed + speedOffset)
        {
            // creates curved result rather than a linear one giving a more organic speed change
            // note T in Lerp is clamped, so we don't need to clamp our speed
            _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed, Time.deltaTime * SpeedChangeRate);

            // round speed to 3 decimal places
            _speed = Mathf.Round(_speed * 1000f) / 1000f;
        }
        else
        {
            _speed = targetSpeed;
        }

        _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.deltaTime * SpeedChangeRate);
        if (_animationBlend < 0.01f) _animationBlend = 0f;

        // Rotate left/right based on horizontal input
        if (move.x != 0f)
        {
            transform.Rotate(0f, move.x * TurnSpeed * Time.deltaTime, 0f);
        }

        // Always move along own forward vector
        _controller.Move(transform.forward * (_speed * Time.deltaTime) + new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);

        // update animator if using character
        if (_hasAnimator)
        {
            _animator.SetFloat(_animIDSpeed, _animationBlend);
            _animator.SetFloat(_animIDMotionSpeed, 1f);
        }
    }

    private void JumpAndGravity()
    {
        if (Grounded)
        {
            // reset the fall timeout timer
            _fallTimeoutDelta = FallTimeout;

            // update animator if using character
            if (_hasAnimator)
            {
                _animator.SetBool(_animIDJump, false);
                _animator.SetBool(_animIDFreeFall, false);
            }

            // stop our velocity dropping infinitely when grounded
            if (_verticalVelocity < 0.0f)
            {
                _verticalVelocity = -2f;
            }

            // Jump
            if (isPossessed && jump && _jumpTimeoutDelta <= 0.0f)
            {
                // the square root of H * -2 * G = how much velocity needed to reach desired height
                _verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);

                // update animator if using character
                if (_hasAnimator)
                {
                    _animator.SetBool(_animIDJump, true);
                }
            }

            // jump timeout
            if (_jumpTimeoutDelta >= 0.0f)
            {
                _jumpTimeoutDelta -= Time.deltaTime;
            }
        }
        else
        {
            // reset the jump timeout timer
            _jumpTimeoutDelta = JumpTimeout;

            // fall timeout
            if (_fallTimeoutDelta >= 0.0f)
            {
                _fallTimeoutDelta -= Time.deltaTime;
            }
            else
            {
                // update animator if using character
                if (_hasAnimator)
                {
                    _animator.SetBool(_animIDFreeFall, true);
                }
            }

            // if we are not grounded, do not jump
            jump = false;
        }

        // apply gravity over time if under terminal (multiply by delta time twice to linearly speed up over time)
        if (_verticalVelocity < _terminalVelocity)
        {
            _verticalVelocity += Gravity * Time.deltaTime;
        }
    }

    private void GroundedCheck()
    {
        // set sphere position, with offset
        Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z);

        Grounded = Physics.CheckSphere(spherePosition, GroundedRadius, GroundLayers, QueryTriggerInteraction.Ignore);

        // update animator if using character
        if (_hasAnimator)
        {
            _animator.SetBool(_animIDGrounded, Grounded);
        }
    }

    public Vector3 GetCurrentVelocity()
    {
        return _controller.velocity;
    }

    // IPossessable methods
    public void OnPossess(Vector3 velocityBefore)
    {
        isPossessed = true;
        _controller.Move(velocityBefore * Time.deltaTime); // Apply initial velocity when possessed
        move = new Vector2(0, 1); // Start with forward movement
    }

    public void OnUnpossess()
    {
        isPossessed = false;
        move = new Vector2(0, 0);
        _animator.SetFloat(_animIDSpeed, 0);
        _animator.SetFloat(_animIDMotionSpeed, 0);

        launchForceOnUnpossess += _controller.velocity.magnitude;

        StartCoroutine(DisablePossession(3f));
    }

    private IEnumerator DisablePossession(float duration)
    {
        possessionTimeLimit = 0;
        yield return new WaitForSeconds(duration);
        possessionTimeLimit = 3f;
    }

    public void OnMiddleZonePressed()
    {
        jump = true;
    }

    public void OnLeftZoneHeld()
    {
        move.x = -1;
    }

    public void OnRightZoneHeld()
    {
        move.x = 1;
    }

    public void OnLeftZoneReleased()
    {
        move.x = 0;
    }
    public void OnRightZoneReleased()
    {
        move.x = 0;
    }

    // private void OnJumpInputReceived()
    // {
    //     jump = true;
    // }

    public void OnLeftZonePressed() { }

    public void OnRightZonePressed() { }

    public void OnMiddleZoneHeld()
    {
        move.x = 0;
    }
    public void OnMiddleZoneReleased() { }

    public void OnLand()
    {
    }

    public void OnFootstep()
    {
    }
}