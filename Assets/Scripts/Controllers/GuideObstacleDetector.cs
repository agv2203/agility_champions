// Ruta: Assets/Scripts/Controllers/GuideObstacleDetector.cs
using UnityEngine;

// Añade este script al GameObject Guide
public class GuideObstacleDetector : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Ignorar triggers de EntryTrigger y Labels
        if (other.GetComponent<EntryTrigger>() != null) return;
        if (other.GetComponent<BaseObstacle>() == null) return;

        Debug.Log("Guía tocó un obstáculo — ELIMINADO.");
        ScoreManager.Instance.EliminateForWrongOrder();
        AudioManager.Instance?.PlayFault();
    }
}