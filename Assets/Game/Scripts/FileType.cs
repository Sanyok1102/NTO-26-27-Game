using System;
using UnityEngine;

[Serializable]
public class WalkStyle
{
    public float speed = 350f;
    public float stepHeight = 12f;
    public float stepTime = 0.4f;
    public float tilt = 3f;
    public string stepSfx = "step";
}

[CreateAssetMenu(fileName = "FileType", menuName = "Scriptable Objects/FileType")]
public class FileType : ScriptableObject
{
    [Header("Общее")]
    public string displayName;
    public Extention[] extensions;
    public Sprite sprite;
    public WalkStyle walk = new WalkStyle();

    [Header("Типичные значения (по ним игрок оценивает риск)")]
    public float minSizeKB = 100f;
    public float maxSizeKB = 4000f;
    public string[] secureProtocols = { "https" };
    public string[] insecureProtocols = { "http" };

    [Header("Проверка")]
    public MiniGame miniGamePrefab;
    [TextArea] public string noCheckMessage = "Для этого формата проверка не требуется.";

    [Header("Особенности")]
    public bool isArchive;
}