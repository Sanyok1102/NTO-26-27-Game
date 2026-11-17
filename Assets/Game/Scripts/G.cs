using UnityEngine;

public static class G 
{
    public static AudioController audio;
    public static Events events;
    public static ProgressbarController progressbarcontrol;
    public static Feel feel;

    public static bool IsPaused => Time.timeScale == 0;
    private static float _currentTimeScale = 1f;

    public static float currentTimeScale
    {
        get
        {
            return _currentTimeScale; 
        }
        set
        {
            _currentTimeScale = value; 
            Time.timeScale = value;    
        }
    }

    public static void SetPaused(bool paused)
    {
        Time.timeScale = paused ? 0 : currentTimeScale;
    }

}