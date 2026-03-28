// Ruta: Assets/Scripts/Obstacles/PauseTableObstacle.cs
using UnityEngine;
using System.Collections;

public class PauseTableObstacle : BaseObstacle
{
    [Header("Tiempo de espera")]
    public float waitTime = 5f;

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
}