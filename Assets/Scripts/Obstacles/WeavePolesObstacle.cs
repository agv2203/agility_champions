// Ruta: Assets/Scripts/Obstacles/WeavePolesObstacle.cs
using UnityEngine;
using System.Collections.Generic;

public class WeavePolesObstacle : BaseObstacle
{
    [Header("Postes del slalom")]
    public List<Transform> poles;       // Arrastra los postes en orden en el Inspector
    public int requiredPoles = 6;       // Mínimo de postes a cruzar

    [Header("Dificultad del slalom")]
    [Tooltip("1.5 = difícil. El slalom es el obstáculo con mayor probabilidad de error.")]
    public float weaveDifficultyMultiplier = 1.5f;

    private int polesCompleted = 0;
    private bool firstPoleCorrect = false;

    protected override void OnDogEnter(DogController dog)
    {
        dog.SetExecuting(true);
        polesCompleted = 0;
        firstPoleCorrect = false;
    }

    // Llamado por cada poste individual (PoleGate component)
    public void OnPolePassed(int poleIndex, bool fromCorrectSide)
    {
        if (!fromCorrectSide)
        {
            ScoreManager.Instance.AddFault(5);
            AudioManager.Instance.PlayFault();
            return;
        }
        polesCompleted++;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (isCompleted) return;
        var dog = other.GetComponent<DogController>();
        if (dog == null) return;

        dog.SetExecuting(false);

        if (ValidateExecution())
            CompleteObstacle();
        else
        {
            ScoreManager.Instance.AddFault(5);
            AudioManager.Instance.PlayFault();
            Debug.Log($"Slalom incompleto: {polesCompleted}/{requiredPoles} postes. +5 faltas.");
        }
    }

    protected override bool ValidateExecution() =>
        polesCompleted >= requiredPoles;

    /// <summary>
    /// Retorna el multiplicador de dificultad específico para este slalom.
    /// </summary>
    protected override float GetObstacleDifficultyMultiplier() => weaveDifficultyMultiplier;
}