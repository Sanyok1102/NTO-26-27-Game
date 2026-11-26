using UnityEngine;

[ExecuteAlways]
public class LockToTargetPosition : MonoBehaviour
{
    [SerializeField] private Transform targetCenter;
    
    private void LateUpdate()
    {
        if (targetCenter != null)
        {
            transform.position = targetCenter.position;
        }
    }
}