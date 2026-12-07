using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    AudioSource _source;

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

    public void PlayOneShot(AudioClip clip, float volume = 1f, bool isRandomPitch = true)
    {
        if (isRandomPitch)
        {
            _source.pitch = Random.Range(0.8f, 1.2f);
        }
        _source.PlayOneShot(clip, volume);
    }

    public void PlaySound(AudioClip clip, float volume)
    {
        _source.clip = clip;
        _source.volume = volume;
        _source.Play();
    }

    public void StopSound()
    {
        _source.Stop();
    }

    public void PlayClipAtPoint(AudioClip clip, Vector3 position, float volume = 1f, bool isRandomPitch = true)
    {
        if (isRandomPitch)
        {
            _source.pitch = Random.Range(0.8f, 1.2f);
        }
        AudioSource.PlayClipAtPoint(clip, position, volume);
    }
}
