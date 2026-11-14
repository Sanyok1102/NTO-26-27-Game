using UnityEngine;
using DG.Tweening;

public class Feel : MonoBehaviour
{
    private Transform camera;

    public Feel()
    {
    }
    
    void Awake()
    {
        G.feel = this;
    }
    
    public void ShakeHard()
    {
        TryInitialize();
        camera.DOKill();
        camera.DOShakePosition(0.3f, 2f).OnComplete(() => camera.DOMove(new Vector3(0,0,-10),0.05f));
    }

    public void ShakeLight()
    {
        TryInitialize();
        camera.DOKill();
        camera.DOShakePosition(0.1f, 0.5f).OnComplete(() => camera.DOMove(new Vector3(0, 0, -10), 0.05f));
    }
    
    public void UIPunch(Transform target)
    {
        target.DOPunchScale(new Vector3(0.1f, 0.1f, 0.1f), 0.3f, 10);
    }

    private void TryInitialize()
    {
        if (camera == null)
            camera = Camera.main.transform;
    }
}