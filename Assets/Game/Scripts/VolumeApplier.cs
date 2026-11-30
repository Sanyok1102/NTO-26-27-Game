using UnityEngine;

public class VolumeApplier : MonoBehaviour
{
    public void ApplyMusicVolume(float volume)
    {
        G.audio.ChangeMusicVolume(volume);
    }
    
    public void ApplySFXVolume(float volume)
    {
        G.audio.ChangeSFXVolume(volume);
    }
}
