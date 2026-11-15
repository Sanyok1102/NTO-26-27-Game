using UnityEngine;

[CreateAssetMenu(fileName = "FileData", menuName = "Scriptable Objects/FileData")]
public class FileData : ScriptableObject
{
    public string fileName;
    public string filePath;
    public float fileSize;
    public SizeType sizeType;
    public string lastModified;
    public string fileExtension;
    public FileAttribute fileAttribute;
    public string checksum;
    public Sprite miniSprite;
    public Sprite fullSprite;
}

public enum SizeType
{
    B,
    KB,
    MB,
    GB,
    TB,
}

public enum FileAttribute
{
    None,
    Readonly,
    Hidden,
    System,
}
