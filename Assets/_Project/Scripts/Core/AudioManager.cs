using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;

    public void PlaySfx(AudioClip clip, Vector3 position)
    {
    }

    public void PlayMusic(AudioClip clip)
    {
    }

    public void SetVolumes(float master, float music, float sfx)
    {
    }
}
