using System;
using UnityEngine;
using UnityEngine.UI;

public class HologramController : MonoBehaviour
{
    [Serializable]
    private class MiniGameEntry
    {
        public Extention[] extensions;
        public GameObject prefab;
    }

    private enum Page { None, Virusopedia, MiniGame }

    [Header("Окно вирусопедии")]
    [SerializeField] private GameObject virusopediaWindow;
    [SerializeField] private Button virusopediaCloseButton;
    [SerializeField] private VirusopediaWindow virusopedia;

    [Header("Окно мини-игры")]
    [SerializeField] private GameObject miniGameWindow;
    [SerializeField] private Button miniGameCloseButton;
    [SerializeField] private Transform miniGameRoot;
    [SerializeField] private MiniGameEntry[] miniGames;

    private Page page = Page.None;
    private FileData current;
    private FileData activeFile;
    private GameObject activeInstance;
    private MiniGame activeGame;

    public bool IsOpen => page != Page.None;

    private void Awake()
    {
        virusopediaCloseButton.onClick.AddListener(Close);
        miniGameCloseButton.onClick.AddListener(Close);
        HideAll();
    }

    private void OnEnable()
    {
        G.events.FileArrived += OnFileArrived;
        G.events.FileDecided += OnFileDecided;
        G.events.GameOver += OnGameOver;
    }

    private void OnDisable()
    {
        G.events.FileArrived -= OnFileArrived;
        G.events.FileDecided -= OnFileDecided;
        G.events.GameOver -= OnGameOver;
    }

    private void OnFileArrived(FileData file) => current = file;

    private void OnFileDecided(FileData file, Decision decision)
    {
        current = null;
        HideAll();
    }

    private void OnGameOver(string reason) => HideAll();

    public void OpenVirusopedia()
    {
        if (!TryOpen(Page.Virusopedia)) 
        {
            G.audio.PlaySFX("sfx-click");
            return;
        }

        virusopediaWindow.SetActive(true);
        virusopedia.Open();
    }

    public void OpenVirusopediaAt(string entryId)
    {
        if (!TryOpen(Page.Virusopedia)) return;

        virusopediaWindow.SetActive(true);
        virusopedia.OpenTo(entryId);
    }

    public void RequestCheck()
    {
        if (G.IsGameOver) return;

        if (IsOpen)
        {
            G.events.RaiseConsoleMessage("Hologram is busy: close the current window");
            G.audio.PlaySFX("sfx-click");
            return;
        }

        if (current == null)
        {
            G.events.RaiseConsoleMessage("> Unable to launch check: current file is [NULL]");
            G.audio.PlaySFX("sfx-click");
            return;
        }

        FileData file = current;

        if (file.checkDone)
        {
            G.events.RaiseConsoleMessage($"Check already completed: {file.fileName}");
            G.audio.PlaySFX("sfx-click");
            return;
        }

        GameObject prefab = FindPrefab(file.extension);
        if (prefab == null)
        {
            CompleteCheck(file, "Для этого формата проверка не предусмотрена.");
            G.audio.PlaySFX("sfx-click");
            return;
        }
        
        page = Page.MiniGame;
        activeFile = file;
        miniGameWindow.SetActive(true);

        activeInstance = Instantiate(prefab, miniGameRoot);
        activeGame = activeInstance.GetComponentInChildren<MiniGame>(true);

        if (activeGame == null)
        {
            Debug.LogError($"В префабе мини-игры для {file.extension} нет компонента MiniGame");
            HideAll();
            return;
        }

        activeGame.Begin(file);
        G.events.RaiseConsoleMessage($"Check started: {file.fileName}");
        G.events.RaiseMiniGameRequested(file);
        G.audio.PlaySFX("minigame-open");
    }

    public void Close()
    {
        if (page == Page.MiniGame)
        {
            FileData file = activeFile;
            string evidence = activeGame != null ? activeGame.GetEvidence() : "";

            HideAll();
            CompleteCheck(file, evidence);
        }
        else if (page == Page.Virusopedia)
        {
            HideAll();
        }
    }

    private void CompleteCheck(FileData file, string evidence)
    {
        file.checkDone = true;
        file.evidence = evidence;

        G.events.RaiseConsoleMessage("Check complete. Report saved to dossier.");
        G.events.RaiseMiniGameFinished(file, evidence);
    }

    private bool TryOpen(Page target)
    {
        if (G.IsGameOver) return false;

        if (IsOpen)
        {
            G.events.RaiseConsoleMessage("Hologram is busy: close the current window");
            return false;
        }

        page = target;
        return true;
    }

    private GameObject FindPrefab(Extention extension)
    {
        foreach (MiniGameEntry entry in miniGames)
        {
            foreach (Extention e in entry.extensions)
            {
                if (e == extension) return entry.prefab;
            }
        }

        return null;
    }

    private void HideAll()
    {
        if (activeInstance != null) Destroy(activeInstance);
        activeInstance = null;
        activeGame = null;
        activeFile = null;

        miniGameWindow.SetActive(false);
        virusopedia.Close();
        virusopediaWindow.SetActive(false);

        page = Page.None;
    }
}