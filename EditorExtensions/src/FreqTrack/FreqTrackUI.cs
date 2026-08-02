using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace EditorExtensions.FreqTrack;

public partial class FreqTrackUI
{
    // UI 组件引用
    private static Text toggleButtonText;
    private static Text inputPlaceholderText;
    private static Text inputPlaceholderText2;
    private static Text applyButtonText;
    private static Text remakePathButtonText;
    private static Text autoRemakeToggleText;
    private static Image panelBackground;
    private static Dropdown toneDropdown;
    private static Action<float,bool,bool> CreateFloor;
    
    public static void CreateToneSelectorPanel(scnEditor editorInstance)
    {
        #region Main Panel Setup

        toneSelectorPanel = new GameObject("ToneSelectorPanel");
        toneSelectorPanel.transform.SetParent(editorInstance.floorButtonArbitraryContainer.transform.parent, false);

        var rectTransform = toneSelectorPanel.AddComponent<RectTransform>();
        // 居中锚点
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = Vector2.zero; // 居中
        rectTransform.sizeDelta = new Vector2(320, 140);

        // Add background
        panelBackground = toneSelectorPanel.AddComponent<Image>();
        panelBackground.color = new Color(0.15f, 0.15f, 0.15f, 0.2f); // 20% 透明度

        // Add outline
        var outline = toneSelectorPanel.AddComponent<Outline>();
        outline.effectColor = new Color(0.4f, 0.7f, 1f, 1f);
        outline.effectDistance = new Vector2(2, -2);

        #endregion

        #region Toggle Button (ImGUI Style)

        GameObject toggleButtonObj = new GameObject("ToggleButton");
        toggleButtonObj.transform.SetParent(toneSelectorPanel.transform, false);
        var toggleButtonRect = toggleButtonObj.AddComponent<RectTransform>();
        toggleButtonRect.anchorMin = new Vector2(0, 1);
        toggleButtonRect.anchorMax = new Vector2(0, 1);
        toggleButtonRect.pivot = new Vector2(0, 1);
        toggleButtonRect.anchoredPosition = new Vector2(5, -5);
        toggleButtonRect.sizeDelta = new Vector2(25, 25);

        var toggleButton = toggleButtonObj.AddComponent<Button>();
        var toggleButtonBg = toggleButtonObj.AddComponent<Image>();
        toggleButtonBg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
        toggleButton.targetGraphic = toggleButtonBg;

        var toggleColors = toggleButton.colors;
        toggleColors.normalColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
        toggleColors.highlightedColor = new Color(0.3f, 0.3f, 0.3f, 0.9f);
        toggleColors.pressedColor = new Color(0.15f, 0.15f, 0.15f, 1f);
        toggleButton.colors = toggleColors;

        GameObject toggleButtonLabel = new GameObject("Text");
        toggleButtonLabel.transform.SetParent(toggleButtonObj.transform, false);
        var toggleButtonLabelRect = toggleButtonLabel.AddComponent<RectTransform>();
        toggleButtonLabelRect.anchorMin = Vector2.zero;
        toggleButtonLabelRect.anchorMax = Vector2.one;
        toggleButtonLabelRect.sizeDelta = Vector2.zero;

        toggleButtonText = toggleButtonLabel.AddComponent<Text>();
        toggleButtonText.text = "▼";
        toggleButtonText.font = font;
        toggleButtonText.fontSize = 16;
        toggleButtonText.fontStyle = FontStyle.Bold;
        toggleButtonText.color = Color.white;
        toggleButtonText.alignment = TextAnchor.MiddleCenter;
        toggleButtonText.horizontalOverflow = HorizontalWrapMode.Overflow;
        toggleButtonText.verticalOverflow = VerticalWrapMode.Overflow;

        #endregion

        #region Content Container

        var contentContainer = new GameObject("ContentContainer");
        contentContainer.transform.SetParent(toneSelectorPanel.transform, false);
        var contentContainerRect = contentContainer.AddComponent<RectTransform>();
        contentContainerRect.anchorMin = new Vector2(0, 0);
        contentContainerRect.anchorMax = new Vector2(1, 1);
        contentContainerRect.pivot = new Vector2(0.5f, 0.5f);
        contentContainerRect.anchoredPosition = Vector2.zero;
        contentContainerRect.offsetMin = new Vector2(0, 0);
        contentContainerRect.offsetMax = new Vector2(0, 0);

        #endregion

        #region Dropdown

        GameObject dropdownObj = new GameObject("ToneDropdown");
        dropdownObj.transform.SetParent(contentContainer.transform, false);
        var dropdownRect = dropdownObj.AddComponent<RectTransform>();
        dropdownRect.anchorMin = new Vector2(0, 1);
        dropdownRect.anchorMax = new Vector2(0, 1);
        dropdownRect.pivot = new Vector2(0, 1);
        dropdownRect.anchoredPosition = new Vector2(15, -40); // 下移避免被按钮遮挡
        dropdownRect.sizeDelta = new Vector2(145, 35);

        toneDropdown = dropdownObj.AddComponent<Dropdown>();
        toneDropdown.options.Clear();
        toneDropdown.options.AddRange(ToneInfo.allTones.Select(x => new Dropdown.OptionData(x.Key)));

        // 监听下拉菜单值变化，保存选择
        toneDropdown.onValueChanged.AddListener(value =>
        {
            lastDropdownValue = value;
        });

        // Dropdown background
        var dropdownBg = dropdownObj.AddComponent<Image>();
        dropdownBg.color = new Color(0.25f, 0.25f, 0.25f, 1f);

        #region Dropdown Label

        GameObject dropdownLabel = new GameObject("Label");
        dropdownLabel.transform.SetParent(dropdownObj.transform, false);
        var labelRect = dropdownLabel.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(10, 0);
        labelRect.offsetMax = new Vector2(-25, 0);

        var labelText = dropdownLabel.AddComponent<Text>();
        labelText.text = "Major";
        labelText.font = font;
        labelText.fontSize = 16;
        labelText.color = Color.white;
        labelText.alignment = TextAnchor.MiddleLeft;
        labelText.horizontalOverflow = HorizontalWrapMode.Overflow;
        labelText.verticalOverflow = VerticalWrapMode.Overflow;
        labelText.resizeTextForBestFit = false;
        toneDropdown.captionText = labelText;

        #endregion

        #region Dropdown Arrow

        GameObject dropdownArrow = new GameObject("Arrow");
        dropdownArrow.transform.SetParent(dropdownObj.transform, false);
        var arrowRect = dropdownArrow.AddComponent<RectTransform>();
        arrowRect.anchorMin = new Vector2(1, 0);
        arrowRect.anchorMax = new Vector2(1, 1);
        arrowRect.pivot = new Vector2(1, 0.5f);
        arrowRect.sizeDelta = new Vector2(20, 0);

        var arrowText = dropdownArrow.AddComponent<Text>();
        arrowText.text = "▼";
        arrowText.font = font;
        arrowText.fontSize = 14;
        arrowText.color = Color.white;
        arrowText.alignment = TextAnchor.MiddleCenter;
        arrowText.horizontalOverflow = HorizontalWrapMode.Overflow;
        arrowText.verticalOverflow = VerticalWrapMode.Overflow;

        #endregion

        #region Dropdown Template

        GameObject template = new GameObject("Template");
        template.transform.SetParent(dropdownObj.transform, false);
        var templateRect = template.AddComponent<RectTransform>();
        templateRect.anchorMin = new Vector2(0, 0);
        templateRect.anchorMax = new Vector2(1, 0);
        templateRect.pivot = new Vector2(0.5f, 1);
        templateRect.anchoredPosition = new Vector2(0, 2);
        templateRect.sizeDelta = new Vector2(0, 120); // 4个选项 * 30高度 = 120

        var templateBg = template.AddComponent<Image>();
        templateBg.color = new Color(0.25f, 0.25f, 0.25f, 0f); // 完全透明

        var templateScrollRect = template.AddComponent<ScrollRect>();
        templateScrollRect.horizontal = false; // 禁用水平滚动
        templateScrollRect.vertical = true; // 只允许垂直滚动

        GameObject viewport = new GameObject("Viewport");
        viewport.transform.SetParent(template.transform, false);
        var viewportRect = viewport.AddComponent<RectTransform>();
        viewportRect.anchorMin = Vector2.zero;
        viewportRect.anchorMax = Vector2.one;
        viewportRect.sizeDelta = Vector2.zero;
        viewport.AddComponent<Mask>();
        var viewportImage = viewport.AddComponent<Image>();
        viewportImage.color = new Color(0.25f, 0.25f, 0.25f, 1f); // viewport 背景色

        GameObject content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        var contentRect = content.AddComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0, 1);
        contentRect.anchorMax = new Vector2(1, 1);
        contentRect.pivot = new Vector2(0.5f, 1);
        contentRect.anchoredPosition = Vector2.zero;
        contentRect.sizeDelta = new Vector2(0, 120); // 4个选项 * 30高度
        
