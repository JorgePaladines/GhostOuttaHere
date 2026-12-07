using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class BackgroundMusicManager : MonoBehaviour
{
    public static BackgroundMusicManager Instance { get; private set; }
    AudioSource _source;

    [SerializeField] private AudioClip _mainMenuMusic;
    [SerializeField] private AudioClip _stageMusic;
    [SerializeField, Range(0f, 1f)] private float _menuMusicVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float _stageMusicVolume = 0.3f;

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

        _source = GetComponent<AudioSource>();
    }

    private void Start()
    {
        PlayMenuMusic(_menuMusicVolume);
    }

    public void PlayMenuMusic(float volume)
    {
        _source.clip = _mainMenuMusic;
        _source.volume = volume;
        _source.Play();
    }

    public void PlayStageMusic(float volume)
    {
        _source.clip = _stageMusic;
        _source.volume = volume;
        _source.Play();
    }

    public void PlayMusic(AudioClip clip, float volume)
    {
        _source.clip = clip;
        _source.volume = volume;
        _source.Play();
    }

    public void StopMusic()
    {
        _source.Stop();
    }

    public void FadeOutMusic(float duration)
    {
        StartCoroutine(FadeOutCoroutine(duration));
    }

    public void FadeOutAndPlayStageMusic(float fadeDuration)
    {
        StartCoroutine(FadeOutAndPlayStageMusicCoroutine(fadeDuration));
    }

    private IEnumerator FadeOutCoroutine(float duration)
    {
        float startVolume = _source.volume;

        if (duration <= 0f)
        {
            _source.Stop();
            _source.volume = startVolume;
            yield break;
        }

        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            _source.volume = Mathf.Lerp(startVolume, 0f, elapsedTime / duration);
            yield return null;
        }

        _source.Stop();
        _source.volume = startVolume;
    }

    private IEnumerator FadeOutAndPlayStageMusicCoroutine(float fadeDuration)
    {
        yield return FadeOutCoroutine(fadeDuration);
        PlayStageMusic(_stageMusicVolume);
    }
}