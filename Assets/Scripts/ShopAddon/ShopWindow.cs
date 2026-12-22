using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 商店面板（对应教程 "Buying and Selling" 的 Buy / Sell 双栏界面）。
/// 运行时代码生成全部 UI，不需要在编辑器里手搭；由 ShopSession 自动创建。
/// 项目默认 TMP 字体不含中文，界面文案统一用英文。
/// </summary>
public class ShopWindow : MonoBehaviour
{
    [Tooltip("可选：指定支持中文的 TMP 字体；留空则用默认英文字体")]
    public TMP_FontAsset fontAsset;

    public bool IsOpen { get { return isOpen; } }

    private ShopSession session;
    private ShopInventoryBridge bridge;
    private GameObject canvasRoot;
    private TMP_Text goldText;
    private TMP_Text infoText;
    private Transform buyList;
    private Transform sellList;
    private readonly List<GameObject> rows = new List<GameObject>();

    private bool isOpen = false;
    private float timeScaleBeforeOpen = 1f;
    private StatsUI disabledStatsUI;

    /// <summary>由 ShopSession 在 Awake 阶段调用</summary>
    public void Setup(ShopSession shopSession, ShopInventoryBridge shopBridge)
    {
        session = shopSession;
        bridge = shopBridge;
        BuildUI();
        session.OnChanged += Refresh;
        Refresh();
        SetOpen(false);
    }

    private void OnDestroy()
    {
        if (session != null) session.OnChanged -= Refresh;
    }

    public void Open() { Refresh(); SetOpen(true); }
    public void Close() { SetOpen(false); }
    public void Toggle() { if (isOpen) Close(); else Open(); }

    private void SetOpen(bool open)
    {
        if (open && !isOpen)
        {
            timeScaleBeforeOpen = Time.timeScale;
            Time.timeScale = 0f;
            // 不改 StatsUI 源码，仅在商店期间临时禁用它，避免 Esc 抢键
            disabledStatsUI = FindFirstObjectByType<StatsUI>();
            if (disabledStatsUI != null) disabledStatsUI.enabled = false;
        }
        else if (!open && isOpen)
        {
            Time.timeScale = timeScaleBeforeOpen;
            if (disabledStatsUI != null)
            {
                disabledStatsUI.enabled = true;
                disabledStatsUI = null;
            }
        }
        isOpen = open;
        if (canvasRoot != null) canvasRoot.SetActive(open);
        Debug.Log("[Shop] Window " + (open ? "OPENED" : "closed"));
    }

    public void ShowInfo(string title, string body)
    {
        if (infoText != null) infoText.text = title + "\n" + (string.IsNullOrEmpty(body) ? "" : body);
    }

    public void ClearInfo()
    {
        if (infoText != null) infoText.text = "";
    }

    public void Refresh()
    {
        if (goldText != null) goldText.text = "Gold: " + (bridge != null ? bridge.Gold : 0);
        ClearRows();
        BuildBuyRows();
        BuildSellRows();
        Debug.Log("[Shop] Refreshed: rows=" + rows.Count + ", gold=" + (bridge != null ? bridge.Gold : 0));
    }

    // ---------- 行内容 ----------

    private void BuildBuyRows()
    {
        if (session == null) return;
        for (int i = 0; i < session.goods.Count; i++)
        {
            ShopEntry entry = session.goods[i];
            if (entry == null || entry.item == null) continue;
            int index = i;

            GameObject row = MakeRow(buyList, "BuyRow_" + i);
            ItemSO item = entry.item;
            string stock = entry.stock < 0 ? "Unlimited" : ("Stock " + entry.stock);
            AddRowContent(row, item, entry.buyPrice + " G\n" + stock, "Buy", () => session.Buy(index));
            AttachHover(row, item);
            rows.Add(row);
        }
    }

    private void BuildSellRows()
    {
        if (session == null || bridge == null) return;
        List<ItemSO> items = bridge.DistinctItems();
        for (int i = 0; i < items.Count; i++)
        {
            ItemSO item = items[i];
            int count = bridge.CountItem(item);
            int price = session.SellPriceOf(item);

            GameObject row = MakeRow(sellList, "SellRow_" + i);
            AddRowContent(row, item, "x" + count + "\n" + price + " G", "Sell", () => session.Sell(item));
            AttachHover(row, item);
            rows.Add(row);
        }
    }

    private void AttachHover(GameObject row, ItemSO item)
    {
        ShopHoverInfo hover = row.AddComponent<ShopHoverInfo>();
        hover.window = this;
        hover.title = string.IsNullOrEmpty(item.itemName) ? item.name : item.itemName;
        hover.body = item.description;
    }