        #region Scrollbar
        
        GameObject scrollbar = new GameObject("Scrollbar");
        scrollbar.transform.SetParent(template.transform, false);
        var scrollbarRect = scrollbar.AddComponent<RectTransform>();
        scrollbarRect.anchorMin = new Vector2(1, 0);
        scrollbarRect.anchorMax = new Vector2(1, 1);
        scrollbarRect.pivot = new Vector2(1, 1);
        scrollbarRect.sizeDelta = new Vector2(15, 0);
        scrollbarRect.localScale = new Vector3(0, 1, 1); // x 缩放为 0，完全隐藏
        
        var scrollbarImage = scrollbar.AddComponent<Image>();
        scrollbarImage.color = new Color(0.15f, 0.15f, 0.15f, 0f); // 完全透明
        
        var scrollbarComponent = scrollbar.AddComponent<Scrollbar>();
        scrollbarComponent.direction = Scrollbar.Direction.BottomToTop;
        
        GameObject slidingArea = new GameObject("Sliding Area");
        slidingArea.transform.SetParent(scrollbar.transform, false);
        var slidingAreaRect = slidingArea.AddComponent<RectTransform>();
        slidingAreaRect.anchorMin = Vector2.zero;
        slidingAreaRect.anchorMax = Vector2.one;
        slidingAreaRect.offsetMin = new Vector2(2, 2);
        slidingAreaRect.offsetMax = new Vector2(-2, -2);
        
        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(slidingArea.transform, false);
        var handleRect = handle.AddComponent<RectTransform>();
        handleRect.anchorMin = Vector2.zero;
        handleRect.anchorMax = Vector2.one;
        handleRect.sizeDelta = Vector2.zero;
        
