using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        PlayMenuMusic();
        G.bgmusic = this;
    }
    
    public void PlayMenuMusic()
    {
        G.audio.PlayMusic("menu-mus", 1f, true, 5f);
    }
    
    public void ChangeToGameMusic()
    {
        G.audio.CrossfadeMusic("Ambience", 3f);
    }
    
}
