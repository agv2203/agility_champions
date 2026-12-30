using UnityEngine;

public abstract class BaseObstacle : MonoBehaviour
    {
        [Header("Config del obstáculo")]
        public int obstacleNumber;
        public bool isCompleted = false;

        [Header("Dificultad del obstáculo")]
        [Tooltip("1.0 = dificultad media. Valores < 1 hacen el obstáculo más fácil, > 1 más difícil.")]
        public float obstacleDifficultyMultiplier = 1f;

        [Header("Sentido de entrada")]
        public bool checkEntryDirection = true;
        private bool validEntryMade = false;

        /// <summary>
        /// Retorna el multiplicador de dificultad para este obstáculo.
        /// La base devuelve obstacleDifficultyMultiplier, pero cada subclase puede sobrescribirlo.
        /// </summary>
        protected virtual float GetObstacleDifficultyMultiplier() => obstacleDifficultyMultiplier;

        protected abstract void OnDogEnter(DogController dog);
        protected abstract bool ValidateExecution();

        public void OnValidEntryDetected()
        {
            validEntryMade = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (isCompleted) return;

            // DETECCIÓN DEL GUÍA: Si el guía toca cualquier parte del obstáculo, eliminación
            if (other.CompareTag("Player") || other.GetComponent<GuideController>() != null)
            {
                ScoreManager.Instance.EliminateForWrongOrder(); // O una función específica EliminateForTouchingObstacle()
                AudioManager.Instance?.PlayFault();
                Debug.Log($"Guía tocó el obstáculo {obstacleNumber}. ELIMINADO.");
                return;
            }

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

                // Aleatoriedad del perro — error según inteligencia y dificultad del obstáculo
                float difficultyMult = GetObstacleDifficultyMultiplier();
                if (dog.MakesError(difficultyMult))
                {
                    ScoreManager.Instance.AddFault(5);
                    AudioManager.Instance?.PlayFault();
                    Debug.Log($"Obstáculo {obstacleNumber} — error del perro. +5 faltas.");
                    // Si el obstáculo es un salto, hacer caer la barra
                    var jumpObstacle = this as JumpObstacle;
                    jumpObstacle?.KnockBar(true);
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