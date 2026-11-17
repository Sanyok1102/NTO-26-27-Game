using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class CheckButton : MonoBehaviour
{
    [SerializeField] private CheckType type;

    private void Awake() => GetComponent<Button>().onClick.AddListener(OnClick);

    private void OnClick()
    {
        G.audio.PlaySFX("clk");
        G.feel.UIPunch(transform);
        G.events.RaiseCheckRequested(type);
    }
}