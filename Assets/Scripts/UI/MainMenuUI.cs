// Ruta: Assets/Scripts/UI/MainMenuUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("Selector de Guías")]
    [SerializeField] private TMP_Text guideNameText;
    [SerializeField] private TMP_Text guideStatsText;  // nuevo
    [SerializeField] private Image guideImage;      // nuevo
    [SerializeField] private Button prevGuideBtn;
    [SerializeField] private Button nextGuideBtn;
    public GuideData[] guides;

    [Header("Selector de Perros")]
    [SerializeField] private TMP_Text dogNameText;
    [SerializeField] private TMP_Text dogStatsText;    // nuevo
    [SerializeField] private Image dogImage;        // nuevo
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

    private int guideIndex = 0;
    private int dogIndex = 0;
    private int trackIndex = 0;

    private void Start()
    {
        prevGuideBtn.onClick.AddListener(() => ChangeGuide(-1));
        nextGuideBtn.onClick.AddListener(() => ChangeGuide(+1));
        prevDogBtn.onClick.AddListener(() => ChangeDog(-1));
        nextDogBtn.onClick.AddListener(() => ChangeDog(+1));
        prevTrackBtn.onClick.AddListener(() => ChangeTrack(-1));
        nextTrackBtn.onClick.AddListener(() => ChangeTrack(+1));
        playButton.onClick.AddListener(OnPlayPressed);

        UpdateAllDisplays();
    }

    // --- Guía ---

    private void ChangeGuide(int direction)
    {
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