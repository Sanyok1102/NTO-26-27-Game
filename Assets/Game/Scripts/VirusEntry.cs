using System;
using UnityEngine;

public enum BlockType { Text, Image }

[Serializable]
public class EntryBlock
{
    public BlockType type;

    [TextArea(3, 12)]
    [Tooltip("Для Text: сам текст. Для Image: подпись под картинкой (можно оставить пустой)")]
    public string text;

    [Tooltip("Только для Image")]
    public Sprite image;
}

[CreateAssetMenu(fileName = "VirusEntry", menuName = "Scriptable Objects/Virusopedia Entry")]
public class VirusEntry : ScriptableObject
{
    public string id;
    public string title;
    public string category = "Угрозы";
    public bool unlockedByDefault = true;
    public EntryBlock[] blocks;
}