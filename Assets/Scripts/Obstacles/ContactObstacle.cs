// Ruta: Assets / Scripts / Obstacles / ContactObstacle.cs
// Usado para: Dog Walk (pasarela), A-Frame, Seesaw (balancín)
using UnityEngine;

public class ContactObstacle : BaseObstacle
{
    [Header("Zonas de contacto")]
    public Collider2D entryContactZone;  // Zona amarilla de entrada
    public Collider2D exitContactZone;   // Zona amarilla de salida

    [Header("Dificultad del contacto")]
    [Tooltip("1.0 = medio-alto. Las pasarelas y balancines suelen ser complejos.")]
    public float contactDifficultyMultiplier = 1.15f;

    private bool entryContactMade = false;
    private bool exitContactMade = false;
    private DogController currentDog;

    protected override void OnDogEnter(DogController dog)
    {
        currentDog = dog;
        dog.SetExecuting(true);
    }

    // Llamado por los triggers de las zonas de contacto
    public void OnEntryZoneTouched() => entryContactMade = true;
    public void OnExitZoneTouched() => exitContactMade = true;

    private void OnTriggerExit2D(Collider2D other)
    {
        if (isCompleted) return;
        if (other.GetComponent<DogController>() == null) return;

        currentDog?.SetExecuting(false);

        if (!ValidateExecution())
        {
            ScoreManager.Instance.AddFault(5);
            AudioManager.Instance.PlayFault();
            Debug.Log($"Zona de contacto fallida en obstáculo {obstacleNumber}. +5 faltas.");
        }

        CompleteObstacle();
    }

    protected override bool ValidateExecution() =>
        entryContactMade && exitContactMade;

    /// <summary>
    /// Retorna el multiplicador de dificultad específico para este contacto.
    /// </summary>
    protected override float GetObstacleDifficultyMultiplier() => contactDifficultyMultiplier;
}