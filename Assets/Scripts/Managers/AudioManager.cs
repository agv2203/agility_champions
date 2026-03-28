// Ruta: Assets/Scripts/Managers/AudioManager.cs
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Fuentes de audio")]
    [SerializeField] private AudioSource musicSource;  // Para música de fondo (loop)
    [SerializeField] private AudioSource sfxSource;    // Para efectos puntuales

    [Header("Clips de música")]
    public AudioClip menuMusic;
    public AudioClip gameMusic;

    [Header("Clips de efectos")]
    public AudioClip obstacleCompletedSFX;  // Obstáculo superado
    public AudioClip faultSFX;              // Falta cometida
    public AudioClip finishSFX;             // Carrera terminada
    public AudioClip countdownSFX;          // Cuenta atrás al inicio

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // --- Música ---

    public void PlayMenuMusic() => PlayMusic(menuMusic);
    public void PlayGameMusic() => PlayMusic(gameMusic);

    public void StopMusic()
    {
        musicSource.Stop();
    }

    private void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    // --- Efectos de sonido ---

    public void PlayObstacleCompleted() => PlaySFX(obstacleCompletedSFX);
    public void PlayFault() => PlaySFX(faultSFX);
    public void PlayFinish() => PlaySFX(finishSFX);
    public void PlayCountdown() => PlaySFX(countdownSFX);

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip);  // PlayOneShot permite superponer sonidos
    }

    // --- Volumen ---

    public void SetMusicVolume(float volume)  // volume entre 0 y 1
    {
        musicSource.volume = Mathf.Clamp01(volume);
    }

    public void SetSFXVolume(float volume)
    {
        sfxSource.volume = Mathf.Clamp01(volume);
    }
}