        var handleImage = handle.AddComponent<Image>();
        handleImage.color = new Color(0.5f, 0.5f, 0.5f, 0f); // 完全透明
        
        scrollbarComponent.handleRect = handleRect;
        scrollbarComponent.targetGraphic = handleImage;
        
        #endregion

        GameObject item = new GameObject("Item");
        item.transform.SetParent(content.transform, false);
        var itemRect = item.AddComponent<RectTransform>();
        itemRect.anchorMin = new Vector2(0, 1);
        itemRect.anchorMax = new Vector2(1, 1);
        itemRect.pivot = new Vector2(0.5f, 1);
        itemRect.sizeDelta = new Vector2(0, 30);

        var itemBg = item.AddComponent<Image>();
        itemBg.color = new Color(0.2f, 0.2f, 0.2f, 1f);

        var itemToggle = item.AddComponent<Toggle>();
        itemToggle.targetGraphic = itemBg;
        itemToggle.isOn = true;

        GameObject itemLabel = new GameObject("Item Label");
        itemLabel.transform.SetParent(item.transform, false);
        var itemLabelRect = itemLabel.AddComponent<RectTransform>();
        itemLabelRect.anchorMin = Vector2.zero;
        itemLabelRect.anchorMax = Vector2.one;
        itemLabelRect.offsetMin = new Vector2(10, 0);
        itemLabelRect.offsetMax = new Vector2(-10, 0);

        var itemLabelText = itemLabel.AddComponent<Text>();
        itemLabelText.text = "Option";
        itemLabelText.font = font;
        itemLabelText.fontSize = 16;
        itemLabelText.color = Color.white;
        itemLabelText.alignment = TextAnchor.MiddleLeft;
        itemLabelText.horizontalOverflow = HorizontalWrapMode.Overflow;
        itemLabelText.verticalOverflow = VerticalWrapMode.Overflow;

        toneDropdown.template = templateRect;
        toneDropdown.itemText = itemLabelText;
        templateScrollRect.content = contentRect;
        templateScrollRect.viewport = viewportRect;
        templateScrollRect.verticalScrollbar = scrollbarComponent;
        templateScrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
        template.SetActive(false);

        // 在所有组件设置完成后，恢复上次选择的值
        if (lastDropdownValue >= toneDropdown.options.Count)
        {
            lastDropdownValue = 0;
        }

        toneDropdown.value = lastDropdownValue;
        toneDropdown.RefreshShownValue(); // 刷新显示的值

        #endregion

        #endregion

        #region First Input Field (Root Note)

