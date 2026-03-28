// Ruta: Assets/Scripts/Controllers/CameraController.cs
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Objetivo a seguir")]
    [SerializeField] private Transform target; // Arrastra el GameObject del guía

    [Header("Configuración")]
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private float zOffset = -10f; // Z fija para cámara 2D

    [Header("Límites de la pista (opcional)")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private float minX, maxX, minY, maxY;

    private void LateUpdate() // LateUpdate: siempre después de que el guía se haya movido
    {
        if (target == null) return;

        Vector3 desired = new Vector3(target.position.x, target.position.y, zOffset);

        if (useBounds)
        {
            desired.x = Mathf.Clamp(desired.x, minX, maxX);
            desired.y = Mathf.Clamp(desired.y, minY, maxY);
        }

        transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);
    }

    public void SetTarget(Transform newTarget) => target = newTarget;
}