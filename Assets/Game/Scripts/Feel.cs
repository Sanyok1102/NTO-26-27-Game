using DG.Tweening;
using UnityEngine;

public class Feel : MonoBehaviour
{
    private Transform cam;
    private Vector3 camOrigin;

    private void Awake() => G.feel = this;

    private void OnDestroy()
    {
        if (G.feel == this) G.feel = null;
    }

    public void ShakeHard() => Shake(0.3f, 2f);
    public void ShakeLight() => Shake(0.1f, 0.5f);

    public void UIPunch(Transform target)
    {
        target.DOComplete();
        target.DOPunchScale(Vector3.one * 0.1f, 0.3f, 10).SetUpdate(true).SetLink(target.gameObject);
    }

    private void Shake(float duration, float strength)
    {
        if (!EnsureCamera()) return;
        cam.DOKill();
        cam.position = camOrigin;
        cam.DOShakePosition(duration, strength)
            .SetUpdate(true)
            .SetLink(cam.gameObject)
            .OnComplete(() => cam.position = camOrigin);
    }

    private bool EnsureCamera()
    {
        if (cam != null) return true;
        Camera main = Camera.main;
        if (main == null) return false;
        cam = main.transform;
        camOrigin = cam.position;
        return true;
    }
}