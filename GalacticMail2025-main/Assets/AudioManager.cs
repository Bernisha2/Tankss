using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Source")]
   [SerializeField] public AudioSource MusicSource;
   [SerializeField] public AudioSource SFXSource;

[Header("Audio Clip")]
public AudioClip background;
public AudioClip hit;
public AudioClip grunt;
public AudioClip shoot;

private void Start()
    {
        MusicSource.clip = background;
        MusicSource.Play();

    }


public void PlaySFX(AudioClip clip)
{
    SFXSource.PlayOneShot(clip);
}
}