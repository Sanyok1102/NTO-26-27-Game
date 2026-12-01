using UnityEngine;

public class timescale : MonoBehaviour
{
    [SerializeField] private float timeScale = 1f;
    
    void Update()
    {
        G.SetTimeScale(timeScale);
    }
}
