// Ruta: Assets/Scripts/Managers/UIManager.cs
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD in-game")]
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text faultsText;
    [SerializeField] private TMP_Text obstacleText;
    [SerializeField] private TMP_Text eliminatedText;  // nuevo — texto ELIMINADO

    [Header("Menú de pausa")]
    [SerializeField] private GameObject pausePanel;

    [Header("Pantalla de resultados")]
    [SerializeField] private GameObject resultsPanel;
    [SerializeField] private TMP_Text finalTimeText;
    [SerializeField] private TMP_Text finalFaultsText;
    [SerializeField] private TMP_Text finalScoreText;

    [Header("Countdown al inicio")]
    [SerializeField] private GameObject countdownPanel;
    [SerializeField] private TMP_Text countdownText;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        // Ocultar el texto ELIMINADO al inicio
        if (eliminatedText != null) eliminatedText.gameObject.SetActive(false);

        // Suscribirse a eventos de ScoreManager
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnTimeUpdated += UpdateTimerDisplay;
            ScoreManager.Instance.OnFaultsUpdated += UpdateFaultsDisplay;
            ScoreManager.Instance.OnRunFinished += ShowResultsPanel;
            ScoreManager.Instance.OnEliminated += ShowEliminatedText; // nuevo
        }
    }

    private void OnDestroy()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnTimeUpdated -= UpdateTimerDisplay;
            ScoreManager.Instance.OnFaultsUpdated -= UpdateFaultsDisplay;
            ScoreManager.Instance.OnRunFinished -= ShowResultsPanel;
            ScoreManager.Instance.OnEliminated -= ShowEliminatedText;
        }
    }

    // --- HUD ---

    public void ShowHUD() { if (hudPanel != null) hudPanel.SetActive(true); }
    public void HideHUD() { if (hudPanel != null) hudPanel.SetActive(false); }

    private void UpdateTimerDisplay(float seconds)
    {
        if (timerText == null) return;
        int mins = (int)(seconds / 60);
        float secs = seconds % 60;
        timerText.text = $"{mins:00}:{secs:00.0}";
    }

    private void UpdateFaultsDisplay(int faults)
    {
        if (faultsText != null)
            faultsText.text = $"Faltas: {faults}";
    }

    public void UpdateObstacleDisplay(int current, int total)
    {
        if (obstacleText != null)
            obstacleText.text = $"Obstáculo: {current} / {total}";
    }

    // --- ELIMINADO ---

    private void ShowEliminatedText()
    {
        if (eliminatedText == null) return;
        eliminatedText.gameObject.SetActive(true);
        eliminatedText.text = "ELIMINADO";
        eliminatedText.color = UnityEngine.Color.red;
    }

    // --- Pausa ---

    public void ShowPauseMenu()
    {
        if (pausePanel != null) pausePanel.SetActive(true);
        HideHUD();
    }

    public void HidePauseMenu()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        ShowHUD();
    }

    // --- Resultados ---

    private void ShowResultsPanel()
    {
        if (hudPanel != null) hudPanel.SetActive(false);

        if (resultsPanel == null)
        {
            SceneLoader.Instance.LoadResults();
            return;
        }

        resultsPanel.SetActive(true);

        float score = ScoreManager.Instance.FinalScore;
        float time = ScoreManager.Instance.ElapsedTime;
        int faults = ScoreManager.Instance.Faults;

        int mins = (int)(time / 60);
        float secs = time % 60;

        if (finalTimeText != null) finalTimeText.text = $"{mins:00}:{secs:00.0}";
        if (finalFaultsText != null) finalFaultsText.text = $"Faltas: {faults}";
        if (finalScoreText != null) finalScoreText.text = $"Puntuación: {score:F1}";
    }

    // --- Countdown ---

    public void ShowCountdown(string text)
    {
        if (countdownPanel != null) countdownPanel.SetActive(true);
        if (countdownText != null) countdownText.text = text;
    }

    public void HideCountdown()
    {
        if (countdownPanel != null) countdownPanel.SetActive(false);
    }


    public void UpdateStartCountdown(float secondsRemaining)
    {
        if (countdownText == null) return;
        if (countdownPanel != null) countdownPanel.SetActive(true);
        int secs = Mathf.CeilToInt(secondsRemaining);
        countdownText.text = $"Salida en: {secs}s";
    }

    public void HideStartCountdown()
    {
        if (countdownPanel != null) countdownPanel.SetActive(false);
    }
}