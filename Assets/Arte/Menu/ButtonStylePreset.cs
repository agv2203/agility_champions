using UnityEngine;

[CreateAssetMenu(fileName = "NewButtonStyle", menuName = "AgilityChampions/Button Style Preset")]
public class ButtonStylePreset : ScriptableObject
{
    [Header("Colores de transición")]
    public Color normalColor = new Color32(35, 80, 121, 255);       // Azul oscuro principal
    public Color highlightedColor = new Color32(240, 240, 240, 255); // Blanco grisáceo
    public Color pressedColor = new Color32(20, 60, 100, 255);      // Azul oscuro pressed
    public Color disabledColor = new Color32(100, 100, 100, 128);   // Gris 50% alpha

    [Header("Configuración de transición")]
    [Range(0.1f, 0.5f)] public float fadeDuration = 0.2f;
    [Range(0.1f, 0.5f)] public float scaleTransitionSpeed = 0.15f;

    [Header("Escala de efectos")]
    public float hoverScale = 1.1f;
    public float pressedScale = 0.9f;

    [Header("Tipografía")]
    public int normalFontSize = 40;
    public int highlightedFontSize = 42;
    public Color textColor = Color.white;
    public Color highlightedTextColor = new Color32(255, 200, 150, 255);
}