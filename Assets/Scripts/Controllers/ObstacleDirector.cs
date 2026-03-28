// Ruta: Assets/Scripts/Controllers/ObstacleDirector.cs
using UnityEngine;

public class ObstacleDirector : MonoBehaviour
{
    [SerializeField] private DogController dog;

    [Header("Tecla de envío")]
    public KeyCode sendDogKey = KeyCode.Space; // cambia en el Inspector si quieres otra tecla

    private void Update()
    {
        if (!GameManager.Instance.isGameRunning) return;
        if (GameManager.Instance.isPaused) return;

        if (Input.GetKeyDown(sendDogKey))
            DirectDogToNextObstacle();
    }

    private void DirectDogToNextObstacle()
    {
        BaseObstacle[] allObstacles = FindObjectsByType<BaseObstacle>(FindObjectsSortMode.None);
        BaseObstacle nearestObstacle = null;
        float minDist = float.MaxValue;

        foreach (var obs in allObstacles)
        {
            float dist = Vector2.Distance(dog.transform.position, obs.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearestObstacle = obs;
            }
        }

        if (nearestObstacle != null)
        {
            Debug.Log($"Enviando perro al obstáculo más cercano: {nearestObstacle.obstacleNumber}");
            dog.MoveToObstacle(nearestObstacle.transform.position);
        }
    }

    private int GetNextObstacleNumber()
    {
        BaseObstacle[] all = FindObjectsByType<BaseObstacle>(FindObjectsSortMode.None);
        int min = int.MaxValue;
        foreach (var obs in all)
            if (!obs.isCompleted && obs.obstacleNumber < min)
                min = obs.obstacleNumber;
        return min == int.MaxValue ? -1 : min;
    }
}