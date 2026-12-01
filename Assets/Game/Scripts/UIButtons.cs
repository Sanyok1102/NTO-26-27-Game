using UnityEngine;

public class UIButtons : MonoBehaviour
{
    public void PlayUISound()
    {
        G.audio.PlaySFX("sfx-click");
    }
}
