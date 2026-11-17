using System;

public enum Decision { Allow, Delete }

public class Events
{
    public event Action<FileData> FileSelected;
    public event Action<FileData, Decision> FileDecided;
    public event Action<CheckType> CheckRequested;
    public event Action<CheckType, string> CheckCompleted;
    public event Action<string> GameOver;

    public void RaiseFileSelected(FileData f) => FileSelected?.Invoke(f);
    public void RaiseFileDecided(FileData f, Decision d) => FileDecided?.Invoke(f, d);
    public void RaiseCheckRequested(CheckType t) => CheckRequested?.Invoke(t);
    public void RaiseCheckCompleted(CheckType t, string report) => CheckCompleted?.Invoke(t, report);
    public void RaiseGameOver(string reason) => GameOver?.Invoke(reason);
}