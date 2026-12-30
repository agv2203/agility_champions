// Ruta: Assets/Scripts/Obstacles/PauseTableObstacle.cs
using UnityEngine;
using System.Collections;

public class PauseTableObstacle : BaseObstacle
{
    [Header("Tiempo de espera")]
    public float waitTime = 5f;

    [Header("Dificultad de la mesa")]
    [Tooltip("1.0 = medio. La mesa de espera es un punto de control intermedio.")]
    public float pauseTableDifficultyMultiplier = 1.0f;

    protected override void OnDogEnter(DogController dog)
    {
        if (isCompleted) return;
        StartCoroutine(WaitOnTable(dog));
    }

    private IEnumerator WaitOnTable(DogController dog)
    {
        dog.SetExecuting(true);

        // Bloquear también al guía para que no se aleje
        GameManager.Instance.PauseGame();

        float elapsed = 0f;
        while (elapsed < waitTime)
        {
            elapsed += Time.unscaledDeltaTime; // unscaledDeltaTime porque el juego está pausado
            UIManager.Instance?.ShowCountdown($"Mesa: {Mathf.Ceil(waitTime - elapsed):0}s");
            yield return null;
        }

        UIManager.Instance?.HideCountdown();

        // Reanudar el juego
        GameManager.Instance.ResumeGame();
        dog.SetExecuting(false);

        if (ValidateExecution())
            CompleteObstacle();
    }

    protected override bool ValidateExecution() => true;

    /// <summary>
    /// Retorna el multiplicador de dificultad específico para esta mesa.
    /// </summary>
    protected override float GetObstacleDifficultyMultiplier() => pauseTableDifficultyMultiplier;
}