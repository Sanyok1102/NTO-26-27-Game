using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DesktopConsole : MonoBehaviour
{
    [SerializeField] private Button OpenMiniGameButton;
    [SerializeField] private Button OpenVirusopediaButton;
    [SerializeField] private TMP_Text ConsoleText;
    [SerializeField] private VirusopediaWindow VirusopediaWindow;
    [SerializeField] private GameObject VirusopediaHoloWindow;
    [SerializeField] private GameObject MinigameWindow;
    
    private FileData current;
    
    void Awake()
    {
        OpenMiniGameButton.onClick.AddListener(OnMiniGameClicked);
        OpenVirusopediaButton.onClick.AddListener(OnVirusopediaClicked);
        
        VirusopediaHoloWindow.SetActive(false);
        MinigameWindow.SetActive(false);
    }
    
    private void OnEnable()
    {
        G.events.ConsoleMessage += PrintInConsole;
        G.events.FileArrived += UpdateCurrentFile;
        G.events.FileDecided += ClearCurrentFile;
    }

    private void OnDisable()
    {
        G.events.ConsoleMessage -= PrintInConsole;
        G.events.FileArrived -= UpdateCurrentFile;
        G.events.FileDecided -= ClearCurrentFile;
    }

    private void PrintInConsole(string text, bool newLine = true)
    {
        ConsoleText.text += newLine ? $"\n{text}" : text;
    }
    
    private void OnVirusopediaClicked()
    {
        if (G.IsGameOver) return;
        PrintInConsole("> Virusopedia.Open");

        G.events.RaiseHoloWindowToggle(true);
        VirusopediaHoloWindow.SetActive(true);
        VirusopediaWindow.Open();
    }
    
    void OnMiniGameClicked()
    {
        if (G.IsGameOver) return;
        
        if (current == null)
        {
            PrintInConsole("> Unable to launch check: current file is [NULL]");
            return;
        }
        G.events.RaiseMiniGameRequested(current);
        //MinigameWindow.SetActive(true);
    }
    
    void UpdateCurrentFile(FileData file)
    {
        current = file;
    }
    
    void ClearCurrentFile(FileData file, Decision decision)
    {
        current = null;
    }
}
