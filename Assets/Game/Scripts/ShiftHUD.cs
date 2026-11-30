using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShiftHud : MonoBehaviour
{
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private GameObject[] infectionBarLamps;
    [SerializeField] private GameObject[] discomfortBarLamps;
    [SerializeField] private int discomfortDamage;
    [SerializeField] private int infectionDamage;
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
        progressText.text = $"0 / {total}";
        infectionBarLamps[0].SetActive(false);
        infectionBarLamps[1].SetActive(false);
        infectionBarLamps[2].SetActive(false);
        infectionBarLamps[3].SetActive(false);
        infectionBarLamps[4].SetActive(false);
        discomfortBarLamps[0].SetActive(false);
        discomfortBarLamps[1].SetActive(false);
        discomfortBarLamps[2].SetActive(false);
        discomfortBarLamps[3].SetActive(false);
        discomfortBarLamps[4].SetActive(false);
        infectionDamage = -1;
        discomfortDamage = -1;
    }

    private void OnProgress(int done, int total) => progressText.text = $"{done} / {total}";

    private void SetInfection(int value)
    {
        infectionDamage += value;
        infectionBarLamps[infectionDamage].SetActive(true);
    }

    private void SetDiscomfort(int value)
    {
        discomfortDamage += 1;
        discomfortBarLamps[discomfortDamage].SetActive(true);
    }
}