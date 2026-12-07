using UnityEngine;

public class PushCollider : MonoBehaviour
{
    [SerializeField] private float _upwardForceMultiplier;
    [SerializeField] private float _forwardForceMultiplier;
    [SerializeField] private bool _useRigidbodyDirection = true;
    [SerializeField] private bool _replaceUpwardVelocity;
    [SerializeField] private bool _replaceForwardVelocity;
    [SerializeField] private AudioClip _sound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Ball>(out Ball ball))
        {
            if (other.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                float upwardForce = _upwardForceMultiplier;
                if (rb.linearVelocity.y < -3f) //when the player is falling down hard it can feel like the trampoline does nothing, we will boost its power in these cases
                {
                    _replaceUpwardVelocity = true;
                }

                Vector3 pushDirection = _useRigidbodyDirection ? rb.linearVelocity.normalized : transform.forward;
                if (_replaceForwardVelocity)
                {
                    Vector3 horizontalDirection = Vector3.ProjectOnPlane(pushDirection, Vector3.up).normalized;
                    if (horizontalDirection == Vector3.zero)
                    {
                        horizontalDirection = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
                    }

                    Vector3 velocity = rb.linearVelocity;
                    velocity.x = horizontalDirection.x * _forwardForceMultiplier;
                    velocity.z = horizontalDirection.z * _forwardForceMultiplier;
                    rb.linearVelocity = velocity;
                }
                else
                {
                    rb.AddForce(pushDirection * _forwardForceMultiplier, ForceMode.Impulse);
                }

                if (_replaceUpwardVelocity)
                {
                    Vector3 velocity = rb.linearVelocity;
                    velocity.y = upwardForce;
                    rb.linearVelocity = velocity;
                }
                else
                {
                    rb.AddForce(Vector3.up * upwardForce, ForceMode.Impulse);
                }

                if (_sound != null)
                {
                    AudioManager.Instance.PlayOneShot(_sound, 1f);
                }
            }
        }
    }
}
