using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FileInfoPanel : MonoBehaviour
{
    [SerializeField] private GameObject content;
    [SerializeField] private TMP_Text fileName;
    [SerializeField] private TMP_Text typeText;
    [SerializeField] private TMP_Text size;
    [SerializeField] private TMP_Text source;
    [SerializeField] private TMP_Text protocol;
    [SerializeField] private TMP_Text path;
    [SerializeField] private TMP_Text modified;
    [SerializeField] private TMP_Text priority;
    [SerializeField] private TMP_Text note;
    [SerializeField] private TMP_Text evidence;
    [SerializeField] private Image icon;

    private void Awake() => content.SetActive(false);

    private void OnEnable()
    {
        G.events.FileArrived += Show;
        G.events.MiniGameFinished += OnMiniGameFinished;
        G.events.FileResolved += OnResolved;
    }

    private void OnDisable()
    {
        G.events.FileArrived -= Show;
        G.events.MiniGameFinished -= OnMiniGameFinished;
        G.events.FileResolved -= OnResolved;
    }

    private void Show(FileData f)
    {
        content.SetActive(true);

        fileName.text = f.fileName;
        typeText.text = $"{f.type.displayName} (.{f.extension})";
        size.text = f.SizeText;
        source.text = f.source;
        protocol.text = f.ProtocolText;
        path.text = f.path;
        modified.text = f.lastModified;
        priority.text = f.priority == 3 ? "важный" : f.priority == 2 ? "рабочий" : "обычный";
        note.text = string.IsNullOrEmpty(f.senderNote) ? "" : $"Письмо отправителя:\n{f.senderNote}";
        evidence.text = "Проверка не проводилась.";
        icon.sprite = f.type.sprite;
    }

    private void OnMiniGameFinished(FileData f, string result)
    {
        if (result == null) return;
        evidence.text = $"Результат проверки:\n{result}";
    }

    private void OnResolved(FileData f, Decision d) => content.SetActive(false);
}