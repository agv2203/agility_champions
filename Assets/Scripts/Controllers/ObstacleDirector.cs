// Ruta: Assets/Scripts/Controllers/ObstacleDirector.cs
using UnityEngine;
using UnityEngine.InputSystem;

public class ObstacleDirector : MonoBehaviour
{
    [SerializeField] private DogController dog;
    private PlayerControls controls;
    
    private void Awake()
    {
        controls = new PlayerControls();
    }

    // ObstacleDirector.cs — OnEnable/OnDisable
    private void OnEnable()
    {
        if (controls == null) controls = new PlayerControls();
        controls.SendDog.Enable();
        controls.SendDog.Button.performed += OnSendDog;
    }

    private void OnDisable()
    {
        controls.SendDog.Button.performed -= OnSendDog;
        controls.SendDog.Disable();
    }

    private void OnSendDog(InputAction.CallbackContext ctx)
    {
        if (!GameManager.Instance.isGameRunning) return;
        if (GameManager.Instance.isPaused) return;
        DirectDogToNearestObstacle();
    }

    private void DirectDogToNearestObstacle()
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

    public void SetDog(DogController newDog)
    {
        dog = newDog;
    }
}