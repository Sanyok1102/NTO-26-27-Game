using System;
using UnityEngine;

[Serializable]
public class WeightedType
{
    public FileType type;
    public float weight = 1f;
}

[CreateAssetMenu(fileName = "ShiftConfig", menuName = "Scriptable Objects/ShiftConfig")]
public class ShiftConfig : ScriptableObject
{
    public int day = 1;
    public int fileCount = 12;
    public WeightedType[] types;

    [Range(0f, 1f)] public float infectedChance = 0.4f;
    [Range(0f, 1f)] public float zipBombChance = 0.15f;

    [Header("Задержка последствий (в файлах)")]
    public int effectDelayMin = 1;
    public int effectDelayMax = 3;

    [Header("Штрафы")]
    public float infectionPenalty = 0.2f;
    public float discomfortPenalty = 0.2f;
}