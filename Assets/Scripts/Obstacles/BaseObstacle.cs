// Ruta: Assets/Scripts/Obstacles/BaseObstacle.cs
using UnityEngine;

public abstract class BaseObstacle : MonoBehaviour
{
    [Header("Config del obstáculo")]
    public int obstacleNumber;
    public bool isCompleted = false;

    [Header("Sentido de entrada")]
    public bool checkEntryDirection = true;
    private bool validEntryMade = false;

    protected abstract void OnDogEnter(DogController dog);
    protected abstract bool ValidateExecution();

    public void OnValidEntryDetected()
    {
        validEntryMade = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCompleted) return;

        var dog = other.GetComponent<DogController>();
        if (dog == null) return;

        if (CircuitManager.Instance.IsNextObstacle(obstacleNumber))
        {
            if (checkEntryDirection && !validEntryMade)
            {
                ScoreManager.Instance.EliminateForWrongOrder();
                AudioManager.Instance?.PlayFault();
                Debug.Log($"Obstáculo {obstacleNumber} — entrada incorrecta. ELIMINADO.");
                return;
            }

            // Aleatoriedad del perro — error según inteligencia
            if (dog.MakesError())
            {
                ScoreManager.Instance.AddFault(5);
                AudioManager.Instance?.PlayFault();
                Debug.Log($"Obstáculo {obstacleNumber} — error del perro. +5 faltas.");
            }

            if (obstacleNumber == 1)
                ScoreManager.Instance.OnCircuitStarted();

            OnDogEnter(dog);
        }
        else
        {
            ScoreManager.Instance.EliminateForWrongOrder();
            AudioManager.Instance?.PlayFault();
            Debug.Log($"Obstáculo {obstacleNumber} fuera de orden — ELIMINADO.");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<DogController>() != null && !isCompleted)
            validEntryMade = false;
    }

    protected void CompleteObstacle()
    {
        isCompleted = true;
        validEntryMade = false;
        AudioManager.Instance?.PlayObstacleCompleted();
        UIManager.Instance?.UpdateObstacleDisplay(
            obstacleNumber + 1,
            CircuitManager.Instance.TotalObstacles
        );
        CircuitManager.Instance.OnObstacleCompleted(obstacleNumber);
    }
}