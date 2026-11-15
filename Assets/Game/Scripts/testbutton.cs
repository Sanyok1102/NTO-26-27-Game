using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class testbutton : MonoBehaviour
{
    void Awake()
    {
        Button button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);
    }
    
    
    
    public void OnClick()
    {
        G.audio.PlaySFX("clk");
        //G.feel.ShakeHard();
        G.feel.UIPunch(transform);
    }
}
    