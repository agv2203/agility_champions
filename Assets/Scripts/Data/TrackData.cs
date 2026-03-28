// Ruta: Assets/Scripts/Data/TrackData.cs
using UnityEngine;

public enum TrackDifficulty { Novice, Open, Excellent }

[CreateAssetMenu(fileName = "NewTrack", menuName = "AgilityChampions/Track Data")]
public class TrackData : ScriptableObject
{
    [Header("Info")]
    public string trackName;
    public TrackDifficulty difficulty;
    public Sprite previewImage;

    [Header("Config")]
    public int obstacleCount;        // 14-20 obstáculos
    public float standardCourseTime; // Tiempo estándar en segundos (SCT)
    public string sceneName;         // Nombre de la escena Unity a cargar
}