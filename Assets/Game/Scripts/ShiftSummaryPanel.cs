using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShiftSummaryPanel : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;

    private void Awake() => panel.SetActive(false);

    private void OnEnable() => G.events.ShiftEnded += Show;
    private void OnDisable() => G.events.ShiftEnded -= Show;

    private void Show(ShiftReport report)
    {
        titleText.text = report.survived ? $"СМЕНА {report.day} ЗАВЕРШЕНА" : "СМЕНА ПРОВАЛЕНА";

        var sb = new StringBuilder();
        if (!report.survived) sb.AppendLine(report.failReason).AppendLine();

        foreach (ReportLine line in report.lines)
        {
            string action = line.decision == Decision.Allow ? "пропущен" : "в карантин";
            string truth = line.wasThreat ? "вирус" : "чистый";
            sb.AppendLine($"{line.number}. {line.fileName} ({truth}) — {action}. {line.outcome}");
        }

        bodyText.text = sb.ToString();
        panel.SetActive(true);
    }

    public void Restart()
    {
        G.IsGameOver = false;
        G.SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}