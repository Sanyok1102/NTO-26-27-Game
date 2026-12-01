using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EndScreen : MonoBehaviour
{
    [SerializeField] private Button NextDayButton;
    [SerializeField] private GameObject EndScreengo;
    [SerializeField] private string SceneToLoad;
    [SerializeField] private TMP_Text DayText;
    [SerializeField] private TMP_Text FailReasonText;
    [SerializeField] private TMP_Text InfectionText;
    [SerializeField] private TMP_Text DiscomfortText;
    [SerializeField] private TMP_Text ShiftEndedText;
    
    void Awake()
    {
        NextDayButton.onClick.AddListener(() => SceneManager.LoadScene($"Game/Scenes/{SceneToLoad}"));
        G.events.ShiftEnded += ShowScreen;
        EndScreengo.SetActive(false);
    }
    
    void OnDisable()
    {
        G.events.ShiftEnded -= ShowScreen;
    }
    
    void ShowScreen(ShiftReport r)
    {
        EndScreengo.SetActive(true);
        DayText.text += $": {r.day.ToString()}/4";
        InfectionText.text += $": {r.infection.ToString()}/5";
        DiscomfortText.text += $": {r.discomfort.ToString()}/5";
        if (!r.survived)
        {
            FailReasonText.text += $": {r.failReason}";
            ShiftEndedText.text = "Смена провалена";
            NextDayButton.GetComponentInChildren<TMP_Text>().text = "Начать смену заново";
            NextDayButton.onClick.RemoveAllListeners();
            NextDayButton.onClick.AddListener(() => RestartScene());
        }
        else
        {
            FailReasonText.gameObject.SetActive(false);
        }
    }

    void RestartScene()
    {
        G.SetPaused(false);
        
        G.events = new Events();
        
        G.IsGameOver = false;
        
        DOTween.KillAll();
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
