using UnityEngine;
using UnityEngine.UI;

public class HologramWindow : MonoBehaviour
{
    [SerializeField] private GameObject window;
    [SerializeField] private RectTransform container;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button startButton;

    private FileData current;
    private MiniGame active;

    private bool IsOpen => window.activeSelf;

    private void Awake()
    {
        window.SetActive(false);
        if (closeButton != null) closeButton.onClick.AddListener(Cancel);
        if (startButton != null) startButton.onClick.AddListener(RequestCheck);
    }

    private void OnEnable()
    {
        G.events.FileArrived += OnArrived;
        G.events.FileResolved += OnResolved;
        G.events.GameOver += OnGameOver;
    }

    private void OnDisable()
    {
        G.events.FileArrived -= OnArrived;
        G.events.FileResolved -= OnResolved;
        G.events.GameOver -= OnGameOver;
    }

    private void OnArrived(FileData file) => current = file;

    private void OnResolved(FileData file, Decision decision)
    {
        current = null;
        Close();
    }

    private void OnGameOver(string reason) => Close();

    public void RequestCheck()
    {
        if (current == null || IsOpen || G.IsGameOver) return;

        FileData file = current;

        if (file.checkDone)
        {
            G.events.RaiseLogMessage("Файл уже проверен.");
            return;
        }

        if (file.type.miniGamePrefab == null)
        {
            Finish(file, file.type.noCheckMessage);
            return;
        }

        G.events.RaiseMiniGameRequested(file);
        window.SetActive(true);
        active = Instantiate(file.type.miniGamePrefab, container);
        active.Begin(file, evidence => Finish(file, evidence));
    }

    public void Cancel()
    {
        if (!IsOpen) return;
        FileData file = current;
        Close();
        G.events.RaiseMiniGameFinished(file, null);
    }

    private void Finish(FileData file, string evidence)
    {
        file.checkDone = true;
        file.evidence = evidence;
        Close();
        G.events.RaiseMiniGameFinished(file, evidence);
    }

    private void Close()
    {
        if (active != null) Destroy(active.gameObject);
        active = null;
        window.SetActive(false);
    }
}