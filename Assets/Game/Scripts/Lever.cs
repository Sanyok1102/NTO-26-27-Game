using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Lever : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image image;
    [SerializeField] private Sprite[] frames; // 0: поднят, 1: середина, 2: опущен
    [SerializeField] private float frameDuration = 0.05f;
    [SerializeField] private float holdDuration = 0.08f;

    public event Action Clicked;

    private Coroutine animRoutine;
    private bool armed;

    private void Awake()
    {
        if (image == null) image = GetComponentInChildren<Image>();
        ResetToIdle();
    }

    private void OnDisable()
    {
        animRoutine = null;
        ResetToIdle();
    }

    public void SetArmed(bool value)
    {
        armed = value;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!armed || animRoutine != null) return;
        if (eventData.button != PointerEventData.InputButton.Left) return;

        if (image != null && frames != null && frames.Length > 1)
            animRoutine = StartCoroutine(PlayPullAnimation());

        G.audio.PlaySFX("clunk");
        G.feel.ShakeLight();
        Clicked?.Invoke();
    }

    private IEnumerator PlayPullAnimation()
    {
        for (int i = 1; i < frames.Length; i++)
        {
            image.sprite = frames[i];
            float delay = i == frames.Length - 1 ? holdDuration : frameDuration;
            if (delay > 0f) yield return new WaitForSeconds(delay);
        }

        for (int i = frames.Length - 2; i >= 0; i--)
        {
            image.sprite = frames[i];
            if (i > 0 && frameDuration > 0f) yield return new WaitForSeconds(frameDuration);
        }

        animRoutine = null;
    }

    private void ResetToIdle()
    {
        if (image != null && frames != null && frames.Length > 0)
            image.sprite = frames[0];
    }
}