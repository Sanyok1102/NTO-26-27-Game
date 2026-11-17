using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Slider infectionBar;
    [SerializeField] private Slider comfortBar;
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private TMP_Text gameOverText;
    [SerializeField] private float infectionPenalty = 0.25f;
    [SerializeField] private float comfortPenalty = 0.2f;

    private float infection;
    private float comfort;

    private void Awake()
    {
        gameOverScreen.SetActive(false);
        infectionBar.value = 0f;
        comfortBar.value = 0f;
    }

    private void OnEnable()
    {
        G.events.FileDecided += OnDecided;
        G.events.GameOver += Lose;
    }

    private void OnDisable()
    {
        G.events.FileDecided -= OnDecided;
        G.events.GameOver -= Lose;
    }

    private void OnDecided(FileData file, Decision decision)
    {
        bool mistake = file.IsThreat == (decision == Decision.Allow);

        if (!mistake)
        {
            G.audio.PlaySFX("ok");
            return;
        }

        G.feel.ShakeLight();
        G.audio.PlaySFX("err");

        if (file.IsThreat)
        {
            infection = Mathf.Clamp01(infection + infectionPenalty);
            infectionBar.SetSmooth(infection);
            if (infection >= 1f) Lose("Система заражена");
        }
        else
        {
            comfort = Mathf.Clamp01(comfort + comfortPenalty);
            comfortBar.SetSmooth(comfort);
            if (comfort >= 1f) Lose("Пользователь удалил вас");
        }
    }

    private void Lose(string reason)
    {
        if (G.IsGameOver) return;
        G.IsGameOver = true;
        gameOverText.text = reason;
        gameOverScreen.SetActive(true);
        G.SetPaused(true);
    }

    public void Restart()
    {
        G.IsGameOver = false;
        G.SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}