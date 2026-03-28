// Ruta: Assets/Scripts/UI/MainMenuUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("Selector de Guías")]
    [SerializeField] private TMP_Text guideNameText;
    [SerializeField] private Button prevGuideBtn;
    [SerializeField] private Button nextGuideBtn;
    public GuideData[] guides;   // Arrastra los 3 .asset desde el Inspector

    [Header("Selector de Perros")]
    [SerializeField] private TMP_Text dogNameText;
    [SerializeField] private Button prevDogBtn;
    [SerializeField] private Button nextDogBtn;
    public DogData[] dogs;       // Arrastra los 4 .asset desde el Inspector

    [Header("Selector de Pistas")]
    [SerializeField] private TMP_Text trackNameText;
    [SerializeField] private Button prevTrackBtn;
    [SerializeField] private Button nextTrackBtn;
    public TrackData[] tracks;   // Arrastra los 3 .asset desde el Inspector

    [Header("Botón Jugar")]
    [SerializeField] private Button playButton;

    [Header("Referencia al SelectionData")]
    public SelectionData selectionData;  // Arrastra el SelectionData.asset

    // Índices actuales de selección
    private int guideIndex = 0;
    private int dogIndex = 0;
    private int trackIndex = 0;

    private void Start()
    {
        // Conectar botones a sus métodos
        prevGuideBtn.onClick.AddListener(() => ChangeGuide(-1));
        nextGuideBtn.onClick.AddListener(() => ChangeGuide(+1));

        prevDogBtn.onClick.AddListener(() => ChangeDog(-1));
        nextDogBtn.onClick.AddListener(() => ChangeDog(+1));

        prevTrackBtn.onClick.AddListener(() => ChangeTrack(-1));
        nextTrackBtn.onClick.AddListener(() => ChangeTrack(+1));

        playButton.onClick.AddListener(OnPlayPressed);

        // Mostrar la selección inicial
        UpdateAllDisplays();
    }

    // --- Guía ---

    private void ChangeGuide(int direction)
    {
        // Navegación circular: si llegas al final vuelves al principio
        guideIndex = (guideIndex + direction + guides.Length) % guides.Length;
        UpdateGuideDisplay();
    }

    private void UpdateGuideDisplay()
    {
        if (guides.Length == 0) return;
        guideNameText.text = guides[guideIndex].guideName;
    }

    // --- Perro ---

    private void ChangeDog(int direction)
    {
        dogIndex = (dogIndex + direction + dogs.Length) % dogs.Length;
        UpdateDogDisplay();
    }

    private void UpdateDogDisplay()
    {
        if (dogs.Length == 0) return;
        dogNameText.text = dogs[dogIndex].dogName;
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

    // --- Actualizar todo a la vez ---

    private void UpdateAllDisplays()
    {
        UpdateGuideDisplay();
        UpdateDogDisplay();
        UpdateTrackDisplay();
    }

    // --- Botón Jugar ---

    private void OnPlayPressed()
    {
        // Guardar la selección en el ScriptableObject compartido
        selectionData.selectedGuide = guides[guideIndex];
        selectionData.selectedDog = dogs[dogIndex];
        selectionData.selectedTrack = tracks[trackIndex];

        // Cargar la escena de la pista seleccionada
        SceneLoader.Instance.LoadSelectedTrack();
    }
}