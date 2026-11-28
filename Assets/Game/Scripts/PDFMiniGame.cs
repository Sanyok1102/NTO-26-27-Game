using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RawImage))]
public class PDFMiniGame : MiniGame, IPointerDownHandler, IDragHandler
{
    [SerializeField] private int textureWidth = 80;
    [SerializeField] private int textureHeight = 32;
    [SerializeField] private int brushRadius = 4;
    [SerializeField] private Image HiddenImage;
    [SerializeField] private Sprite HiddenImageSprite;
    
    [SerializeField] private Color32 coverColor = new Color32(130, 140, 155, 255);

    private RawImage rawImage;
    private RectTransform rectTransform;
    private Camera uiCamera;

    private Texture2D tex;
    private Color32[] initialPixels;
    private Vector2Int lastPixelPos;

    private void Awake()
    {
        rawImage = GetComponent<RawImage>();
        rectTransform = GetComponent<RectTransform>();

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            uiCamera = canvas.worldCamera;
        
        tex = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        
        initialPixels = new Color32[textureWidth * textureHeight];
        for (int i = 0; i < initialPixels.Length; i++)
        {
            int noise = Random.Range(-15, 16);
            byte r = (byte)Mathf.Clamp(coverColor.r + noise, 0, 255);
            byte g = (byte)Mathf.Clamp(coverColor.g + noise, 0, 255);
            byte b = (byte)Mathf.Clamp(coverColor.b + noise, 0, 255);
            initialPixels[i] = new Color32(r, g, b, 255);
        }

        rawImage.texture = tex;
        ResetScratchCard();
    }
    
    private void OnEnable()
    {
        if (tex != null) ResetScratchCard();
    }

    public void ResetScratchCard()
    {
        tex.SetPixels32(initialPixels);
        tex.Apply();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (TryGetPixelPos(eventData.position, out Vector2Int pixelPos))
        {
            lastPixelPos = pixelPos;
            EraseCircle(pixelPos.x, pixelPos.y);
            tex.Apply();
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (TryGetPixelPos(eventData.position, out Vector2Int currentPos))
        {
            int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2Int.Distance(lastPixelPos, currentPos)));
            for (int i = 0; i <= steps; i++)
            {
                float t = (float)i / steps;
                int x = Mathf.RoundToInt(Mathf.Lerp(lastPixelPos.x, currentPos.x, t));
                int y = Mathf.RoundToInt(Mathf.Lerp(lastPixelPos.y, currentPos.y, t));
                EraseCircle(x, y);
            }

            tex.Apply();
            lastPixelPos = currentPos;
        }
    }

    private bool TryGetPixelPos(Vector2 screenPos, out Vector2Int pixelPos)
    {
        pixelPos = Vector2Int.zero;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPos, uiCamera, out Vector2 localPoint))
            return false;

        Rect rect = rectTransform.rect;
        float normX = (localPoint.x - rect.x) / rect.width;
        float normY = (localPoint.y - rect.y) / rect.height;

        pixelPos.x = Mathf.FloorToInt(normX * textureWidth);
        pixelPos.y = Mathf.FloorToInt(normY * textureHeight);
        return true;
    }

    private void EraseCircle(int cx, int cy)
    {
        int rSq = brushRadius * brushRadius;
        for (int y = -brushRadius; y <= brushRadius; y++)
        {
            int py = cy + y;
            if (py < 0 || py >= textureHeight) continue;

            for (int x = -brushRadius; x <= brushRadius; x++)
            {
                int px = cx + x;
                if (px < 0 || px >= textureWidth) continue;

                if (x * x + y * y <= rSq)
                {
                    tex.SetPixel(px, py, Color.clear);
                }
            }
        }
    }
}