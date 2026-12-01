using UnityEngine;

public static class G
{
    public static AudioController audio;
    public static Feel feel;
    public static Events events;
    public static BackgroundMusic bgmusic;

    public static bool IsPaused { get; private set; }
    public static bool IsGameOver;
    public static float TimeScale { get; private set; } = 1f;

    public static void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : TimeScale;
    }
    
    public static void SetTimeScale(float value)
    {
        TimeScale = value;
        if (!IsPaused) Time.timeScale = value;
    }
}