    private void AddRowContent(GameObject row, ItemSO item, string info, string buttonLabel, UnityEngine.Events.UnityAction onClick)
    {
        Image icon = MakeImage("Icon", row.transform, new Color(1f, 1f, 1f, 0.9f));
        icon.sprite = item.icon;
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        LayoutElement iconLe = icon.gameObject.AddComponent<LayoutElement>();
        iconLe.minWidth = 48f; iconLe.preferredWidth = 48f;
        iconLe.minHeight = 48f; iconLe.preferredHeight = 48f;

        TMP_Text nameText = MakeText("Name", row.transform,
            string.IsNullOrEmpty(item.itemName) ? item.name : item.itemName, 22, TextAlignmentOptions.Left);
        LayoutElement nameLe = nameText.GetComponent<LayoutElement>();
        nameLe.flexibleWidth = 1f;
        nameLe.minWidth = 90f;
        nameText.raycastTarget = false;

        TMP_Text infoLabel = MakeText("Info", row.transform, info, 18, TextAlignmentOptions.Center);
        LayoutElement infoLe = infoLabel.GetComponent<LayoutElement>();
        infoLe.preferredWidth = 100f; infoLe.minWidth = 90f;
        infoLabel.raycastTarget = false;

        Button button = MakeButton("Action", row.transform, buttonLabel, new Color(0.16f, 0.45f, 0.25f, 1f));
        LayoutElement btnLe = button.gameObject.AddComponent<LayoutElement>();
        btnLe.preferredWidth = 90f; btnLe.minWidth = 80f;
        btnLe.preferredHeight = 44f; btnLe.minHeight = 44f;
        button.onClick.AddListener(() =>
        {
            Debug.Log("[Shop] Clicked " + buttonLabel + " in " + row.name);
            onClick();
        });
    }

    private void ClearRows()
    {
        foreach (GameObject go in rows)
        {
            if (go != null) Destroy(go);
        }
        rows.Clear();
    }

    // ---------- UI 构建 ----------

    private void BuildUI()
    {
        canvasRoot = new GameObject("ShopCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasRoot.transform.SetParent(transform, false);
        Canvas canvas = canvasRoot.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;
        CanvasScaler scaler = canvasRoot.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // 遮罩
        Image overlay = MakeImage("Overlay", canvasRoot.transform, new Color(0f, 0f, 0f, 0.55f));
        Stretch(overlay.rectTransform);

        // 主面板
        GameObject panel = MakeImage("Panel", canvasRoot.transform, new Color(0.12f, 0.12f, 0.16f, 0.97f)).gameObject;
        RectTransform prt = panel.GetComponent<RectTransform>();
        prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(0.5f, 0.5f);
        prt.sizeDelta = new Vector2(1040f, 700f);
        prt.anchoredPosition = Vector2.zero;

        // 标题 / 金币
        TMP_Text title = MakeText("Title", panel.transform, "SHOP", 40, TextAlignmentOptions.Center);
        AnchorTop(title.rectTransform, 60f, -8f);
        goldText = MakeText("Gold", panel.transform, "Gold: 0", 28, TextAlignmentOptions.Center);
        AnchorTop(goldText.rectTransform, 44f, -70f);

        // 左右两栏
        GameObject columns = MakeImage("Columns", panel.transform, new Color(1f, 1f, 1f, 0f)).gameObject;
        RectTransform crt = columns.GetComponent<RectTransform>();
        crt.anchorMin = Vector2.zero; crt.anchorMax = Vector2.one; crt.pivot = new Vector2(0.5f, 0.5f);
        crt.offsetMin = new Vector2(24f, 100f); crt.offsetMax = new Vector2(-24f, -122f);
        columns.GetComponent<Image>().raycastTarget = false;
        HorizontalLayoutGroup hlg = columns.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 20f;
        hlg.childControlHeight = true; hlg.childControlWidth = true;
        hlg.childForceExpandHeight = true; hlg.childForceExpandWidth = true;

        buyList = MakeColumn(columns.transform, "BuyColumn", "BUY");
        sellList = MakeColumn(columns.transform, "SellColumn", "SELL");

        // 悬浮信息条
        infoText = MakeText("InfoPanel", panel.transform, "", 20, TextAlignmentOptions.Center);
        RectTransform irt = infoText.rectTransform;
        irt.anchorMin = new Vector2(0f, 0f); irt.anchorMax = new Vector2(1f, 0f); irt.pivot = new Vector2(0.5f, 0f);
        irt.sizeDelta = new Vector2(-40f, 70f); irt.anchoredPosition = new Vector2(0f, 20f);
        infoText.raycastTarget = false;

        // 关闭按钮
        Button closeBtn = MakeButton("CloseBtn", panel.transform, "Close / E", new Color(0.55f, 0.18f, 0.18f, 1f));
        RectTransform clrt = closeBtn.GetComponent<RectTransform>();
        clrt.anchorMin = new Vector2(0.5f, 1f); clrt.anchorMax = new Vector2(0.5f, 1f); clrt.pivot = new Vector2(0.5f, 1f);
        clrt.sizeDelta = new Vector2(220f, 46f); clrt.anchoredPosition = new Vector2(0f, -14f);
        closeBtn.onClick.AddListener(Close);

        // 旧版 Input 系统下 UI 点击需要 EventSystem
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            es.transform.SetParent(transform, false);
        }

        canvasRoot.SetActive(false);
    }

