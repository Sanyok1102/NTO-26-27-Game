using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DesktopConsole : MonoBehaviour
{
    [SerializeField] private Button OpenMiniGameButton;
    [SerializeField] private Button OpenVirusopediaButton;
    [SerializeField] private TMP_Text ConsoleText;
    [SerializeField] private HologramController Hologram;

    void Awake()
    {
        OpenMiniGameButton.onClick.AddListener(OnMiniGameClicked);
        OpenVirusopediaButton.onClick.AddListener(OnVirusopediaClicked);
    }

    private void OnEnable() => G.events.ConsoleMessage += PrintInConsole;
    private void OnDisable() => G.events.ConsoleMessage -= PrintInConsole;

    private void PrintInConsole(string text, bool newLine = true)
    {
        ConsoleText.text += newLine ? $"\n{text}" : text;
    }

    private void OnVirusopediaClicked()
    {
        if (G.IsGameOver) return;

        PrintInConsole("> Virusopedia.Open");
        Hologram.OpenVirusopedia();
    }

    void OnMiniGameClicked()
    {
        if (G.IsGameOver) return;

        PrintInConsole("> Check.Run");
        Hologram.RequestCheck();
        
        G.events.RaiseConsoleMessage("");
        
    }
}