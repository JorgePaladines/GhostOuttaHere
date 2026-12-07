using UnityEngine;

public class Cannon : MonoBehaviour, IPossessable
{
    [Header("Possession Settings")]
    private bool isPossessed = false;
    [SerializeField] private float possessionTimeLimit = 10f; // -1 = infinite, 0 = unpossessable, >0 = time limit
    [SerializeField] private Vector3 cameraOffset = Vector3.zero;
    [SerializeField] private Vector3 launchDirectionOnUnpossess = Vector3.forward;
    [SerializeField] private Vector3 launchPositionOnUnpossess = Vector3.zero;
    [SerializeField] private float launchForceOnUnpossess = 10f;

    // IPossessable properties
    public bool IsPossessed => isPossessed;
    public float PossessionTimeLimit => possessionTimeLimit;
    public Vector3 CameraOffset => cameraOffset;
    public Vector3 LaunchDirection => launchDirectionOnUnpossess;
    public Vector3 LaunchPosition => launchPositionOnUnpossess;
    public float LaunchForce => launchForceOnUnpossess;

    [SerializeField] private float aimingSpeed = 30f; // Degrees per second to rotate aiming direction
    [SerializeField] private float maxAimAngle = 80f; // Max angle in degrees for aiming
    private float currentAimAngle = 0f;

    [SerializeField] AudioClip _normalUnpossessSound;
    [SerializeField] private ParticleSystem _smokeEffect;

    private void Start()
    {
        if (_smokeEffect != null)
        {
            _smokeEffect.Stop();
        }
    }

    public Vector3 GetCurrentVelocity()
    {
        return Vector3.zero; // Cannon itself doesn't move, so velocity is always zero
    }

    public void OnPossess(Vector3 velocityBefore)
    {
        isPossessed = true;
        currentAimAngle = Mathf.Atan2(transform.forward.x, transform.forward.z) * Mathf.Rad2Deg;
    }

    public void OnUnpossess()
    {
        isPossessed = false;
        if (_smokeEffect != null)
        {
            _smokeEffect.Play();
        }
        if (_normalUnpossessSound != null)
        {
            AudioManager.Instance.PlayOneShot(_normalUnpossessSound);
        }
        CameraShake.Instance.ShakeCamera(0.5f, 2f);
    }

    public void OnLeftZonePressed()
    {
    }

    public void OnLeftZoneHeld()
    {
        currentAimAngle += -1f * aimingSpeed * Time.deltaTime;
        currentAimAngle = Mathf.Clamp(currentAimAngle, -maxAimAngle, maxAimAngle);
        transform.rotation = Quaternion.Euler(0f, currentAimAngle, 0f);
    }

    public void OnLeftZoneReleased()
    {
        // Handle left zone release (e.g., fire the cannon)
    }

    public void OnRightZonePressed()
    {
        // Handle right zone press (e.g., start aiming)
    }

    public void OnRightZoneHeld()
    {
        currentAimAngle += aimingSpeed * Time.deltaTime;
        currentAimAngle = Mathf.Clamp(currentAimAngle, -maxAimAngle, maxAimAngle);
        transform.rotation = Quaternion.Euler(0f, currentAimAngle, 0f);
    }

    public void OnRightZoneReleased()
    {
        // Handle right zone release (e.g., fire the cannon)
    }

    public void OnMiddleZonePressed()
    {
        Possessor.Instance.Unpossess();
    }

    public void OnMiddleZoneHeld()
    {
        // Handle middle zone hold (e.g., update aiming direction)
    }

    public void OnMiddleZoneReleased()
    {
        // Handle middle zone release (e.g., fire the cannon)
    }
}