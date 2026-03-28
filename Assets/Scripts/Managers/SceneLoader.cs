// Ruta: Assets/Scripts/Managers/SceneLoader.cs
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f; // Aseguramos que no esté en pausa
        SceneManager.LoadScene(sceneName);
    }

    public void LoadMainMenu() => LoadScene("MainMenu");
    public void LoadResults() => LoadScene("ResultsScene");

    public void LoadSelectedTrack()
    {
        var track = GameManager.Instance.selectionData.selectedTrack;
        if (track != null)
            LoadScene(track.sceneName);
        else
            Debug.LogWarning("No hay pista seleccionada.");
    }
}