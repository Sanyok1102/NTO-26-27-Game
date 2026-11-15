using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class FileObject : MonoBehaviour
{
    public FileData fileData;
    
    private Image image;
    
    void Awake()
    {
        image = GetComponent<Image>();
    }
    
    void Start()
    {
        image.sprite = fileData.miniSprite;
        AppearOnScreen();
    }
    
    public void AppearOnScreen()
    {
        image.rectTransform.DOAnchorPos(new Vector2(0, 0), 1).SetEase(Ease.OutBack);
    }
}
