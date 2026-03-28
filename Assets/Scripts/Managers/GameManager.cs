// Ruta: Assets/Scripts/Managers/GameManager.cs
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Selección actual")]
    public SelectionData selectionData; // Arrastra el SO desde el Inspector

    [Header("Estado")]
    public bool isGameRunning = false;
    public bool isPaused      = false;

    private void Awake()
    {
        // Patrón Singleton: solo una instancia, persiste entre escenas
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartGame()
    {
        isGameRunning = true;
        isPaused      = false;
        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        isPaused       = true;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused       = false;
        Time.timeScale = 1f;
    }

    public void EndGame()
    {
        isGameRunning  = false;
        Time.timeScale = 1f;
    }
}