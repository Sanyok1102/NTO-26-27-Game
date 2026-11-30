using UnityEngine;

public class FadeOut : MonoBehaviour
{
    public GameObject panel;

    public void OnOffPanel()
    {
        panel.SetActive(!panel.activeSelf);
    }
}
