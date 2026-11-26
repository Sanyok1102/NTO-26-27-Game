using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VirusopediaWindow : MonoBehaviour
{
    private class TopicItem
    {
        public VirusEntry entry;
        public Toggle toggle;
        public TMP_Text label;
    }

    [Header("Данные")]
    [SerializeField] private VirusEntry[] entries;

    [Header("Окно")]
    [SerializeField] private GameObject window;      // сама панель окна (её скрываем и показываем)
    [SerializeField] private Button openButton;      // кнопка «ВИРУСОПЕДИЯ» на верхней панели
    [SerializeField] private Button closeButton;     // кнопка закрытия в заголовке окна

    [Header("Список тем (слева)")]
    [SerializeField] private RectTransform topicListContent;
    [SerializeField] private ToggleGroup topicGroup;
    [SerializeField] private Toggle topicPrefab;
    [SerializeField] private TMP_Text categoryHeaderPrefab;   // необязательно

    [Header("Содержимое (справа)")]
    [SerializeField] private RectTransform contentRoot;
    [SerializeField] private ScrollRect contentScroll;
    [SerializeField] private TMP_Text titleText;               // заголовок записи, первый ребёнок contentRoot
    [SerializeField] private TMP_Text textBlockPrefab;
    [SerializeField] private TMP_Text captionPrefab;           // необязательно, иначе подпись берётся из textBlockPrefab
    [SerializeField] private Image imageBlockPrefab;

    private readonly HashSet<string> unlocked = new HashSet<string>();
    private readonly List<TopicItem> items = new List<TopicItem>();
    private readonly List<GameObject> spawned = new List<GameObject>();
    private VerticalLayoutGroup contentLayout;
    private VirusEntry current;

    public bool IsOpen => window != null && window.activeSelf;

    private void Awake()
    {
        contentLayout = contentRoot.GetComponent<VerticalLayoutGroup>();
        topicGroup.allowSwitchOff = false;

        foreach (VirusEntry entry in entries)
        {
            if (entry.unlockedByDefault) unlocked.Add(entry.id);
        }

        BuildTopicList();

        if (openButton != null) openButton.onClick.AddListener(Toggle);
        if (closeButton != null) closeButton.onClick.AddListener(Close);

        window.SetActive(false);
    }

    // ───── Публичный API ─────

    public void Open()
    {
        window.SetActive(true);
        Canvas.ForceUpdateCanvases();

        VirusEntry entry = current != null ? current : FirstEntry();
        if (entry != null) Select(entry);
    }

    public void Close() => window.SetActive(false);

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    // Открыть запись (например, после встречи с угрозой)
    public void Unlock(string id)
    {
        if (!unlocked.Add(id)) return;

        foreach (TopicItem item in items)
        {
            if (item.entry.id != id) continue;

            item.label.text = item.entry.title;
            if (current == item.entry && IsOpen) Show(item.entry);
        }
    }

    // Открыть окно сразу на нужной записи (например, по кнопке «Сверить с вирусопедией»)
    public void OpenTo(string id)
    {
        foreach (VirusEntry entry in entries)
        {
            if (entry.id != id) continue;
            current = entry;
            Open();
            return;
        }

        Debug.LogWarning($"Virusopedia: запись '{id}' не найдена");
    }

    // ───── Список тем ─────

    private void BuildTopicList()
    {
        var categories = new List<string>();
        foreach (VirusEntry entry in entries)
        {
            if (!categories.Contains(entry.category)) categories.Add(entry.category);
        }

        foreach (string category in categories)
        {
            if (categoryHeaderPrefab != null)
            {
                TMP_Text header = Instantiate(categoryHeaderPrefab, topicListContent);
                header.text = category;
            }

            foreach (VirusEntry entry in entries)
            {
                if (entry.category == category) AddTopic(entry);
            }
        }
    }

    private void AddTopic(VirusEntry entry)
    {
        Toggle toggle = Instantiate(topicPrefab, topicListContent);
        toggle.group = topicGroup;
        toggle.SetIsOnWithoutNotify(false);

        TMP_Text label = toggle.GetComponentInChildren<TMP_Text>();
        label.text = unlocked.Contains(entry.id) ? entry.title : "???";

        toggle.onValueChanged.AddListener(isOn =>
        {
            if (isOn) Show(entry);
        });

        items.Add(new TopicItem { entry = entry, toggle = toggle, label = label });
    }

    private VirusEntry FirstEntry()
    {
        foreach (VirusEntry entry in entries)
        {
            if (unlocked.Contains(entry.id)) return entry;
        }

        return entries.Length > 0 ? entries[0] : null;
    }

    private void Select(VirusEntry entry)
    {
        foreach (TopicItem item in items)
        {
            if (item.entry == entry) item.toggle.SetIsOnWithoutNotify(true);
        }

        Show(entry);
    }

    // ───── Содержимое ─────

    private void Show(VirusEntry entry)
    {
        current = entry;
        ClearBlocks();

        if (unlocked.Contains(entry.id))
        {
            titleText.text = entry.title;

            foreach (EntryBlock block in entry.blocks)
            {
                if (block.type == BlockType.Text) AddText(block.text, textBlockPrefab);
                else AddImage(block.image, block.text);
            }
        }
        else
        {
            titleText.text = "???";
            AddText("Запись не изучена. Встретьте эту угрозу, чтобы узнать о ней больше.", textBlockPrefab);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(contentRoot);
        contentScroll.StopMovement();
        contentScroll.verticalNormalizedPosition = 1f; // всегда начинаем сверху
    }

    private void ClearBlocks()
    {
        foreach (GameObject go in spawned)
        {
            go.SetActive(false); // чтобы раскладка не считала объект до конца кадра
            Destroy(go);
        }

        spawned.Clear();
    }

    private void AddText(string text, TMP_Text prefab)
    {
        if (string.IsNullOrEmpty(text)) return;

        TMP_Text view = Instantiate(prefab, contentRoot);
        view.text = text;
        spawned.Add(view.gameObject);
    }

    private void AddImage(Sprite sprite, string caption)
    {
        if (sprite == null) return;

        Image view = Instantiate(imageBlockPrefab, contentRoot);
        view.sprite = sprite;
        view.preserveAspect = true;

        // Высота по пропорциям картинки при текущей ширине области, не больше оригинала
        float width = contentRoot.rect.width - (contentLayout != null ? contentLayout.padding.horizontal : 0f);
        if (width <= 0f) width = sprite.rect.width;
        float height = Mathf.Min(sprite.rect.height, width * sprite.rect.height / sprite.rect.width);

        LayoutElement element = view.GetComponent<LayoutElement>();
        if (element == null) element = view.gameObject.AddComponent<LayoutElement>();
        element.preferredHeight = height;

        spawned.Add(view.gameObject);

        if (!string.IsNullOrEmpty(caption))
            AddText(caption, captionPrefab != null ? captionPrefab : textBlockPrefab);
    }
}