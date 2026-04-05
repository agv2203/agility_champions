// Ruta: Assets/Scripts/Data/DogData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewDog", menuName = "AgilityChampions/Dog Data")]
public class DogData : ScriptableObject
{
    [Header("Prefab")]
    public GameObject dogPrefab;

    [Header("Info")]
    public string dogName;
    public string breed;          // Raza (Border Collie, Labrador, etc.)
    public Sprite dogSprite;

    [Header("Stats")]
    [Range(1f, 10f)] public float speed = 5f;           // Velocidad de carrera
    [Range(1f, 5f)] public float followRadius = 2.5f;  // Radio de seguimiento al guía
    [Range(0f, 1f)] public float precision = 0.8f;     // Precisión en obstáculos (0-1)
    [Range(1f, 10f)] public float agility = 6f;         // Rapidez de giro
    [Range(1, 20)] public int intelligence = 10;      // 1=muy torpe, 20=muy listo
}