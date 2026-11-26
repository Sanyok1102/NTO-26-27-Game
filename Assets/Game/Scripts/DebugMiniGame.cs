using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DebugMiniGame : MiniGame
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private Button finishButton;

    public override void Begin(FileData file, Action<string> finish)
    {
        label.text = $"Тестовая проверка: {file.fileName}";
        finishButton.onClick.AddListener(() =>
            finish(file.IsThreat ? "Тест: найдены признаки угрозы" : "Тест: угроз не найдено"));
    }
}