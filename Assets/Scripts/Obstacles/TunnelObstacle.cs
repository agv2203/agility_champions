// Ruta: Assets/Scripts/Obstacles/TunnelObstacle.cs
using UnityEngine;
using System.Collections;

public class TunnelObstacle : BaseObstacle
{
    [Header("Tiempo de animación del túnel")]
    public float tunnelTime = 1f; // segundos que tarda el perro en cruzar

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
}