using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Lever : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private RectTransform handle;
    [SerializeField] private float travel = 160f;
    [SerializeField, Range(0.5f, 1f)] private float threshold = 0.85f;
    [SerializeField] private Image lamp;
    [SerializeField] private Color lampOn = new Color(0.4f, 1f, 0.5f);
    [SerializeField] private Color lampOff = new Color(0.2f, 0.2f, 0.2f);

    public event Action Pulled;

    private RectTransform handleParent;
    private float topY;
    private float grabOffset;
    private bool armed;
    private bool dragging;
    private bool locked;
    private int lastTick;

    private float Progress => Mathf.Clamp01((topY - handle.localPosition.y) / travel);

    private void Awake()
    {
        handleParent = (RectTransform)handle.parent;
        topY = handle.localPosition.y;
        SetArmed(false);
    }

    public void SetArmed(bool value)
    {
        armed = value;
        if (lamp != null) lamp.color = value ? lampOn : lampOff;

        if (!value && dragging)
        {
            dragging = false;
            SpringBack();
        }
    }

    public void ResetToTop()
    {
        locked = false;
        SpringBack();
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (!armed || locked) return;
        if (!TryGetLocalY(e, out float y)) return;

        dragging = true;
        grabOffset = handle.localPosition.y - y;
        lastTick = 0;
        handle.DOKill();
    }

    public void OnDrag(PointerEventData e)
    {
        if (!dragging || !TryGetLocalY(e, out float y)) return;

        SetHandleY(Mathf.Clamp(y + grabOffset, topY - travel, topY));

        int tick = Mathf.FloorToInt(Progress * 4f);
        if (tick > lastTick) G.audio.PlaySFX("tick", 0.5f, 1f + 0.1f * tick);
        lastTick = tick;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (!dragging) return;
        dragging = false;

        if (Progress >= threshold) Commit();
        else SpringBack();
    }

    private void Commit()
    {
        locked = true;
        handle.DOKill();
        handle.DOLocalMoveY(topY - travel, 0.08f).SetLink(gameObject);
        G.audio.PlaySFX("clunk");
        G.feel.ShakeLight();
        Pulled?.Invoke();
    }

    private void SpringBack()
    {
        handle.DOKill();
        handle.DOLocalMoveY(topY, 0.3f).SetEase(Ease.OutBack).SetLink(gameObject);
    }

    private void SetHandleY(float y)
    {
        Vector3 p = handle.localPosition;
        p.y = y;
        handle.localPosition = p;
    }

    private bool TryGetLocalY(PointerEventData e, out float y)
    {
        bool ok = RectTransformUtility.ScreenPointToLocalPointInRectangle(
            handleParent, e.position, e.pressEventCamera, out Vector2 local);
        y = local.y;
        return ok;
    }
}