// Ruta: Assets/Scripts/UI/ResultsSceneUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResultsSceneUI : MonoBehaviour
{
    [Header("Textos de resultados")]
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text faultsText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text ratingText;

    [Header("Botones")]
    [SerializeField] private Button menuButton;
    [SerializeField] private Button retryButton;

    [Header("SelectionData")]
    public SelectionData selectionData;

    private void Start()
    {
        // Conectar botones
        menuButton.onClick.AddListener(GoToMenu);
        retryButton.onClick.AddListener(Retry);

        // Mostrar resultados
        ShowResults();
    }

    private void ShowResults()
    {
        if (ScoreManager.Instance == null) return;

        float time = ScoreManager.Instance.ElapsedTime;
        int faults = ScoreManager.Instance.Faults;
        float score = ScoreManager.Instance.FinalScore;
        bool elim = ScoreManager.Instance.IsEliminated;

        int mins = (int)(time / 60);
        float secs = time % 60;

        if (timeText != null) timeText.text = $"Tiempo:  {mins:00}:{secs:00.0}";
        if (faultsText != null) faultsText.text = $"Faltas:  {faults}";

        if (elim)
        {
            if (scoreText != null) scoreText.text = "Puntuación:  —";
            if (ratingText != null)
            {
                ratingText.text = "ELIMINADO";
                ratingText.color = UnityEngine.Color.red;
            }
        }
        else
        {
            if (scoreText != null) scoreText.text = $"Puntuación:  {score:F1}";
            if (ratingText != null)
            {
                ratingText.color = UnityEngine.Color.white;
                if (faults == 0)
                    ratingText.text = "¡Ronda limpia!";
                else if (faults <= 5)
                    ratingText.text = "¡Muy bien!";
                else if (faults <= 15)
                    ratingText.text = "Bien, sigue practicando";
                else
                    ratingText.text = "Necesitas más práctica";
            }
        }
    }

    private void GoToMenu()
    {
        SceneLoader.Instance.LoadMainMenu();
    }

    private void Retry()
    {
        if (selectionData != null && selectionData.selectedTrack != null)
            SceneLoader.Instance.LoadSelectedTrack();
        else
            SceneLoader.Instance.LoadMainMenu();
    }
}