// Ruta: Assets/Scripts/Managers/CircuitManager.cs
using UnityEngine;

public class CircuitManager : MonoBehaviour
{
   
        public static CircuitManager Instance { get; private set; }

        public int TotalObstacles { get; private set; }
        private int currentObstacleIndex = 1;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void StartCircuit(int totalObs)
        {
            TotalObstacles = totalObs;
            currentObstacleIndex = 1;
        }

        public bool IsNextObstacle(int number)
        {
            return number == currentObstacleIndex;
        }

        public void OnObstacleCompleted(int number)
        {
            Debug.Log($"Obstáculo {number} completado.");
            currentObstacleIndex++;

            if (currentObstacleIndex > TotalObstacles)
            {
                Debug.Log("¡Circuito completado!");
                ScoreManager.Instance.FinishRun();
                SceneLoader.Instance.LoadResults();
            }
        }
    }
