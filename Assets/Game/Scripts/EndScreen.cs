using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EndScreen : MonoBehaviour
{
    [SerializeField] private Button NextDayButton;
    [SerializeField] private GameObject EndScreengo;
    
    void Awake()
    {
        NextDayButton.onClick.AddListener(() => SceneManager.LoadScene("Game/Scenes/TestScene"));
        G.events.ShiftEnded += ShowScreen;
        EndScreengo.SetActive(false);
    }
    
    void ShowScreen(ShiftReport r)
    {
        EndScreengo.SetActive(true);
    }
}
