using UnityEngine;
using Unity.Cinemachine;

public class CameraOrbiter : MonoBehaviour
{
    [Header("Orbit Settings")]
    [SerializeField] private bool isActivated = true;
    [SerializeField] private float rotationSpeed = 5f; // How fast camera catches up to velocity direction
    [SerializeField] private float orbitDistance = 10f; // Distance from target
    [SerializeField] private float orbitHeight = 2f; // Y offset

    [Header("Fall Pitch Settings")]
    [SerializeField] private float fallVelocityThreshold = -50f; // Downward velocity (y) that triggers look-down
    [SerializeField] private float maxPitchAngle = 30f; // How far the camera tilts down to reveal the landing spot
    [SerializeField] private float heightAdjust = 6f; // The height of the camera above the target when looking down
    [SerializeField] private float pitchFollowSpeed = 1f; // How fast the camera pitches to fall angle
    [SerializeField] private float pitchRecoverSpeed = 5f; // How fast the camera pitches from the fall angle

    private CinemachineFollow cinemachineFollow;
    [SerializeField] private float currentOrbitAngle = 0f; // Current orbit angle
    private float currentPitchAngle = 0f; // Current vertical (downward) look angle

    private IPossessable currentPossession;

    public static CameraOrbiter Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    void Start()
    {
        // Get the Cinemachine Follow component
        cinemachineFollow = GetComponent<CinemachineFollow>();
        currentPossession = Possessor.Instance.GetCurrentPossession();

        if (cinemachineFollow == null)
        {
            Debug.LogError("CameraOrbiter: CinemachineFollow component not found!");
            enabled = false;
            return;
        }
    }

    void OnDestroy()
    {
        // Cleanup if needed
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void SetCurrentPossession(IPossessable possession)
    {
        currentPossession = possession;
    }

    void LateUpdate()
    {
        if (!isActivated) return;

        currentPossession = Possessor.Instance.GetCurrentPossession();

        float targetPitchAngle = 0f;

        if (currentPossession != null)
        {
            // Try to get Rigidbody from possessed object
            Rigidbody rb = currentPossession.transform.GetComponent<Rigidbody>();

            if (rb != null)
            {
                // Get horizontal velocity
                Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
                float speed = horizontalVelocity.magnitude;

                // Only rotate camera if object is moving
                if (speed > 0.1f)
                {
                    // Calculate the angle of movement direction
                    // This angle represents where the ball is going
                    float movementAngle = Mathf.Atan2(horizontalVelocity.x, horizontalVelocity.z) * Mathf.Rad2Deg;

                    // Smoothly interpolate to behind movement angle
                    float angleDifference = Mathf.DeltaAngle(currentOrbitAngle, movementAngle);
                    currentOrbitAngle += angleDifference * rotationSpeed * Time.deltaTime;

                    // Normalize angle to -180 to 180 range
                    currentOrbitAngle = Mathf.Repeat(currentOrbitAngle + 180f, 360f) - 180f;
                }

                // Tilt down to reveal the landing spot once falling fast enough
                if (rb.linearVelocity.y < fallVelocityThreshold)
                {
                    targetPitchAngle = maxPitchAngle;
                }
            }
            else
            {
                // No Rigidbody (e.g. CharacterController-based humanoid) — follow transform.forward
                Vector3 forward = currentPossession.transform.forward;
                float movementAngle = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;

                float angleDifference = Mathf.DeltaAngle(currentOrbitAngle, movementAngle);
                currentOrbitAngle += angleDifference * rotationSpeed * Time.deltaTime;

                currentOrbitAngle = Mathf.Repeat(currentOrbitAngle + 180f, 360f) - 180f;
            }
        }

        // Ease into the fall pitch slowly, but recover back to level faster
        float pitchLerpSpeed = targetPitchAngle > currentPitchAngle ? pitchFollowSpeed : pitchRecoverSpeed;
        currentPitchAngle = Mathf.Lerp(currentPitchAngle, targetPitchAngle, pitchLerpSpeed * Time.deltaTime);

        // Apply rotation to transform
        transform.rotation = Quaternion.Euler(currentPitchAngle, currentOrbitAngle, transform.rotation.eulerAngles.z);

        // Calculate Follow Offset based on orbit angle
        float angleInRadians = currentOrbitAngle * Mathf.Deg2Rad;

        // Negated to position behind the movement direction
        float offsetX = -orbitDistance * Mathf.Sin(angleInRadians);
        float offsetZ = -orbitDistance * Mathf.Cos(angleInRadians);

        // Raise the camera the further it pitches down, to keep the landing spot in view
        float pitchProgress = maxPitchAngle > 0f ? currentPitchAngle / maxPitchAngle : 0f;
        float offsetY = orbitHeight + heightAdjust * pitchProgress;

        // Update Cinemachine Follow Offset
        if (currentPossession != null)
        {
            cinemachineFollow.FollowOffset = new Vector3(offsetX + currentPossession.CameraOffset.x, offsetY + currentPossession.CameraOffset.y, offsetZ + currentPossession.CameraOffset.z);
        }
    }

    public void ActivateOrbiter(bool activate)
    {
        isActivated = activate;
    }
}
