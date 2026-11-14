using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ProgressbarController : MonoBehaviour
{
    void Awake()
    {
        G.progressbarcontrol = this;
    }
    
    public void SetProgress(Slider bar, float progress)
    {
        bar.value = Mathf.Clamp01(progress);
    }

    public void AddProgress(Slider bar, float amount)
    {
        bar.value = Mathf.Clamp01(bar.value + amount);
    }
    
    public void SetProgressSmooth(Slider bar, float progress, float time, Ease ease)
    {
        bar.DOKill();
        bar.DOValue(Mathf.Clamp01(progress), time).SetEase(ease);
    }
    
    public void AddProgressSmooth(Slider bar, float amount, float time, Ease ease)
    {
        bar.DOKill();
        bar.DOValue(Mathf.Clamp01(bar.value + amount), time).SetEase(ease);
    }
}
