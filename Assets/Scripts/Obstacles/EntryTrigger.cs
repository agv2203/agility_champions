// Ruta: Assets/Scripts/Obstacles/EntryTrigger.cs
using UnityEngine;

// Este script va en un GameObject hijo del obstáculo
// con un BoxCollider2D fino en el lado de entrada válida
public class EntryTrigger : MonoBehaviour
{
    private BaseObstacle parentObstacle;

    private void Awake()
    {
        // Busca el BaseObstacle en el padre
        parentObstacle = GetComponentInParent<BaseObstacle>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<DogController>() == null) return;
        parentObstacle?.OnValidEntryDetected();
    }
}