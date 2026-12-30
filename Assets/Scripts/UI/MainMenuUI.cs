// Ruta: Assets/Scripts/UI/MainMenuUI.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

public class MainMenuUI : MonoBehaviour
{
    [Header("Selector de Guías")]
    [SerializeField] private TMP_Text guideNameText;
    [SerializeField] private TMP_Text guideStatsText;
    [SerializeField] private Image guideImage;
    [SerializeField] private Button prevGuideBtn;
    [SerializeField] private Button nextGuideBtn;
    public GuideData[] guides;

    [Header("Selector de Perros")]
    [SerializeField] private TMP_Text dogNameText;
    [SerializeField] private TMP_Text dogStatsText;
    [SerializeField] private Image dogImage;
    [SerializeField] private Button prevDogBtn;
    [SerializeField] private Button nextDogBtn;
    public DogData[] dogs;

    [Header("Selector de Pistas")]
    [SerializeField] private TMP_Text trackNameText;
    [SerializeField] private Button prevTrackBtn;
    [SerializeField] private Button nextTrackBtn;
    public TrackData[] tracks;

    [Header("Botón Jugar")]
    [SerializeField] private Button playButton;

    [Header("Referencia al SelectionData")]
    public SelectionData selectionData;

    [Header("Transición de botones")]
    [SerializeField] private float transitionDuration = 0.2f;

    private int guideIndex = 0;
    private int dogIndex = 0;
    private int trackIndex = 0;

    private void Start()
    {
        // Configurar transiciones de botones suaves
        ConfigureButtonTransitions();

        prevGuideBtn.onClick.AddListener(() => ChangeGuide(-1));
        nextGuideBtn.onClick.AddListener(() => ChangeGuide(+1));
        prevDogBtn.onClick.AddListener(() => ChangeDog(-1));
        nextDogBtn.onClick.AddListener(() => ChangeDog(+1));
        prevTrackBtn.onClick.AddListener(() => ChangeTrack(-1));
        nextTrackBtn.onClick.AddListener(() => ChangeTrack(+1));
        playButton.onClick.AddListener(OnPlayPressed);

        UpdateAllDisplays();
    }

    private void ConfigureButtonTransitions()
    {
        // Configurar colores personalizados para el botón Play
        if (playButton != null)
        {
            ApplyButtonColors(playButton);
            AddPointerScaling(playButton, 1.1f, 0.9f);
        }

        // Configurar botones de navegación con mismos colores
        foreach (var btn in new[] { prevGuideBtn, nextGuideBtn, prevDogBtn, nextDogBtn, prevTrackBtn, nextTrackBtn })
        {
            if (btn != null)
            {
                ApplyButtonColors(btn);
                AddPointerScaling(btn, 1.1f, 0.9f);
            }
        }
    }

    private void ApplyButtonColors(Selectable selectable)
    {
        // La propiedad correcta de Selectable es "colors" (de tipo ColorBlock)
        ColorBlock cb = selectable.colors;

        // Colores manteniendo la paleta del juego: azul oscuro, gris highlighted, azul más oscuro pressed
        cb.normalColor = new Color32(35, 80, 121, 255);       // Azul oscuro (0.149, 0.317, 0.494)
        cb.highlightedColor = new Color32(240, 240, 240, 255); // Blanco grisáceo
        cb.pressedColor = new Color32(20, 60, 100, 255);      // Azul más oscuro
        cb.disabledColor = new Color32(100, 100, 100, 128);   // Gris con 50% alpha
        cb.fadeDuration = transitionDuration;
        cb.colorMultiplier = 1f;
        selectable.colors = cb;
        selectable.transition = Selectable.Transition.ColorTint;
    }

    private void AddPointerScaling(Button button, float hoverScale, float pressedScale)
    {
        // Componente que añade efecto de escala suave en hover y press
        var scaling = button.gameObject.AddComponent<ButtonScalingEffect>();
        scaling.Setup(hoverScale, pressedScale);
    }

    // --- Guía ---

    private void ChangeGuide(int direction)
    {
        if (guides == null || guides.Length == 0) return;
        guideIndex = (guideIndex + direction + guides.Length) % guides.Length;
        UpdateGuideDisplay();
    }

    private void UpdateGuideDisplay()
    {
        if (guides.Length == 0) return;
        var guide = guides[guideIndex];

        guideNameText.text = guide.guideName;

        if (guideStatsText != null)
            guideStatsText.text = $"Velocidad: {guide.moveSpeed}\n" +
                              $"Radio: {guide.influenceRadius}\n" +
                              $"Giro: {guide.turnSpeed}";

        if (guideImage != null && guide.guideSprite != null)
            guideImage.sprite = guide.guideSprite;
    }

    // --- Perro ---

    private void ChangeDog(int direction)
    {
        if (dogs == null || dogs.Length == 0) return;
        dogIndex = (dogIndex + direction + dogs.Length) % dogs.Length;
        UpdateDogDisplay();
    }

    private void UpdateDogDisplay()
    {
        if (dogs.Length == 0) return;
        var dog = dogs[dogIndex];

        dogNameText.text = dog.dogName;

        if (dogStatsText != null)
            dogStatsText.text = $"Velocidad: {dog.speed}\n" +
                                $"Precisión: {dog.precision}\n" +
                                $"Agilidad: {dog.agility}\n" +
                                $"Inteligencia: {dog.intelligence}";

        if (dogImage != null && dog.dogSprite != null)
            dogImage.sprite = dog.dogSprite;
    }

    // --- Pista ---

    private void ChangeTrack(int direction)
    {
        trackIndex = (trackIndex + direction + tracks.Length) % tracks.Length;
        UpdateTrackDisplay();
    }

    private void UpdateTrackDisplay()
    {
        if (tracks.Length == 0) return;
        trackNameText.text = $"{tracks[trackIndex].trackName}  |  {tracks[trackIndex].difficulty}";
    }

    // --- Actualizar todo ---

    private void UpdateAllDisplays()
    {
        UpdateGuideDisplay();
        UpdateDogDisplay();
        UpdateTrackDisplay();
    }

    // --- Botón Jugar ---

    private void OnPlayPressed()
    {
        selectionData.selectedGuide = guides[guideIndex];
        selectionData.selectedDog = dogs[dogIndex];
        selectionData.selectedTrack = tracks[trackIndex];
        SceneLoader.Instance.LoadSelectedTrack();
    }
}

// Componente auxiliar para efecto de escala en botones
public class ButtonScalingEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Configuración de escala")]
    [SerializeField] private float hoverScale = 1.1f;
    [SerializeField] private float pressedScale = 0.9f;
    [SerializeField] private float transitionSpeed = 0.15f;

    private Vector3 originalScale;
    private bool isPressed = false;

    public void Setup(float hoverScale, float pressedScale)
    {
        this.hoverScale = hoverScale;
        this.pressedScale = pressedScale;
    }

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isPressed)
            StartCoroutine(ScaleTo(originalScale * hoverScale, transitionSpeed));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isPressed)
            StartCoroutine(ScaleTo(originalScale, transitionSpeed));
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        StartCoroutine(ScaleTo(originalScale * pressedScale, transitionSpeed));
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        StartCoroutine(ScaleTo(originalScale, transitionSpeed));
    }

    private IEnumerator ScaleTo(Vector3 targetScale, float duration)
    {
        Vector3 startScale = transform.localScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }

        transform.localScale = targetScale;
    }
}