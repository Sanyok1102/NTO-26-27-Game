using UnityEngine;

public abstract class MiniGame : MonoBehaviour
{
    public abstract void Begin(FileData file);
    
    public abstract string GetEvidence();
}