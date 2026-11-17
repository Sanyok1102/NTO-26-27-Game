using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FileDataDisplayer : MonoBehaviour
{
    [SerializeField] private TMP_Text fileName;
    [SerializeField] private TMP_Text filePath;
    [SerializeField] private TMP_Text fileSize;
    [SerializeField] private TMP_Text lastChanged;
    [SerializeField] private TMP_Text attributes;
    [SerializeField] private TMP_Text report;
    [SerializeField] private Image sprite;

    private void OnEnable()
    {
        G.events.FileSelected += Show;
        G.events.CheckCompleted += AppendReport;
        G.events.FileDecided += Clear;
    }

    private void OnDisable()
    {
        G.events.FileSelected -= Show;
        G.events.CheckCompleted -= AppendReport;
        G.events.FileDecided -= Clear;
    }

    private void Show(FileData d)
    {
        fileName.text = d.fileName;
        filePath.text = d.filePath;
        fileSize.text = d.SizeText;
        lastChanged.text = d.lastModified;
        attributes.text = d.fileAttribute.ToString();
        report.text = "";
        sprite.sprite = d.fullSprite;
        sprite.enabled = true;
    }

    private void AppendReport(CheckType type, string text)
    {
        report.text += $"<b>{type}</b>\n{text}\n\n";
    }

    private void Clear(FileData d, Decision decision)
    {
        fileName.text = filePath.text = fileSize.text = lastChanged.text = attributes.text = report.text = "";
        sprite.enabled = false;
    }
}