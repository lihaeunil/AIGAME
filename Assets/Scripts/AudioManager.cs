using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("효과음")]
    public AudioClip itemSFX;
    public AudioClip obstacleSFX;
    public AudioClip jumpSFX;       // 👈 이게 있어야 함
    public AudioClip deathSFX;      // 👈 이게 있어야 함

    [Header("배경음악")]
    public AudioClip readyBGM;
    public AudioClip playBGM;
    public AudioClip endingBGM;

    private AudioSource sfxSource;
    private AudioSource bgmSource;

    void Awake()
    {
        Instance = this;
        sfxSource = gameObject.AddComponent<AudioSource>();
        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
    }

    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;
        bgmSource.pitch = 1f;
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void SetPlayBGMByStage(int stage)
    {
        float pitch = stage switch
        {
            1 => 1.0f,
            2 => 1.1f,
            3 => 1.2f,
            4 => 1.3f,
            _ => 1.0f
        };
        bgmSource.pitch = pitch;

        if (!bgmSource.isPlaying || bgmSource.clip != playBGM)
        {
            bgmSource.clip = playBGM;
            bgmSource.Play();
        }
    }

    public void StopBGM() => bgmSource.Stop();

    public void PlayItemSFX() => sfxSource.PlayOneShot(itemSFX);
    public void PlayObstacleSFX() => sfxSource.PlayOneShot(obstacleSFX);
    public void PlayJumpSFX() => sfxSource.PlayOneShot(jumpSFX);
    public void PlayDeathSFX() => sfxSource.PlayOneShot(deathSFX);
}