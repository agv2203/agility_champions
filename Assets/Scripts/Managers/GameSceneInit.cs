// Ruta: Assets/Scripts/Managers/GameSceneInit.cs
using UnityEngine;

public class GameSceneInit : MonoBehaviour
{
    [Header("Referencias de la escena")]
    [SerializeField] private DogController dogController;
    [SerializeField] private CameraController cameraController;

    [Header("SelectionData")]
    public SelectionData selectionData;

    private void Start()
    {
        if (selectionData.selectedGuide == null ||
            selectionData.selectedDog == null ||
            selectionData.selectedTrack == null)
        {
            Debug.LogWarning("No hay selección válida.");
            return;
        }

        // Instanciar el prefab del guía seleccionado
        if (selectionData.selectedGuide.guidePrefab == null)
        {
            Debug.LogError($"Error: El guía {selectionData.selectedGuide.guideName} no tiene un prefab asignado.");
            return;
        }

        GameObject guideGO = Instantiate(
            selectionData.selectedGuide.guidePrefab,
            new Vector3(-6, -10, 0),
            Quaternion.identity
        );
        SetLayerRecursively(guideGO, LayerMask.NameToLayer("Guide"));

        GuideController guide = guideGO.GetComponent<GuideController>();
        guide.Initialize(selectionData.selectedGuide);

        // Instanciar el prefab del perro seleccionado
        if (selectionData.selectedDog.dogPrefab == null)
        {
            Debug.LogError($"Error: El perro {selectionData.selectedDog.dogName} no tiene un prefab asignado.");
            return;
        }

        GameObject dogGO = Instantiate(
            selectionData.selectedDog.dogPrefab,
            new Vector3(-5, -10, 0),
            Quaternion.identity
        );
        SetLayerRecursively(dogGO, LayerMask.NameToLayer("Dog"));

        DogController dog = dogGO.GetComponent<DogController>();
        dog.Initialize(selectionData.selectedDog, guide);

        // Conectar el perro al ObstacleDirector
        ObstacleDirector[] obstacleDirectors = FindObjectsByType<ObstacleDirector>(FindObjectsSortMode.None);
        if (obstacleDirectors.Length > 0)
            obstacleDirectors[0].SetDog(dog);
        else
            Debug.LogWarning("No se encontró ObstacleDirector en la escena. El perro no estará conectado al director de circuitos.");

        // Apuntar cámara al guía instanciado
        cameraController.SetTarget(guideGO.transform);

        CircuitManager.Instance.StartCircuit(selectionData.selectedTrack.obstacleCount);
        ScoreManager.Instance.ResetData();
        ScoreManager.Instance.StartTimer();
        GameManager.Instance.StartGame();

        Debug.Log($"Partida iniciada — Guía: {selectionData.selectedGuide.guideName} " +
                  $"| Perro: {selectionData.selectedDog.dogName} " +
                  $"| Pista: {selectionData.selectedTrack.trackName}");
    }

    private void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            SetLayerRecursively(child.gameObject, layer);
    }
}