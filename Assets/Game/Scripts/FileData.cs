using System;
using UnityEngine;

[CreateAssetMenu(fileName = "FileData", menuName = "Scriptable Objects/FileData")]
public class FileData : ScriptableObject
{
    [Header("Видно сразу")]
    public string fileName;
    public string filePath;
    public float fileSize;
    public SizeType sizeType;
    public string lastModified;
    public FileAttribute fileAttribute;
    public Sprite miniSprite;
    public Sprite fullSprite;

    [Header("Раскрывается проверками")]
    public string fileExtension;
    public string realType;
    public string checksum;
    public string publisherSite;
    public string publisherChecksum;
    public SignatureState signature;
    public bool isArchive;
    public string unpackedSize;
    [TextArea] public string archiveContents;

    [Header("Правда")]
    public ThreatType threat;

    public bool IsThreat => threat != ThreatType.None;
    public bool HasPublisherChecksum => !string.IsNullOrEmpty(publisherChecksum);
    public string SizeText => $"{fileSize:0.##} {sizeType}";
}

public enum SizeType { B, KB, MB, GB, TB }

[Flags]
public enum FileAttribute { None = 0, Readonly = 1, Hidden = 2, System = 4 }

public enum SignatureState { Unsigned, Valid, Expired, Invalid }

public enum ThreatType { None, Virus, ZipBomb }