    /// <summary>创建一栏（栏标题 + 行容器），返回行容器</summary>
    private Transform MakeColumn(Transform parent, string name, string header)
    {
        GameObject column = MakeImage(name, parent, new Color(0f, 0f, 0f, 0.25f)).gameObject;
        column.AddComponent<LayoutElement>().flexibleWidth = 1f;
        VerticalLayoutGroup cvlg = column.AddComponent<VerticalLayoutGroup>();
        cvlg.padding = new RectOffset(10, 10, 10, 10);
        cvlg.spacing = 8f;
        cvlg.childControlHeight = true; cvlg.childControlWidth = true;
        cvlg.childForceExpandHeight = false; cvlg.childForceExpandWidth = true;

        TMP_Text head = MakeText("Header", column.transform, header, 28, TextAlignmentOptions.Center);
        head.GetComponent<LayoutElement>().preferredHeight = 40f;
        head.raycastTarget = false;

        GameObject list = MakeImage("List", column.transform, new Color(1f, 1f, 1f, 0f)).gameObject;
        list.GetComponent<Image>().raycastTarget = false;
        LayoutElement listLe = list.AddComponent<LayoutElement>();
        listLe.flexibleHeight = 1f;
        VerticalLayoutGroup lvlg = list.AddComponent<VerticalLayoutGroup>();
        lvlg.spacing = 6f;
        lvlg.childControlHeight = true; lvlg.childControlWidth = true;
        lvlg.childForceExpandHeight = false; lvlg.childForceExpandWidth = true;
        return list.transform;
    }

    private GameObject MakeRow(Transform parent, string name)
    {
        GameObject row = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
        row.transform.SetParent(parent, false);
        row.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.07f);
        HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
        hlg.spacing = 10f;
        hlg.padding = new RectOffset(8, 8, 4, 4);
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.childControlHeight = true; hlg.childControlWidth = true;
        hlg.childForceExpandHeight = false; hlg.childForceExpandWidth = false;
        LayoutElement le = row.GetComponent<LayoutElement>();
        le.preferredHeight = 62f; le.minHeight = 62f;
        return row;
    }

    // ---------- 控件工厂 ----------

    private static Image MakeImage(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image img = go.GetComponent<Image>();
        img.color = color;
        return img;
    }

    private TMP_Text MakeText(string name, Transform parent, string content, int size, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = size;
        text.alignment = align;
        text.color = Color.white;
        if (fontAsset != null) text.font = fontAsset;
        text.enableWordWrapping = true;
        text.overflowMode = TextOverflowModes.Overflow;
        go.AddComponent<LayoutElement>().preferredHeight = size + 14f;
        return text;
    }

    private Button MakeButton(string name, Transform parent, string label, Color bg)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(100f, 44f);
        go.GetComponent<Image>().color = bg;
        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = go.GetComponent<Image>();
        ColorBlock cb = btn.colors;
        cb.highlightedColor = new Color(1f, 1f, 1f, 0.85f);
        cb.pressedColor = new Color(0.7f, 0.7f, 0.7f, 1f);
        btn.colors = cb;
        TMP_Text labelText = MakeText("Label", go.transform, label, 22, TextAlignmentOptions.Center);
        labelText.raycastTarget = false;
        Stretch(labelText.rectTransform, 4f);
        return btn;
    }

    private static void AnchorTop(RectTransform rt, float height, float y)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.sizeDelta = new Vector2(-40f, height);
        rt.anchoredPosition = new Vector2(0f, y);
    }

    private static void Stretch(RectTransform rt, float inset = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(inset, inset);
        rt.offsetMax = new Vector2(-inset, -inset);
    }
}
