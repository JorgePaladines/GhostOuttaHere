using System.Collections;
using UnityEngine;

public class Vehicle : MonoBehaviour, IPossessable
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

    private Rigidbody rb;
    private Vector3 movementDirection;

    [SerializeField] private float steeringSpeed = 90f;    // Degrees per second to rotate velocity
    [SerializeField] private float forwardSpeed = 10f;      // Target forward speed
    [SerializeField] private float acceleration = 5f;       // Speed change per second
    [SerializeField] private float boostSpeed = 20f;       // Speed change per second
    private bool isBoosting = false;

    private float currentSpeed = 0f;

    [SerializeField] AudioClip continuousSound;
    [SerializeField] private float volume = 1.5f;

    [Header("Unpossession")]
    [SerializeField] AudioClip _normalUnpossessSound;
    [SerializeField] AudioClip _explosionSound;
    [SerializeField] private ParticleSystem explosionEffect;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentSpeed = 0f;

        if (explosionEffect != null)
        {
            explosionEffect.Stop();
        }
    }

    private void FixedUpdate()
    {
        if (!isPossessed) return;

        float targetSpeed = isBoosting ? boostSpeed : forwardSpeed;

        Vector3 currentVelocity = rb.linearVelocity;

        // Separate horizontal and vertical components
        Vector3 horizontalVelocity = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
        float verticalVelocity = currentVelocity.y;

        // Accelerate / decelerate toward target speed
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.fixedDeltaTime);

        // Apply steering if there's horizontal input
        if (movementDirection != Vector3.zero && horizontalVelocity.magnitude > 0.1f)
        {
            float rotationAngle = movementDirection.x * steeringSpeed * Time.fixedDeltaTime;
            Quaternion rotation = Quaternion.AngleAxis(rotationAngle, Vector3.up);
            transform.rotation *= rotation; // Rotate the vehicle itself
            horizontalVelocity = rotation * horizontalVelocity;
        }

        // Apply currentSpeed on the horizontal plane, preserving direction
        if (horizontalVelocity.magnitude > 0.01f)
            horizontalVelocity = horizontalVelocity.normalized * currentSpeed;
        else
            horizontalVelocity = transform.forward * currentSpeed;

        rb.linearVelocity = new Vector3(horizontalVelocity.x, verticalVelocity, horizontalVelocity.z);
    }

    public Vector3 GetCurrentVelocity()
    {
        return rb.linearVelocity;
    }

    public void OnPossess(Vector3 velocityBefore)
    {
        isPossessed = true;
        forwardSpeed += velocityBefore.magnitude;
        boostSpeed += velocityBefore.magnitude;
        rb.linearVelocity = transform.forward * (forwardSpeed + velocityBefore.magnitude);
        rb.AddForce(transform.forward * velocityBefore.magnitude, ForceMode.Impulse);
        if (continuousSound != null)
        {
            AudioManager.Instance.PlaySound(continuousSound, volume);
        }
    }

    public void OnUnpossess()
    {
        isPossessed = false;
        launchForceOnUnpossess += rb.linearVelocity.magnitude; // Add current speed to launch force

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

    private IEnumerator DisablePossession(float duration)
    {
        possessionTimeLimit = 0;
        yield return new WaitForSeconds(duration);
        possessionTimeLimit = 3f;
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
        isBoosting = true;
    }

    public void OnLeftZonePressed() { }
    public void OnLeftZoneReleased()
    {
        movementDirection = Vector3.zero;
    }

    public void OnRightZonePressed() { }
    public void OnRightZoneReleased()
    {
        movementDirection = Vector3.zero;
    }

    public void OnMiddleZonePressed()
    {
        isBoosting = true;
    }

    public void OnMiddleZoneReleased()
    {
        isBoosting = false;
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

        Possessor.Instance.Unpossess(); // Force unpossess on crash

        if (currentSpeed >= 10f)
        {
            if (explosionEffect != null)
            {
                if (_explosionSound != null)
                {
                    AudioManager.Instance.PlayOneShot(_explosionSound);
                }
                explosionEffect.Play();
            }

            CameraShake.Instance.ShakeCamera(0.6f, 1f);
        }
    }
}
