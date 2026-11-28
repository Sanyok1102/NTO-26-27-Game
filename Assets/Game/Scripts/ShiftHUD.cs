using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShiftHud : MonoBehaviour
{
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private Slider infectionBar;
    [SerializeField] private TMP_Text infectionLabel;
    [SerializeField] private Slider discomfortBar;
    [SerializeField] private TMP_Text discomfortLabel;

    private void OnEnable()
    {
        G.events.ShiftStarted += OnShiftStarted;
        G.events.ShiftProgress += OnProgress;
        G.events.InfectionChanged += SetInfection;
        G.events.DiscomfortChanged += SetDiscomfort;
    }

    private void OnDisable()
    {
        G.events.ShiftStarted -= OnShiftStarted;
        G.events.ShiftProgress -= OnProgress;
        G.events.InfectionChanged -= SetInfection;
        G.events.DiscomfortChanged -= SetDiscomfort;
    }

    private void OnShiftStarted(int day, int total)
    {
        dayText.text = $"СМЕНА {day}";
        progressText.text = $"0 / {total}";
        SetInfection(0f);
        SetDiscomfort(0f);
    }

    private void OnProgress(int done, int total) => progressText.text = $"{done} / {total}";

    private void SetInfection(float value)
    {
        infectionBar.SetSmooth(value);
        infectionLabel.text = $"ЗАРАЖЕНИЕ {Mathf.RoundToInt(value * 100f)}%";
    }

    private void SetDiscomfort(float value)
    {
        discomfortBar.SetSmooth(value);
        discomfortLabel.text = $"НЕУДОБСТВО {Mathf.RoundToInt(value * 100f)}%";
    }
}