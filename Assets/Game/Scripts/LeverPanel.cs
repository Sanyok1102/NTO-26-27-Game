using UnityEngine;

public class LeverPanel : MonoBehaviour
{
    [SerializeField] private Lever allowLever;
    [SerializeField] private Lever deleteLever;

    private FileData current;

    private void Awake()
    {
        allowLever.Clicked += OnAllowClicked;
        deleteLever.Clicked += OnDeleteClicked;
        SetArmed(false);
    }

    private void OnDestroy()
    {
        allowLever.Clicked -= OnAllowClicked;
        deleteLever.Clicked -= OnDeleteClicked;
    }

    private void OnEnable()
    {
        G.events.FileArrived += OnArrived;
        G.events.FileResolved += OnResolved;
        G.events.MiniGameRequested += OnMiniGameRequested;
        G.events.MiniGameFinished += OnMiniGameFinished;
    }

    private void OnDisable()
    {
        G.events.FileArrived -= OnArrived;
        G.events.FileResolved -= OnResolved;
        G.events.MiniGameRequested -= OnMiniGameRequested;
        G.events.MiniGameFinished -= OnMiniGameFinished;
    }

    private void OnAllowClicked() => Decide(Decision.Allow);
    private void OnDeleteClicked() => Decide(Decision.Delete);

    private void OnArrived(FileData file)
    {
        current = file;
        SetArmed(true);
    }

    private void OnMiniGameRequested(FileData file) => SetArmed(false);

    private void OnMiniGameFinished(FileData file, string evidence)
    {
        if (current != null) SetArmed(true);
    }

    private void OnResolved(FileData file, Decision decision)
    {
        current = null;
        SetArmed(false);
    }

    private void Decide(Decision decision)
    {
        if (current == null) return;

        FileData file = current;
        current = null;
        SetArmed(false);
        G.events.RaiseFileDecided(file, decision);
        if (decision == Decision.Allow)
        {
            G.audio.PlaySFX("allow-lever");
        }
        else if (decision == Decision.Delete)
        {
            G.audio.PlaySFX("deny-lever");
        }
    }

    private void SetArmed(bool value)
    {
        allowLever.SetArmed(value);
        deleteLever.SetArmed(value);
    }
}