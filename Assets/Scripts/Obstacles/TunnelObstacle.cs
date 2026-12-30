// Ruta: Assets/Scripts/Obstacles/TunnelObstacle.cs
using UnityEngine;
using System.Collections;

public class TunnelObstacle : BaseObstacle
{
    [Header("Tiempo de animación del túnel")]
    public float tunnelTime = 1f; // segundos que tarda el perro en cruzar

    [Header("Dificultad del túnel")]
    [Tooltip("1.0 = medio. Valores > 1 hacen el túnel más difícil (menos probabilidad de acierto).")]
    public float tunnelDifficultyMultiplier = 1.2f;

    protected override void OnDogEnter(DogController dog)
    {
        StartCoroutine(PassThroughTunnel(dog));
    }

    private IEnumerator PassThroughTunnel(DogController dog)
    {
        // El perro "entra" en el túnel
        dog.SetExecuting(true);

        // Espera el tiempo de cruce
        yield return new WaitForSeconds(tunnelTime);

        // El perro "sale" del túnel
        dog.SetExecuting(false);

        if (ValidateExecution())
            CompleteObstacle();
    }

    protected override bool ValidateExecution() => true;

    /// <summary>
    /// Retorna el multiplicador de dificultad específico para este túnel.
    /// </summary>
    protected override float GetObstacleDifficultyMultiplier() => tunnelDifficultyMultiplier;
}