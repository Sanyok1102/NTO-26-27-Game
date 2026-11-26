using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class FileObject : MonoBehaviour
{
    [SerializeField] private RectTransform body;
    [SerializeField] private Image bodyImage;
    [SerializeField] private RectTransform shadow;

    private RectTransform root;
    private WalkStyle style;
    private Tween moveTween;
    private Sequence bobTween;

    private void Awake() => root = (RectTransform)transform;

    public void Init(FileData data)
    {
        style = data.type.walk;
        bodyImage.sprite = data.type.sprite;
    }

    public void Walk(Vector2 from, Vector2 to, Action onDone)
    {
        root.anchoredPosition = from;
        float duration = Vector2.Distance(from, to) / Mathf.Max(1f, style.speed);

        StartBob();
        moveTween?.Kill();
        moveTween = root.DOAnchorPos(to, duration)
            .SetEase(Ease.Linear)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                StopBob();
                onDone?.Invoke();
            });
    }

    public void Settle()
    {
        body.DOPunchScale(new Vector3(0.12f, -0.12f, 0f), 0.25f, 6).SetLink(gameObject);
    }

    public void Drop(float targetY, Action onDone)
    {
        moveTween?.Kill();
        StopBob();

        float angle = UnityEngine.Random.Range(-40f, 40f);
        DOTween.Sequence()
            .Append(root.DOAnchorPosY(targetY, 0.6f).SetEase(Ease.InQuad))
            .Join(body.DOLocalRotate(new Vector3(0f, 0f, angle), 0.6f))
            .OnComplete(() =>
            {
                G.audio.PlaySFX("thud");
                onDone?.Invoke();
            })
            .SetLink(gameObject);
    }
    
    private void StartBob()
    {
        StopBob();
        float half = style.stepTime * 0.5f;

        Sequence seq = DOTween.Sequence();
        AppendHop(seq, half, style.tilt);
        AppendHop(seq, half, -style.tilt);
        seq.SetLoops(-1).SetLink(gameObject);
        bobTween = seq;
    }

    private void AppendHop(Sequence seq, float half, float tilt)
    {
        seq.Append(body.DOAnchorPosY(style.stepHeight, half).SetEase(Ease.OutSine));
        seq.Join(body.DOLocalRotate(new Vector3(0f, 0f, tilt), half).SetEase(Ease.OutSine));
        if (shadow != null) seq.Join(shadow.DOScale(0.8f, half));

        seq.Append(body.DOAnchorPosY(0f, half).SetEase(Ease.InSine));
        if (shadow != null) seq.Join(shadow.DOScale(1f, half));

        seq.AppendCallback(() => G.audio.PlaySFX(style.stepSfx, 0.5f));
    }

    private void StopBob()
    {
        bobTween?.Kill();
        bobTween = null;
        body.anchoredPosition = Vector2.zero;
        body.localRotation = Quaternion.identity;
        if (shadow != null) shadow.localScale = Vector3.one;
    }
}