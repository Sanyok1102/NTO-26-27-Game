using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class PDFMiniGame : MiniGame, IPointerDownHandler, IDragHandler
{
    [Header("Слой который стираем")]
    [SerializeField] private int textureWidth = 80;
    [SerializeField] private int textureHeight = 32;
    [SerializeField] private int brushRadius = 4;
    [SerializeField] private Color32 coverColor = new Color32(130, 140, 155, 255);

    [Header("Подпись")]
    [SerializeField] private Image HiddenImage;
    [SerializeField] private Sprite[] CleanSignatures;
    [SerializeField] private Sprite[] InfectedSignatures;
    
    [SerializeField, Range(0f, 1f)] private float seenThreshold = 0.15f; //<<на сколько надо стереть слой чтобы проверка засчиталась

    private RawImage rawImage;
    private RectTransform rectTransform;
    private Texture2D tex;
    private Color32[] pixels;
    private int erasedCount;
    private bool strokeActive;
    private Vector2Int lastPixelPos;

    private void Awake()
    {
        rawImage = GetComponent<RawImage>();
        rectTransform = GetComponent<RectTransform>();

        tex = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        pixels = new Color32[textureWidth * textureHeight];
        for (int i = 0; i < pixels.Length; i++)
        {
            int noise = Random.Range(-15, 16);
            pixels[i] = new Color32(
                (byte)Mathf.Clamp(coverColor.r + noise, 0, 255),
                (byte)Mathf.Clamp(coverColor.g + noise, 0, 255),
                (byte)Mathf.Clamp(coverColor.b + noise, 0, 255),
                255);
        }

        rawImage.texture = tex;
        ApplyTexture();
    }

    private void OnDestroy()
    {
        if (tex != null) Destroy(tex);
    }

    public override void Begin(FileData file)
    {
        if (HiddenImage == null) return;

        Sprite[] pool = file.IsThreat ? InfectedSignatures : CleanSignatures;
        bool hasSprite = pool != null && pool.Length > 0;

        HiddenImage.enabled = hasSprite;
        if (hasSprite)
            HiddenImage.sprite = pool[new System.Random(file.seed).Next(pool.Length)];
    }

    public override string GetEvidence()
    {
        float seen = (float)erasedCount / pixels.Length;

        return seen < seenThreshold
            ? "Подпись не просмотрена."
            : $"Слой над подписью снят на {Mathf.RoundToInt(seen * 100f)}%. Подпись просмотрена.";
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!TryGetPixelPos(eventData, out Vector2Int pos)) return;

        strokeActive = true;
        lastPixelPos = pos;
        EraseCircle(pos.x, pos.y);
        ApplyTexture();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!TryGetPixelPos(eventData, out Vector2Int pos))
        {
            strokeActive = false;
            return;
        }

        if (!strokeActive)
        {
            strokeActive = true;
            lastPixelPos = pos;
        }

        int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2Int.Distance(lastPixelPos, pos)));
        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            EraseCircle(
                Mathf.RoundToInt(Mathf.Lerp(lastPixelPos.x, pos.x, t)),
                Mathf.RoundToInt(Mathf.Lerp(lastPixelPos.y, pos.y, t)));
        }

        ApplyTexture();
        lastPixelPos = pos;
    }

    private bool TryGetPixelPos(PointerEventData eventData, out Vector2Int pixelPos)
    {
        pixelPos = Vector2Int.zero;
        
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform, eventData.position, eventData.pressEventCamera, out Vector2 local))
            return false;

        Rect rect = rectTransform.rect;
        if (!rect.Contains(local)) return false;

        pixelPos.x = Mathf.Clamp(Mathf.FloorToInt((local.x - rect.x) / rect.width * textureWidth), 0, textureWidth - 1);
        pixelPos.y = Mathf.Clamp(Mathf.FloorToInt((local.y - rect.y) / rect.height * textureHeight), 0, textureHeight - 1);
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
                if (x * x + y * y > rSq) continue;

                int index = py * textureWidth + px;
                if (pixels[index].a == 0) continue;

                pixels[index] = new Color32(0, 0, 0, 0);
                erasedCount++;
            }
        }
    }

    private void ApplyTexture()
    {
        tex.SetPixels32(pixels);
        tex.Apply();
    }
}