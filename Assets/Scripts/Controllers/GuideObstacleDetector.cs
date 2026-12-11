// Ruta: Assets/Scripts/Controllers/GuideObstacleDetector.cs
using UnityEngine;

public class GuideObstacleDetector : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<BaseObstacle>() == null) return;

        Debug.Log("Guía chocó con un obstáculo — ELIMINADO.");
        ScoreManager.Instance.EliminateForWrongOrder();
        AudioManager.Instance?.PlayFault();
    }
}