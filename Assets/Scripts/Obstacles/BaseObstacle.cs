// Ruta: Assets/Scripts/Obstacles/BaseObstacle.cs
using UnityEditor.U2D.Aseprite;
using UnityEngine;

public abstract class BaseObstacle : MonoBehaviour
{
    [Header("Config del obstáculo")]
    public int obstacleNumber;
    public bool isCompleted = false;

    [Header("Sentido de entrada")]
    public bool checkEntryDirection = true;  // false solo en PauseTable
    private bool validEntryMade = false; // true cuando pasa por el EntryTrigger

    protected abstract void OnDogEnter(DogController dog);
    protected abstract bool ValidateExecution();

    // Llamado por EntryTrigger cuando el perro pasa por el lado correcto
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
            // Verificar sentido de entrada
            if (checkEntryDirection && !validEntryMade)
            {
                ScoreManager.Instance.EliminateForWrongOrder();
                AudioManager.Instance?.PlayFault();
                Debug.Log($"Obstáculo {obstacleNumber} — entrada por lado incorrecto. ELIMINADO.");
                return;
            }

            // Obstáculo 1 — arrancar cronómetro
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
        // Resetear entrada válida si el perro sale sin completar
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