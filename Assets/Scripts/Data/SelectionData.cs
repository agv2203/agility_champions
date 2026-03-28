// Ruta: Assets/Scripts/Data/SelectionData.cs
using UnityEngine;

// Este SO actúa como "memoria" entre escenas sin usar PlayerPrefs
[CreateAssetMenu(fileName = "SelectionData", menuName = "AgilityChampions/Selection Data")]
public class SelectionData : ScriptableObject
{
    public DogData selectedDog;
    public GuideData selectedGuide;
    public TrackData selectedTrack;

    public void Reset()
    {
        selectedDog = null;
        selectedGuide = null;
        selectedTrack = null;
    }
}