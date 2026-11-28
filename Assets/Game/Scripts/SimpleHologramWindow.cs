using UnityEngine;
using UnityEngine.UI;

public class SimpleHologramWindow : MonoBehaviour
{
    [SerializeField] private HologramBeam Beam;
    [SerializeField] private Button CloseButton;
    [SerializeField] private GameObject WindowObject;
    
    [Header("Minigame Settings")]
    [SerializeField] private bool HasMinigame;
    [SerializeField] private GameObject PDFMinigamePrefab;
    [SerializeField] private GameObject DOCMinigamePrefab;
    [SerializeField] private GameObject MinigameWindowRoot;
    private GameObject CurrentMinigameWindow;
    private bool IsActive;
    private bool IsBeamVisible = false;
    
    void Awake()
    {
        CloseButton.onClick.AddListener(() => HideWindow());
        if (HasMinigame) CloseButton.onClick.AddListener(() => DestroyMinigame());
    }
    
    void OnEnable()
    {
        if (HasMinigame) G.events.MiniGameRequested += SpawnMinigame;
        if (!HasMinigame) G.events.HoloWindowToggle += ToggleBeamVisibility;
    }
    
    void OnDisable()
    {
        if (HasMinigame) G.events.MiniGameRequested -= SpawnMinigame;
        if (!HasMinigame) G.events.HoloWindowToggle -= ToggleBeamVisibility;
    }
    
    void ToggleBeamVisibility(bool active)
    {
        IsBeamVisible = !IsBeamVisible;
        IsActive = IsBeamVisible;
        Beam.color = new Color(1, 1, 1, IsBeamVisible ? 1f : 0f);
    }
    
    void SpawnMinigame(FileData file)
    {
        if (file.extension == Extention.DOC || file.extension == Extention.DOCX)
        {
            CurrentMinigameWindow = Instantiate(DOCMinigamePrefab, MinigameWindowRoot.transform);
            CurrentMinigameWindow.TryGetComponent<MiniGame>(out MiniGame miniGame);
            miniGame.IsGameFileVirus = file.IsThreat;
        }
        else if (file.extension == Extention.PDF)
        {
            CurrentMinigameWindow = Instantiate(PDFMinigamePrefab, MinigameWindowRoot.transform);
            MiniGame miniGame = CurrentMinigameWindow.GetComponentInChildren<MiniGame>();
            miniGame.IsGameFileVirus = file.IsThreat;
        }

        ToggleBeamVisibility(IsActive);
        WindowObject.SetActive(true);
    }
    
    void DestroyMinigame()
    {
        Destroy(CurrentMinigameWindow);
    }
    
    void HideWindow()
    {
        WindowObject.SetActive(false);
        ToggleBeamVisibility(IsActive);
    }
}