        GameObject inputFieldObj = new GameObject("ToneInput");
        inputFieldObj.transform.SetParent(contentContainer.transform, false);
        var inputRect = inputFieldObj.AddComponent<RectTransform>();
        inputRect.anchorMin = new Vector2(1, 1);
        inputRect.anchorMax = new Vector2(1, 1);
        inputRect.pivot = new Vector2(1, 1);
        inputRect.anchoredPosition = new Vector2(-15, -40); // 下移避免被按钮遮挡
        inputRect.sizeDelta = new Vector2(145, 35);

        var inputBg = inputFieldObj.AddComponent<Image>();
        inputBg.color = new Color(0.25f, 0.25f, 0.25f, 1f);

        var inputField = inputFieldObj.AddComponent<InputField>();
        inputField.contentType = InputField.ContentType.DecimalNumber; // 只允许输入小数和整数
        inputField.characterLimit = 10; // 限制最大字符数

        // Input text
        GameObject inputText = new GameObject("Text");
        inputText.transform.SetParent(inputFieldObj.transform, false);
        var inputTextRect = inputText.AddComponent<RectTransform>();
        inputTextRect.anchorMin = Vector2.zero;
        inputTextRect.anchorMax = Vector2.one;
        inputTextRect.offsetMin = new Vector2(10, 0);
        inputTextRect.offsetMax = new Vector2(-10, 0);

        var inputTextComponent = inputText.AddComponent<Text>();
        inputTextComponent.font = font;
        inputTextComponent.fontSize = 16;
        inputTextComponent.color = Color.white;
        inputTextComponent.alignment = TextAnchor.MiddleLeft;
        inputTextComponent.supportRichText = false;
        inputTextComponent.horizontalOverflow = HorizontalWrapMode.Overflow;
        inputTextComponent.verticalOverflow = VerticalWrapMode.Overflow;
        inputField.textComponent = inputTextComponent;
        inputField.text = "";

        GameObject inputPlaceholder = new GameObject("Placeholder");
        inputPlaceholder.transform.SetParent(inputFieldObj.transform, false);
        var placeholderRect = inputPlaceholder.AddComponent<RectTransform>();
        placeholderRect.anchorMin = Vector2.zero;
        placeholderRect.anchorMax = Vector2.one;
        placeholderRect.offsetMin = new Vector2(10, 0);
        placeholderRect.offsetMax = new Vector2(-10, 0);

        var placeholderText = inputPlaceholder.AddComponent<Text>();
        placeholderText.text = Localization.Get("enter_frequency");
        placeholderText.font = font;
        placeholderText.fontSize = 16;
        placeholderText.color = new Color(0.5f, 0.5f, 0.5f, 1f);
        placeholderText.alignment = TextAnchor.MiddleLeft;
        placeholderText.horizontalOverflow = HorizontalWrapMode.Overflow;
        placeholderText.verticalOverflow = VerticalWrapMode.Overflow;
        inputField.placeholder = placeholderText;

        // 保存引用以便后续更新语言
        inputPlaceholderText = placeholderText;

        toneDropdown.onValueChanged.AddListener(value =>
        {
            toneDropdown.value = value;
            inputField.text = ToneInfo.allTones[toneDropdown.options[value].text].Item2.ToString();
        });

        #endregion

        #region Second Input Field (Offset)

        GameObject inputFieldObj2 = new GameObject("SecondInput");
        inputFieldObj2.transform.SetParent(contentContainer.transform, false);
        var inputRect2 = inputFieldObj2.AddComponent<RectTransform>();
        inputRect2.anchorMin = new Vector2(0, 0);
        inputRect2.anchorMax = new Vector2(0, 0);
        inputRect2.pivot = new Vector2(0, 0);
        inputRect2.anchoredPosition = new Vector2(15, 15);
        inputRect2.sizeDelta = new Vector2(100, 40);

        var inputBg2 = inputFieldObj2.AddComponent<Image>();
        inputBg2.color = new Color(0.25f, 0.25f, 0.25f, 1f);

        var inputField2 = inputFieldObj2.AddComponent<InputField>();
        inputField2.contentType = InputField.ContentType.DecimalNumber; // 只允许输入小数和整数
        inputField2.characterLimit = 10; // 限制最大字符数

        // Input text
        GameObject inputText2 = new GameObject("Text");
        inputText2.transform.SetParent(inputFieldObj2.transform, false);
        var inputTextRect2 = inputText2.AddComponent<RectTransform>();
        inputTextRect2.anchorMin = Vector2.zero;
        inputTextRect2.anchorMax = Vector2.one;
        inputTextRect2.offsetMin = new Vector2(10, 0);
        inputTextRect2.offsetMax = new Vector2(-10, 0);

