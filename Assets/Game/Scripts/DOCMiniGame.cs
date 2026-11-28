using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class DOCMiniGame : MiniGame
{
    [SerializeField] private string WordToChange = "вирус";
    [SerializeField, TextArea(3, 10)] private string[] Texts;

    private TMP_Text text;

    private void Awake() => text = GetComponent<TMP_Text>();

    public override void Begin(FileData file)
    {
        var rng = new System.Random(file.seed);

        if (Texts != null && Texts.Length > 0)
            text.text = Texts[rng.Next(Texts.Length)];

        if (file.IsThreat)
            text.text = ReplaceRandomWord(text.text, rng);
    }
    
    public override string GetEvidence() => "Документ просмотрен.";

    private string ReplaceRandomWord(string source, System.Random rng)
    {
        var candidates = new List<Match>();

        foreach (Match match in Regex.Matches(source, @"[а-яА-ЯёЁa-zA-Z]{3,}"))
        {
            if (!string.Equals(match.Value, WordToChange, StringComparison.OrdinalIgnoreCase))
                candidates.Add(match);
        }

        if (candidates.Count == 0) return source;

        Match target = candidates[rng.Next(candidates.Count)];
        return source.Remove(target.Index, target.Length).Insert(target.Index, WordToChange);
    }
}