// Ruta: Assets/Scripts/Managers/GameSceneInit.cs
using UnityEngine;

public class GameSceneInit : MonoBehaviour
{
    [Header("Referencias de la escena")]
    [SerializeField] private GuideController guideController;
    [SerializeField] private DogController dogController;
    [SerializeField] private CameraController cameraController;

    [Header("SelectionData")]
    public SelectionData selectionData; // Arrastra el SelectionData.asset

    private void Start()
    {
        // Verificar que hay selección válida
        if (selectionData.selectedGuide == null ||
            selectionData.selectedDog == null ||
            selectionData.selectedTrack == null)
        {
            Debug.LogWarning("No hay selección válida. Cargando datos por defecto.");
            return;
        }

        // Inicializar guía con sus datos
        guideController.Initialize(selectionData.selectedGuide);

        // Inicializar perro con sus datos y referencia al guía
        dogController.Initialize(selectionData.selectedDog, guideController);

        // Apuntar la cámara al guía
        cameraController.SetTarget(guideController.transform);

        // Inicializar el circuito con el número de obstáculos de la pista
        CircuitManager.Instance.StartCircuit(selectionData.selectedTrack.obstacleCount);

        // Inicializar el cronómetro
        ScoreManager.Instance.ResetData();
        ScoreManager.Instance.StartTimer();

        // Activar el juego
        GameManager.Instance.StartGame();

        Debug.Log($"Partida iniciada — Guía: {selectionData.selectedGuide.guideName} " +
                  $"| Perro: {selectionData.selectedDog.dogName} " +
                  $"| Pista: {selectionData.selectedTrack.trackName}");
    }
}