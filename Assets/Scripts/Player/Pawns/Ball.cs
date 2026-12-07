using UnityEngine;

public class Ball : MonoBehaviour, IPossessable
{
    [Header("Possession Settings")]
    private bool isPossessed = false;
    [SerializeField] private float possessionTimeLimit = -1f; // -1 = infinite, 0 = unpossessable, >0 = time limit
    [SerializeField] private Vector3 cameraOffset = Vector3.zero;

    [Header("Movement Settings")]
    [SerializeField] private float steeringSpeed = 90f;    // Degrees per second to rotate velocity
    [SerializeField] private float launchForce = 20f;
    [SerializeField] private Vector3 launchDirectionOnUnpossess = new Vector3(0, 1, 1);
    [SerializeField] private Vector3 launchPositionOnUnpossess = Vector3.zero;
    [SerializeField] private float launchForceOnUnpossess = 0f;

    private Rigidbody rb;
    private Vector3 movementDirection;

    // IPossessable properties
    public float PossessionTimeLimit => possessionTimeLimit;
    public Vector3 CameraOffset => cameraOffset;
    public Vector3 LaunchDirection => launchDirectionOnUnpossess;
    public Vector3 LaunchPosition => launchPositionOnUnpossess;
    public float LaunchForce => launchForce;
    public bool IsPossessed => isPossessed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Only steer if there's input
        if (movementDirection != Vector3.zero)
        {
            // Get current velocity
            Vector3 currentVelocity = rb.linearVelocity;

            // Separate horizontal and vertical components
            Vector3 horizontalVelocity = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
            float verticalVelocity = currentVelocity.y;

            // Only steer if there's horizontal movement
            if (horizontalVelocity.magnitude > 0.1f)
            {
                // Steering is velocity-relative: rotate the current velocity direction
                // Left input rotates velocity left, right input rotates velocity right
                float rotationAngle = movementDirection.x * steeringSpeed * Time.fixedDeltaTime;

                // Rotate the horizontal velocity around the Y axis
                Quaternion rotation = Quaternion.AngleAxis(rotationAngle, Vector3.up);
                horizontalVelocity = rotation * horizontalVelocity;

                // Reapply velocity with same speed but new direction
                rb.linearVelocity = new Vector3(horizontalVelocity.x, verticalVelocity, horizontalVelocity.z);
            }
        }
    }

    public Vector3 GetCurrentVelocity()
    {
        return rb.linearVelocity;
    }

    public void OnPossess(Vector3 velocityBefore)
    {
        isPossessed = true;
    }

    public void OnUnpossess()
    {
        isPossessed = false;
    }

    public void OnLeftZonePressed()
    {
        // Debug.Log("Ball: Left zone pressed");
    }

    public void OnRightZonePressed()
    {
        // Debug.Log("Ball: Right zone pressed");
    }

    public void OnMiddleZonePressed()
    {
        // Debug.Log("Ball: Middle zone pressed");
        Vector3 launchDirection = Vector3.forward;
        LaunchInDirection(launchDirection);
    }

    public void OnLeftZoneHeld()
    {
        movementDirection = Vector3.left;
    }

    public void OnRightZoneHeld()
    {
        movementDirection = Vector3.right;
    }

    public void OnMiddleZoneHeld()
    {
        movementDirection = Vector3.zero;  // Stop steering, go straight
    }

    public void OnLeftZoneReleased()
    {
        movementDirection = Vector3.zero;  // Stop steering, go straight
    }

    public void OnRightZoneReleased()
    {
        movementDirection = Vector3.zero;  // Stop steering, go straight
    }

    public void OnMiddleZoneReleased() { }

    public void LaunchInDirection(Vector3 worldDirection, float? externalLaunchForce = null)
    {
        // If it is an external force, apply it
        if (externalLaunchForce != null && (float)externalLaunchForce > 0)
        {
            rb.AddForce(worldDirection.normalized * (float)externalLaunchForce, ForceMode.Impulse);
        }
        // If it is th eplayer clicking the middle Zone, it can only be applied during the lose window
        else if (rb.linearVelocity.magnitude < GameManager.Instance.LoseVelocityThreshold)
        {
            rb.AddForce(rb.linearVelocity.normalized * LaunchForce, ForceMode.Impulse);
        }
    }
}