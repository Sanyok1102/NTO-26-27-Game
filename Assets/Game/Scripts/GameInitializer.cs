using UnityEngine;

public static class GameInitializer
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        G.events = new Events();
        G.IsGameOver = false;
        G.SetPaused(false);

        var prefab = Resources.Load<GameObject>("Systems");
        var systems = Object.Instantiate(prefab);
        Object.DontDestroyOnLoad(systems);
    }
}