        var inputTextComponent2 = inputText2.AddComponent<Text>();
        inputTextComponent2.font = font;
        inputTextComponent2.fontSize = 16;
        inputTextComponent2.color = Color.white;
        inputTextComponent2.alignment = TextAnchor.MiddleCenter;
        inputTextComponent2.supportRichText = false;
        inputTextComponent2.horizontalOverflow = HorizontalWrapMode.Overflow;
        inputTextComponent2.verticalOverflow = VerticalWrapMode.Overflow;
        inputField2.textComponent = inputTextComponent2;
        inputField2.text = "0";

        GameObject inputPlaceholder2 = new GameObject("Placeholder");
        inputPlaceholder2.transform.SetParent(inputFieldObj2.transform, false);
        var placeholderRect2 = inputPlaceholder2.AddComponent<RectTransform>();
        placeholderRect2.anchorMin = Vector2.zero;
        placeholderRect2.anchorMax = Vector2.one;
        placeholderRect2.offsetMin = new Vector2(10, 0);
        placeholderRect2.offsetMax = new Vector2(-10, 0);

        var placeholderText2 = inputPlaceholder2.AddComponent<Text>();
        placeholderText2.text = Localization.Get("enter_count");
        placeholderText2.font = font;
        placeholderText2.fontSize = 16;
        placeholderText2.color = new Color(0.5f, 0.5f, 0.5f, 1f);
        placeholderText2.alignment = TextAnchor.MiddleCenter;
        placeholderText2.horizontalOverflow = HorizontalWrapMode.Overflow;
        placeholderText2.verticalOverflow = VerticalWrapMode.Overflow;
        inputField2.placeholder = placeholderText2;

        // 保存引用以便后续更新语言
        inputPlaceholderText2 = placeholderText2;

        #endregion

        #region Apply Button

