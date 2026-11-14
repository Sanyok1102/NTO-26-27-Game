using System;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField]private GameObject PauseScreen;
    [SerializeField]private Slider MusicSlider;
    [SerializeField]private Slider SFXSlider;
    
    private void Awake()
    {
        PauseScreen.SetActive(false);
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SwitchPause();
        }
        
    }

    void SwitchPause()
    {
        if (G.IsPaused)
        {
            G.currentTimeScale = 1;
            PauseScreen.SetActive(false);
        }
        else
        {
            G.currentTimeScale = 0;
            PauseScreen.SetActive(true);
        }
    }

    private AudioController audio = G.audio;
    
    void ApplyAllSettings()
    {
        audio.MusicVolume = MusicSlider.value;
        audio.SFXVolume = SFXSlider.value;
    }

}