using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseScreen;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Awake() => pauseScreen.SetActive(false);

    private void Start()
    {
        musicSlider.SetValueWithoutNotify(G.audio.MusicVolume);
        sfxSlider.SetValueWithoutNotify(G.audio.SFXVolume);
        musicSlider.onValueChanged.AddListener(v => G.audio.ChangeMusicVolume(v));
        sfxSlider.onValueChanged.AddListener(v => G.audio.ChangeSFXVolume(v));
    }

    private void Update()
    {
        if (G.IsGameOver) return;
        if (Input.GetKeyDown(KeyCode.Escape)) TogglePause();
    }

    private void TogglePause()
    {
        bool pause = !G.IsPaused;
        G.SetPaused(pause);
        pauseScreen.SetActive(pause);
    }
}