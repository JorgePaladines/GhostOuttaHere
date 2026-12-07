using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using UnityEngine.InputSystem;
using TMPro;
using System;
using System.Collections;
using UnityEngine.SceneManagement;

/// <summary>
/// This will be an invisible panel that acts like a button, starts the game, and starts tracking the player's distance
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("Objects to Track")]
    [SerializeField] private CameraOrbiter _cameraOrbiter;
    [SerializeField] private CameraShake _cameraShaker;
    [SerializeField] private Transform _startPoint;
    [SerializeField] private Ball _ball;
    private Rigidbody _ballRb;
    private const string BestDistanceKey = "BestDistance";
    public float BestDistance => PlayerPrefs.GetFloat(BestDistanceKey, 0f);

    [Header("UI Elements")]
    [SerializeField] private RectTransform _mainMenuUI;

    [SerializeField] private RectTransform _bestRecordUI;
    [SerializeField] private RectTransform _distanceTextUI;
    [SerializeField] private RectTransform _countdownUI;
    [SerializeField] private GameObject _loseUI;
    [SerializeField] private TextMeshProUGUI _metersReachedText;

    [Header("Start Settings")]
    [SerializeField] Vector3 _launchAngleOnStart;
    [SerializeField] float _launchForceOnStart;
    [SerializeField] AudioClip _startSound;
    public bool IsGameStarted;
    public UnityEvent OnPressStart;
    public UnityEvent OnGameplayStart;
    public UnityEvent OnGameEnd;

    [Header("Lose Settings")]
    private bool playerLost = false;
    private float _distance;
    [SerializeField] private float _loseVelocityThreshold = 10f;
    public float LoseVelocityThreshold => _loseVelocityThreshold;
    [SerializeField] private float _loseDistanceThreshold = 50f;
    [SerializeField] private float _loseTimeThreshold = 5f;
    [SerializeField] bool _isLoseTimerRunning;
    public bool IsLoseTimerRunning => _isLoseTimerRunning;
    [SerializeField] float _loseTimer;

    #region SingletonStuff
    public static GameManager Instance { get; private set; }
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
    #endregion

    private void OnEnable()
    {
        // InputController.Instance.OnZonePressed += HandleGameStart;
        InputController.Instance.JumpInputReceived += HandleGameStart;
    }

    private void OnDisable()
    {
        // InputController.Instance.OnZonePressed -= HandleGameStart;
        InputController.Instance.JumpInputReceived -= HandleGameStart;
    }

    private void Start()
    {
        if (_cameraOrbiter != null)
        {
            _cameraOrbiter.ActivateOrbiter(false);
        }

        _ballRb = _ball.GetComponent<Rigidbody>();
        _ballRb.useGravity = false;

        if (BestDistance > 0f && _bestRecordUI != null)
        {
            _bestRecordUI.gameObject.SetActive(true);
            _bestRecordUI.GetComponentInChildren<TextMeshProUGUI>().text = $"{BestDistance:F2}";
        }
        else
        {
            _bestRecordUI.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Calculates and displays the distance between the ball and the starting point, after the game has been started
    /// </summary>
    private void Update()
    {
        if (IsGameStarted)
        {
            CalculateDistance();

            bool isLoseConditionMet = _ball.isActiveAndEnabled && _ballRb.linearVelocity.magnitude < _loseVelocityThreshold && _distance > _loseDistanceThreshold;
            if (isLoseConditionMet && IsGameStarted)
            {
                _countdownUI.gameObject.SetActive(true);
                _countdownUI.GetComponent<TextMeshProUGUI>().text = $"{GetLoseCountdownSeconds()}";

                if (!_isLoseTimerRunning)
                {
                    _countdownUI.gameObject.SetActive(false);
                    _loseTimer = _loseTimeThreshold;
                    _isLoseTimerRunning = true;
                }

                _loseTimer -= Time.deltaTime;
                if (_loseTimer <= 0f)
                {
                    LoseGame();
                }
            }
            else if (_isLoseTimerRunning)
            {
                // only reset once, when the lose condition stops being met
                _countdownUI.gameObject.SetActive(false);
                _isLoseTimerRunning = false;
                _loseTimer = _loseTimeThreshold;
            }
        }
    }

    private void HandleGameStart()
    {
        if (!IsGameStarted && !playerLost)
        {
            StartGame();
        }
        else if (!IsGameStarted && playerLost)
        {
            RestartScene();
        }
    }

    private void CalculateDistance()
    {
        if (Possessor.Instance.CurrentPossession != null && _startPoint != null)
        {
            _distance = Mathf.Abs(Vector3.Distance(Possessor.Instance.CurrentPossession.transform.position, _startPoint.position));
            _distanceTextUI.GetComponent<TextMeshProUGUI>().text = $"{Math.Truncate(_distance)} m";
        }
    }

    public void StartGame()
    {
        _mainMenuUI.gameObject.SetActive(false);

        IsGameStarted = true;
        _isLoseTimerRunning = false;

        if (_startSound != null)
        {
            AudioManager.Instance.PlayOneShot(_startSound, 1f, false);
        }

        OnPressStart?.Invoke();

        _cameraShaker.ShakeCamera();

        StartCoroutine(LaunchDelay());
        StartCoroutine(StartActionsDelayed());
    }

    public void LoseGame()
    {
        if (playerLost) return;
        OnGameEnd?.Invoke();

        IsGameStarted = false;
        playerLost = true;

        _ballRb.linearVelocity = Vector3.zero;
        _ballRb.isKinematic = true;
        _ballRb.useGravity = false;

        _distanceTextUI.gameObject.SetActive(false);
        _countdownUI.gameObject.SetActive(false);
        _loseUI.gameObject.SetActive(true);

        float roundedDistance = Mathf.Round(_distance * 100f) / 100f;
        _metersReachedText.text = $"{roundedDistance:F2}";

        BackgroundMusicManager.Instance.FadeOutMusic(1f);

        if (_distance > BestDistance)
        {
            PlayerPrefs.SetFloat(BestDistanceKey, roundedDistance);
            PlayerPrefs.Save(); // forces immediate write to disk (important on Android before app kill)
        }
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    IEnumerator LaunchDelay()
    {
        yield return new WaitForSeconds(2.3f);
        _ballRb.useGravity = true;
        _ball.LaunchInDirection(_launchAngleOnStart, _launchForceOnStart);
    }

    IEnumerator StartActionsDelayed()
    {
        yield return new WaitForSeconds(3.5f);
        Possessor.Instance.SetMainPossession();
        _cameraOrbiter.transform.rotation = Quaternion.Euler(4f, _cameraOrbiter.transform.rotation.eulerAngles.y, 0f);
        _cameraOrbiter.ActivateOrbiter(true);
        OnGameplayStart?.Invoke();
    }

    public int GetLoseCountdownSeconds()
    {
        return Mathf.CeilToInt(_loseTimer);
    }
}
