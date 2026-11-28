using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(CanvasRenderer))]
public class HologramBeam : MaskableGraphic
{
    [Header("Привязки")]
    [SerializeField] private RectTransform emitterPoint;
    [SerializeField] private RectTransform targetWindow;
    [SerializeField] private Texture beamTexture;

    [Header("Настройки луча и градиента")]
    [SerializeField] private float emitterHalfWidth = 12f;
    [SerializeField] private int topCornersOffset;
    [SerializeField] private float botCornersVerticalOffset;
    [SerializeField] private Color bottomColor = new Color(0f, 0.85f, 1f, 0.75f);
    [SerializeField] private Color topColor = new Color(0f, 0.85f, 1f, 0.10f);
    private bool wasTargetActive;

    public override Texture mainTexture => beamTexture != null ? beamTexture : base.mainTexture;
    
    protected override void Awake()
    {
        base.Awake();
        raycastTarget = false;
    }

    private void Update()
    {
        bool active = targetWindow != null && targetWindow.gameObject.activeInHierarchy;
        
        if (active || active != wasTargetActive) SetVerticesDirty();
        wasTargetActive = active;
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        if (emitterPoint == null || targetWindow == null || !targetWindow.gameObject.activeInHierarchy)
            return;

        Vector3[] windowCorners = new Vector3[4];
        targetWindow.GetWorldCorners(windowCorners);

        Vector2 topLeft  = transform.InverseTransformPoint(windowCorners[0]);
        Vector2 topRight = transform.InverseTransformPoint(windowCorners[3]);
        
        topLeft.x += topCornersOffset;
        topRight.x -= topCornersOffset;
        
        Vector2 emitterLocal = transform.InverseTransformPoint(emitterPoint.position);
        Vector2 botLeft  = emitterLocal + new Vector2(-emitterHalfWidth, botCornersVerticalOffset);
        Vector2 botRight = emitterLocal + new Vector2(emitterHalfWidth, botCornersVerticalOffset);
        
        Color cBot = bottomColor * color;
        Color cTop = topColor * color;
        
        vh.AddVert(botLeft,  cBot, new Vector2(0f, 0f)); // 0
        vh.AddVert(topLeft,  cTop, new Vector2(0f, 1f)); // 1
        vh.AddVert(topRight, cTop, new Vector2(1f, 1f)); // 2
        vh.AddVert(botRight, cBot, new Vector2(1f, 0f)); // 3
        
        vh.AddTriangle(0, 1, 2);
        vh.AddTriangle(2, 3, 0);
    }
}