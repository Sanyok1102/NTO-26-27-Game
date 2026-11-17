using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FileDataDisplayer : MonoBehaviour
{
    public TMP_Text fileName;
    public TMP_Text filePath;
    public TMP_Text fileSize;
    public TMP_Text LastChanged;
    public TMP_Text fileExtension;
    public TMP_Text Attributes;
    public TMP_Text checksum;
    public Image sprite;
    
    void Start()
    {
        G.events.OnPlayerClickFile += DisplayFileInfo;
    }
    
    void DisplayFileInfo(FileData data)
    {
        fileName.text += data.fileName;
        filePath.text += data.filePath;
        fileSize.text += data.fileSize + data.sizeType.ToString();
        LastChanged.text += data.lastModified;
        fileExtension.text += data.fileExtension;
        Attributes.text += data.fileAttribute;
        checksum.text += data.checksum;
        sprite.sprite = data.fullSprite;
    }
}
