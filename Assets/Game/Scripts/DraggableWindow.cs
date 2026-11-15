using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableWindow : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    [SerializeField] private GameObject contentBody;
    
    private RectTransform rectTransform;
    private Canvas parentCanvas;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        parentCanvas = GetComponentInParent<Canvas>(); 
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        transform.SetAsLastSibling(); 
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        if (parentCanvas == null) return;
        rectTransform.anchoredPosition += eventData.delta / parentCanvas.scaleFactor;
    }
    
    public void ToggleMinimize()
    {
        if (contentBody != null)
            contentBody.SetActive(!contentBody.activeSelf);
    }
    
    public void CloseWindow()
    {
        gameObject.SetActive(false);
    }
}