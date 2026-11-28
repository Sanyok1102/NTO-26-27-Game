using UnityEngine;
using UnityEngine.UI;

public class HologramWindow : MonoBehaviour
{
    private enum Page { None, Virusopedia, MiniGame }

    [Header("Оболочка (необязательно): рамка, затемнение, крестик")]
    [SerializeField] private GameObject shell;
    [SerializeField] private Button[] closeButtons;

    [Header("Страница мини-игры")]
    [SerializeField] private GameObject miniGamePage;
    [SerializeField] private RectTransform miniGameContainer;

    [Header("Страница вирусопедии")]
    [SerializeField] private VirusopediaWindow virusopedia;

    [Header("Временная кнопка запуска проверки (необязательно)")]
    [SerializeField] private Button startButton;

    private Page page = Page.None;
    private FileData current;
    private FileData activeFile;
    private MiniGame active;

    public bool IsOpen => page != Page.None;

    private void Awake()
    {
        foreach (Button button in closeButtons) button.onClick.AddListener(Close);
        if (startButton != null) startButton.onClick.AddListener(RequestCheck);
        HideAll();
    }

    private void OnEnable()
    {
        G.events.FileArrived += OnFileArrived;
        G.events.FileResolved += OnFileResolved;
        G.events.GameOver += OnGameOver;
    }

    private void OnDisable()
    {
        G.events.FileArrived -= OnFileArrived;
        G.events.FileResolved -= OnFileResolved;
        G.events.GameOver -= OnGameOver;
    }

    private void OnFileArrived(FileData file) => current = file;

    private void OnFileResolved(FileData file, Decision decision)
    {
        current = null;
        HideAll();
    }

    private void OnGameOver(string reason) => HideAll();
    
    public void OpenVirusopedia()
    {
        if (!TryOpen(Page.Virusopedia)) return;

        virusopedia.Open();
        G.events.RaiseConsoleMessage("Вирусопедия открыта.");
    }
    
    public void OpenVirusopediaAt(string entryId)
    {
        if (!TryOpen(Page.Virusopedia)) return;

        virusopedia.OpenTo(entryId);
        G.events.RaiseConsoleMessage("Вирусопедия открыта.");
    }

    public void RequestCheck()
    {
        if (G.IsGameOver) return;

        if (IsOpen)
        {
            G.events.RaiseConsoleMessage("Закройте текущее окно голограммы.");
            return;
        }

        if (current == null) return;
        FileData file = current;

        if (file.checkDone)
        {
            G.events.RaiseConsoleMessage("Файл уже проверен.");
            return;
        }

        if (file.type.miniGamePrefab == null)
        {
            Finish(file, file.type.noCheckMessage);
            return;
        }

        G.events.RaiseMiniGameRequested(file);

        page = Page.MiniGame;
        activeFile = file;
        OpenShell();
        miniGamePage.SetActive(true);

        active = Instantiate(file.type.miniGamePrefab, miniGameContainer);
        active.Begin(file, evidence =>
        {
            if (page == Page.MiniGame && activeFile == file) Finish(file, evidence);
        });
    }

    private void Finish(FileData file, string evidence)
    {
        file.checkDone = true;
        file.evidence = evidence;
        HideAll();
        G.events.RaiseMiniGameFinished(file, evidence);
    }
    
    public void Close()
    {
        Page closing = page;
        FileData file = activeFile;
        if (closing == Page.None) return;

        HideAll();

        if (closing == Page.MiniGame)
            G.events.RaiseMiniGameFinished(file, null);
        else
            G.events.RaiseConsoleMessage("Вирусопедия закрыта.");
    }

    // ───── Служебное ─────

    private bool TryOpen(Page target)
    {
        if (G.IsGameOver) return false;

        if (IsOpen)
        {
            G.events.RaiseConsoleMessage("Закройте текущее окно голограммы.");
            return false;
        }

        page = target;
        OpenShell();
        return true;
    }

    private void OpenShell()
    {
        if (shell != null) shell.SetActive(true);
    }

    private void HideAll()
    {
        if (active != null) Destroy(active.gameObject);
        active = null;
        activeFile = null;

        miniGamePage.SetActive(false);
        virusopedia.Close();
        if (shell != null) shell.SetActive(false);

        page = Page.None;
    }
}