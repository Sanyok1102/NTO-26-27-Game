using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FileObject : MonoBehaviour, IPointerDownHandler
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
        image.rectTransform.DOAnchorPos(new Vector2(0, 0), 2).SetEase(Ease.InOutCubic);
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        G.events.OnPlayerClickFile?.Invoke(fileData);
    }
}
