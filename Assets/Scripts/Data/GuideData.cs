// Ruta: Assets/Scripts/Data/GuideData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewGuide", menuName = "AgilityChampions/Guide Data")]
public class GuideData : ScriptableObject
{
    [Header("Info")]
    public string guideName;
    public Sprite guideSprite;

    [Header("Prefab")]
    public GameObject guidePrefab; // Arrastra el Prefab desde el Inspector

    [Header("Stats")]
    [Range(1f, 10f)] public float moveSpeed = 4f;        // Velocidad del guía
    [Range(1f, 6f)] public float influenceRadius = 3f;  // Área de influencia sobre el perro
    [Range(1f, 10f)] public float turnSpeed = 8f;        // Velocidad de giro
}