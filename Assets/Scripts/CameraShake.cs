using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Shake Settings")]
    [SerializeField] private float _shakeDuration = 0.5f;
    [SerializeField] private float _shakeMagnitude = 0.1f;

    private Vector3 _originalPosition;
    [SerializeField] private float _shakeTimer;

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

    private void Start()
    {
        _originalPosition = transform.localPosition;
    }

    public void ShakeCamera(float? duration = null, float? magnitude = null)
    {
        if (duration.HasValue)
        {
            _shakeDuration = duration.Value;
        }

        if (magnitude.HasValue)
        {
            _shakeMagnitude = magnitude.Value;
        }

        _shakeTimer = _shakeDuration;
        StartCoroutine(ShakeCoroutine());
    }

    private IEnumerator ShakeCoroutine()
    {
        while (_shakeTimer > 0)
        {
            Vector3 randomOffset = Random.insideUnitSphere * _shakeMagnitude;
            transform.localPosition = _originalPosition + randomOffset;

            _shakeTimer -= Time.deltaTime;
            yield return null;
        }

        transform.localPosition = _originalPosition;
    }
}
