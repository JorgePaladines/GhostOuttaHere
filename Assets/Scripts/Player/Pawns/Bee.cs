using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bee : MonoBehaviour, IPossessable
{
    [Header("Possession Settings")]
    private bool isPossessed = false;
    [SerializeField] private float possessionTimeLimit = 3f; // -1 = infinite, 0 = unpossessable, >0 = time limit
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

    [Header("Forces")]
    [SerializeField] private float initialForwardForce = 8f;
    [SerializeField] private float liftForce = 5f;
    [SerializeField] private float steeringSpeed = 30f;
    [SerializeField] private float extraGravity = 20f;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 8f;
    [SerializeField] private float minVelocityToRotate = 0.2f;

    [Header("Input")]
    [SerializeField] private float inputCooldown = 0.5f;

    [SerializeField] AudioClip continuousSound;
    [SerializeField] private float volume = 1.5f;

    [Header("Unpossession")]
    [SerializeField] AudioClip _normalUnpossessSound;
    [SerializeField] AudioClip _explosionSound;
    [SerializeField] private ParticleSystem explosionEffect;

    private Rigidbody _rb;
    private float middleNextInputTime = 0f;

    private Vector3 movementDirection;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.isKinematic = true;
        _rb.useGravity = false;
        _rb.constraints = RigidbodyConstraints.FreezeRotation;

        if (explosionEffect != null)
        {
            explosionEffect.Stop();
        }
    }

    private void FixedUpdate()
    {
        if (!IsPossessed) return;

        // Only steer if there's input
        if (movementDirection != Vector3.zero)
        {
            // Get current velocity
            Vector3 currentVelocity = _rb.linearVelocity;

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
                _rb.linearVelocity = new Vector3(horizontalVelocity.x, verticalVelocity, horizontalVelocity.z);
            }
        }

        // Apply extra gravity
        _rb.AddForce(Vector3.down * extraGravity, ForceMode.Force);

        AlignNoseToVelocity();
    }

    public Vector3 GetCurrentVelocity()
    {
        return _rb.linearVelocity;
    }

    public void OnPossess(Vector3 velocityBefore)
    {
        isPossessed = true;
        _rb.isKinematic = false;
        _rb.useGravity = true;
        _rb.AddForce(transform.forward * (initialForwardForce + velocityBefore.magnitude), ForceMode.Impulse);
        if (continuousSound != null)
        {
            AudioManager.Instance.PlaySound(continuousSound, volume);
        }
    }

    public void OnUnpossess()
    {
        isPossessed = false;
        launchForceOnUnpossess += _rb.linearVelocity.magnitude; // Add current speed to launch force

        if (continuousSound != null)
        {
            AudioManager.Instance.StopSound();
        }

        if (_normalUnpossessSound != null)
        {
            AudioManager.Instance.PlayOneShot(_normalUnpossessSound);
        }
        StartCoroutine(DisablePossession(3f));
    }

    private IEnumerator DisablePossession(float delay)
    {
        possessionTimeLimit = 0;
        yield return new WaitForSeconds(delay);
        possessionTimeLimit = 3f;
    }

    public void OnLeftZonePressed()
    {

    }

    public void OnLeftZoneHeld()
    {
        movementDirection = Vector3.left;
    }

    public void OnLeftZoneReleased()
    {
        // Handle left zone release (e.g., stop flying)
    }

    public void OnRightZonePressed()
    {

    }

    public void OnRightZoneHeld()
    {
        movementDirection = Vector3.right;
    }

    public void OnRightZoneReleased()
    {
        // Handle right zone release (e.g., stop flying)
    }

    public void OnMiddleZonePressed()
    {
        if (Time.time < middleNextInputTime) return;

        _rb.AddForce(Vector3.up * liftForce, ForceMode.Impulse);
        // _rb.AddForce(Possessor.Instance.CurrentCamera.transform.forward * forwardForce, ForceMode.Impulse);

        middleNextInputTime = Time.time + inputCooldown;
    }

    public void OnMiddleZoneHeld()
    {
        // Handle middle zone held (e.g., continue flying)
    }

    public void OnMiddleZoneReleased()
    {
        // Handle middle zone release (e.g., stop flying)
    }

    private void AlignNoseToVelocity()
    {
        if (_rb.linearVelocity.magnitude < minVelocityToRotate) return;

        Quaternion targetRotation = Quaternion.LookRotation(_rb.linearVelocity.normalized);

        _rb.MoveRotation(Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPossessed)
        {
            return;
        }

        if (other.gameObject.name == "PossessionCollision" || other.gameObject.name.Contains("GridSpawnerTrigger"))
        {
            return;
        }

        if (other.gameObject.layer == LayerMask.NameToLayer("Default"))
        {
            Possessor.Instance.Unpossess(); // Force unpossess on crash

            if (explosionEffect != null)
            {
                if (_explosionSound != null)
                {
                    AudioManager.Instance.PlayOneShot(_explosionSound);
                }
                explosionEffect.Play();
            }

            CameraShake.Instance.ShakeCamera(0.5f, 0.5f);
        }
    }
}
