using TMPro;
using UnityEngine;
using System.Text.RegularExpressions;

public class DOCMiniGame : MiniGame
{
    private TMP_Text Text;
    private string originalText;

    [SerializeField] private string WordToChange;

    void Awake()
    {
        Text = gameObject.GetComponent<TMP_Text>();
        originalText = Text.text;
    }
    
    void Start()
    {
        if (IsGameFileVirus) SetRandomWordInText();
    }
    
    string ChangeRandomWord(string text)
    {
        MatchCollection matches = Regex.Matches(text, @"[а-яА-ЯёЁa-zA-Z]{3,}");
        if (matches.Count == 0) return text;
        Match randomMatch = matches[Random.Range(0, matches.Count)];
        return text
            .Remove(randomMatch.Index, randomMatch.Length)
            .Insert(randomMatch.Index, WordToChange);
    }
    
    void SetRandomWordInText()
    {
        Text.text = ChangeRandomWord(originalText);
    }
}
