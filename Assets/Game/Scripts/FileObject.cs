using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class FileObject : MonoBehaviour, IPointerDownHandler
{
    public FileData Data { get; private set; }

    private Image image;
    private bool arrived;

    private void Awake() => image = GetComponent<Image>();

    private void OnEnable() => G.events.FileDecided += OnDecided;
    private void OnDisable() => G.events.FileDecided -= OnDecided;

    public void Init(FileData data, Vector2 startPos)
    {
        Data = data;
        image.sprite = data.miniSprite;

        var rt = (RectTransform)transform;
        rt.anchoredPosition = startPos;
        rt.DOAnchorPos(Vector2.zero, 1.2f)
            .SetEase(Ease.InOutCubic)
            .SetLink(gameObject)
            .OnComplete(() => arrived = true);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!arrived) return;
        G.events.RaiseFileSelected(Data);
    }

    private void OnDecided(FileData file, Decision decision)
    {
        if (file != Data) return;
        arrived = false;

        var rt = (RectTransform)transform;
        Tween t = decision == Decision.Allow
            ? rt.DOAnchorPosX(rt.anchoredPosition.x + 1500f, 0.5f).SetEase(Ease.InCubic)
            : rt.DOScale(0f, 0.3f).SetEase(Ease.InBack);

        t.SetLink(gameObject).OnComplete(() => Destroy(gameObject));
    }
}