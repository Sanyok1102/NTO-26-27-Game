//TEMP SCRIPT!! REMOVE LATER!!
using UnityEngine;
using TMPro;

public class DayFileCounter : MonoBehaviour
{
        private int counter = 0;
        [SerializeField] private GameObject gameOverScreen;
        [SerializeField] private TMP_Text gameOverText;
        
        void OnEnable()
        {
                G.events.FileDecided += AddFileToCounter;
        }
        
        void OnDisable()
        {
                G.events.FileDecided -= AddFileToCounter;
        }
        
        void AddFileToCounter(FileData data, Decision decision)
        {
                Debug.Log($"CURRENT OBJECTS {counter}");
                counter++;
                TryDayEnd();
        }

        void TryDayEnd()
        {
                if (counter == 5)
                {
                        G.IsGameOver = true;
                        G.SetPaused(true);
                        gameOverText.text = "Конец дня";
                        gameOverScreen.SetActive(true);    
                }

        }
}