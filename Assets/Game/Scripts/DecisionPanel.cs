using UnityEngine;
using UnityEngine.UI;

public class DecisionPanel : MonoBehaviour
{
    [SerializeField] private Button allowButton;
    [SerializeField] private Button deleteButton;

    private FileData current;

    private void Awake()
    {
        allowButton.onClick.AddListener(() => Decide(Decision.Allow));
        deleteButton.onClick.AddListener(() => Decide(Decision.Delete));
        SetInteractable(false);
    }

    private void OnEnable() => G.events.FileSelected += OnSelected;
    private void OnDisable() => G.events.FileSelected -= OnSelected;

    private void OnSelected(FileData file)
    {
        current = file;
        SetInteractable(true);
    }

    private void Decide(Decision decision)
    {
        if (current == null) return;
        FileData file = current;
        current = null;
        SetInteractable(false);
        G.audio.PlaySFX("clk");
        G.events.RaiseFileDecided(file, decision);
    }

    private void SetInteractable(bool value)
    {
        allowButton.interactable = value;
        deleteButton.interactable = value;
    }
}