        GameObject buttonObj = new GameObject("ApplyButton");
        buttonObj.transform.SetParent(contentContainer.transform, false);
        var buttonRect = buttonObj.AddComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0, 0);
        buttonRect.anchorMax = new Vector2(0, 0);
        buttonRect.pivot = new Vector2(0, 0);
        buttonRect.anchoredPosition = new Vector2(125, 15); // 在第二个输入框右侧
        buttonRect.sizeDelta = new Vector2(180, 40);

        var buttonBg = buttonObj.AddComponent<Image>();
        buttonBg.color = new Color(0.2f, 0.6f, 0.3f, 1f);

        var button = buttonObj.AddComponent<Button>();
        button.targetGraphic = buttonBg;

        // Button color transitions
        var colors = button.colors;
        colors.normalColor = new Color(0.2f, 0.6f, 0.3f, 1f);
        colors.highlightedColor = new Color(0.3f, 0.7f, 0.4f, 1f);
        colors.pressedColor = new Color(0.15f, 0.5f, 0.25f, 1f);
        button.colors = colors;

        GameObject buttonLabel = new GameObject("Text");
        buttonLabel.transform.SetParent(buttonObj.transform, false);
        var buttonLabelRect = buttonLabel.AddComponent<RectTransform>();
        buttonLabelRect.anchorMin = Vector2.zero;
        buttonLabelRect.anchorMax = Vector2.one;
        buttonLabelRect.sizeDelta = Vector2.zero;

        applyButtonText = buttonLabel.AddComponent<Text>();
        applyButtonText.text = Localization.Get("apply_tone");
        applyButtonText.font = font;
        applyButtonText.fontSize = 18;
        applyButtonText.fontStyle = FontStyle.Bold;
        applyButtonText.color = Color.white;
        applyButtonText.alignment = TextAnchor.MiddleCenter;
        applyButtonText.horizontalOverflow = HorizontalWrapMode.Overflow;
        applyButtonText.verticalOverflow = VerticalWrapMode.Overflow;

        // Add button shadow for depth
        var buttonShadow = buttonLabel.AddComponent<Shadow>();
        buttonShadow.effectColor = new Color(0, 0, 0, 0.5f);
        buttonShadow.effectDistance = new Vector2(2, -2);

        // Add button click handler
        button.onClick.AddListener(() =>
        {
            var instance = scnEditor.instance;
            if (inputField.text.IsNullOrEmpty() || inputField2.text.IsNullOrEmpty())
            {
                instance.ShowNotification(Localization.Get("fill_fields"), Color.red);
            }

            //选中的频率
            var hz = double.Parse(inputField.text);
            int count = int.Parse(inputField2.text);

            var selectedFloor = instance.selectedFloors[0];
            var bpm = selectedFloor.speed * instance.levelData.songSettings.GetFloat("bpm");
            //BPM转为的频率
            var hzFormBPM = bpm / 60;
            // 66.66 > 60 && 66.66 < 120
            Main.Mod.Logger.Log(
                $"[Tone Selector] " +
                $"({hz} > {hzFormBPM} && {hz} < {hzFormBPM * 2}) || ({hzFormBPM} > {hz} && {hzFormBPM / 2} < {hz})");
            if ((hz > hzFormBPM && hz < hzFormBPM * 2) || (hzFormBPM > hz && hzFormBPM / 2 < hz))
            {
                var multiplier = hz / hzFormBPM;
                float dir = selectedFloor.floatDirection;
                if (dir < 0f) dir = 0f;
                Main.Mod.Logger.Log($"[Tone Selector] floor direction: {dir}, hz: {hz}, hzFormBPM: {hzFormBPM}, multiplier: {multiplier}");
                var result = AddSegmentsAsFloor(multiplier, count, dir);
                int baseSeqID = selectedFloor.seqID;
                int shift = result.Count;
                foreach (var evt in instance.events)
                    if (evt.floor > baseSeqID) evt.floor += shift;
                foreach (var dec in instance.decorations)
                    if (dec.floor > baseSeqID) dec.floor += shift;
                var angleData = instance.levelData.angleData;
                if (baseSeqID == angleData.Count)
                    foreach (var angle in result)
                        angleData.Add((float)angle);
                else
                    for (int i = result.Count - 1; i >= 0; i--)
                        angleData.Insert(baseSeqID, (float)result[i]);
                instance.RemakePath();
                if (instance.floors.Count > baseSeqID + result.Count)
                {
                    instance.selectedFloors.Clear();
                    instance.selectedFloors.Add(instance.floors[baseSeqID + result.Count]);
                }
            }
            else
            {
                instance.ShowNotification(Localization.Get("reduce_bpm"));
            }
        });

        #endregion
        #region Toggle Button Click Handler

        // 设置切换按钮的点击事件
        toggleButton.onClick.AddListener(() =>
        {
            isPanelVisible = !isPanelVisible;
            contentContainer.SetActive(isPanelVisible);
            toggleButtonText.text = isPanelVisible ? "▼" : "▶";

            // 隐藏时让背景完全透明且不阻挡点击
            if (panelBackground != null)
            {
                panelBackground.color = isPanelVisible
                    ? new Color(0.15f, 0.15f, 0.15f, 0.2f)
                    : new Color(0, 0, 0, 0);
                panelBackground.raycastTarget = isPanelVisible;
            }
        });

        #endregion

        toneSelectorPanel.SetActive(false);
    }

    public static void UpdateLanguage()
    {
        if (toneSelectorPanel == null) return;

        int lang = Main.Settings.language;
        if (lang == lastLanguage) return;

        lastLanguage = lang;

        // 更新输入框占位符文本
        if (inputPlaceholderText != null)
        {
            inputPlaceholderText.text = Localization.Get("enter_frequency");
        }

        if (inputPlaceholderText2 != null)
        {
            inputPlaceholderText2.text = Localization.Get("enter_count");
        }

        // 更新应用按钮文本
        if (applyButtonText != null)
        {
            applyButtonText.text = Localization.Get("apply_tone");
        }
    }

    public static List<double> AddSegmentsAsFloor(double multiplier = 2, int count = 32, double angleOffset = 0)
    {
        var segments = new List<double>();
        double angle = 180 - 180 / multiplier;
        for (int i = 1; i < count; i++)
        {
            segments.Add(angle * i + angleOffset);
        }
        return segments;
    }
    
    
    public static IEnumerator UpdateDropdownScroll()
    {
        yield return null;
        // 查找 Dropdown List 对象（只在展开时存在）
        var list = GameObject.Find("Dropdown List");
        if (list != null)
        {
            var scrollbar = list.transform.GetChild(1).GetComponent<Scrollbar>();
            // 计算滚动位置：让选中的项目可见
            int totalItems = toneDropdown.options.Count;
            float normalizedPosition = (float)lastDropdownValue / (totalItems - 1);
            scrollbar.value = 1f - normalizedPosition;
        }
    }
}