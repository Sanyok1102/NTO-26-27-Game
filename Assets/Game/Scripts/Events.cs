using System;

public enum Decision { Allow, Delete }

public class Events
{
    public event Action<FileData> FileStarted;
    public event Action<FileData> FileArrived;
    public event Action<FileData, Decision> FileDecided;
    public event Action<FileData, Decision> FileResolved;

    public event Action<FileData> MiniGameRequested;
    public event Action<FileData, string> MiniGameFinished;

    public event Action<int, int> ShiftStarted;
    public event Action<int, int> ShiftProgress;
    public event Action<float> InfectionChanged;
    public event Action<float> DiscomfortChanged;
    public event Action<ShiftReport> ShiftEnded;
    public event Action<string> GameOver;
    public event Action<string> LogMessage;
    public event Action<string, bool> ConsoleMessage;
    public event Action<bool> HoloWindowToggle;

    public void RaiseFileStarted(FileData f) => FileStarted?.Invoke(f);
    public void RaiseFileArrived(FileData f) => FileArrived?.Invoke(f);
    public void RaiseFileDecided(FileData f, Decision d) => FileDecided?.Invoke(f, d);
    public void RaiseFileResolved(FileData f, Decision d) => FileResolved?.Invoke(f, d);
    public void RaiseMiniGameRequested(FileData f) => MiniGameRequested?.Invoke(f);
    public void RaiseMiniGameFinished(FileData f, string evidence) => MiniGameFinished?.Invoke(f, evidence);
    public void RaiseShiftStarted(int day, int total) => ShiftStarted?.Invoke(day, total);
    public void RaiseShiftProgress(int done, int total) => ShiftProgress?.Invoke(done, total);
    public void RaiseInfectionChanged(float v) => InfectionChanged?.Invoke(v);
    public void RaiseDiscomfortChanged(float v) => DiscomfortChanged?.Invoke(v);
    public void RaiseShiftEnded(ShiftReport r) => ShiftEnded?.Invoke(r);
    public void RaiseGameOver(string reason) => GameOver?.Invoke(reason);
    public void RaiseLogMessage(string text, bool newline = true) => ConsoleMessage?.Invoke(text, newline);
    public void RaiseConsoleMessage(string text, bool newline = true) => ConsoleMessage?.Invoke(text,  newline);
    public void RaiseHoloWindowToggle(bool value) => HoloWindowToggle?.Invoke(value);
}