using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class dotweenTest : MonoBehaviour, IPointerDownHandler
{
    private Transform target;
    
    void Awake()
    {
        target = gameObject.transform;
    }
    
    
    public void OnPointerDown(PointerEventData eventData)
    {
        target.DOPunchScale(new Vector3(0.1f, 0.1f, 0.1f), 0.2f, 1).SetEase(Ease.OutExpo);
    }
}

