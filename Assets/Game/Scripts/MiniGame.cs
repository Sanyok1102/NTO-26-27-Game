using System;
using UnityEngine;

public abstract class MiniGame : MonoBehaviour
{
    public abstract void Begin(FileData file, Action<string> finish);
}