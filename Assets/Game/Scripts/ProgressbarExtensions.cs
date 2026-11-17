using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public static class ProgressbarExtensions
{
    public static void SetSmooth(this Slider bar, float value, float time = 0.5f, Ease ease = Ease.OutCubic)
    {
        bar.DOKill();
        bar.DOValue(Mathf.Clamp01(value), time).SetEase(ease).SetUpdate(true).SetLink(bar.gameObject);
    }
}