using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ADOFAI;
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
    private static Dropdown toneDropdown2;
    private static Dropdown easeDropdown;
    private static readonly string[] EaseNames = {
        "Linear", "InSine", "OutSine", "InOutSine", "InQuad", "OutQuad", "InOutQuad",
        "InCubic", "OutCubic", "InOutCubic", "InQuart", "OutQuart", "InOutQuart",
        "InQuint", "OutQuint", "InOutQuint", "InExpo", "OutExpo", "InOutExpo",
        "InCirc", "OutCirc", "InOutCirc", "InBack", "OutBack", "InOutBack",
        "InElastic", "OutElastic", "InOutElastic", "InBounce", "OutBounce"
    };
    private static InputField markerBeatsInputField;
    private static InputField endFreqInputField;
    private static Text titleText;
    private static Text noiseButtonText;
    private static Text glideButtonText;
    private static Text inputPlaceholderTextEnd;
    private static Toggle outerToggle;
    private static Toggle beatsCalcToggle;
    private static Text easeLabelText;
    private static Text outerToggleText;
    private static Text beatsToggleText;
    private static Text startToneLabelText;
    private static Text frequencyLabelText;
    private static Text countLabelText;
    private static Text markerLabelText;
    private static Text endToneLabelText;
    private static Text endFreqLabelText;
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
        rectTransform.anchoredPosition = new Vector2(0, -100); // 相对父控件中心下移 60px（负值向下）
        rectTransform.sizeDelta = new Vector2(325, 380);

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
        toggleButtonRect.anchoredPosition = new Vector2(5, -10);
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

        #region Panel Title

        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(contentContainer.transform, false);
        var titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 1);
        titleRect.anchorMax = new Vector2(0.5f, 1);
        titleRect.pivot = new Vector2(0.5f, 1);
        titleRect.anchoredPosition = new Vector2(0, -10);
        titleRect.sizeDelta = new Vector2(300, 24);

        titleText = titleObj.AddComponent<Text>();
        titleText.text = Localization.Get("tone_selector");
        titleText.font = font;
        titleText.fontSize = 16;
        titleText.fontStyle = FontStyle.Bold;
        titleText.color = new Color(0.85f, 0.9f, 1f, 1f);
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.horizontalOverflow = HorizontalWrapMode.Overflow;
        titleText.verticalOverflow = VerticalWrapMode.Overflow;

        #endregion

        #endregion

        #region Dropdown

        GameObject dropdownObj = new GameObject("ToneDropdown");
        dropdownObj.transform.SetParent(contentContainer.transform, false);
        var dropdownRect = dropdownObj.AddComponent<RectTransform>();
        dropdownRect.anchorMin = new Vector2(0, 1);
        dropdownRect.anchorMax = new Vector2(0, 1);
        dropdownRect.pivot = new Vector2(0, 1);
        dropdownRect.anchoredPosition = new Vector2(12, -96);
        dropdownRect.sizeDelta = new Vector2(150, 32);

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
        templateScrollRect.movementType = ScrollRect.MovementType.Clamped; // 限制滚动范围，不超出底部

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
        templateScrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
        template.SetActive(false);

        // 在所有组件设置完成后，恢复上次选择的值
        if (lastDropdownValue >= toneDropdown.options.Count)
        {
            lastDropdownValue = 0;
        }

        toneDropdown.value = lastDropdownValue;
        toneDropdown.RefreshShownValue(); // 刷新显示的值

        startToneLabelText = CreateFieldLabel(contentContainer.transform, "StartToneLabel", new Vector2(0, 1), new Vector2(12, -78), Localization.Get("start_tone"));

        #endregion

        #endregion

        #region First Input Field (Root Note)

        GameObject inputFieldObj = new GameObject("ToneInput");
        inputFieldObj.transform.SetParent(contentContainer.transform, false);
        var inputRect = inputFieldObj.AddComponent<RectTransform>();
        inputRect.anchorMin = new Vector2(1, 1);
        inputRect.anchorMax = new Vector2(1, 1);
        inputRect.pivot = new Vector2(1, 1);
        inputRect.anchoredPosition = new Vector2(-12, -96);
        inputRect.sizeDelta = new Vector2(150, 32);

        frequencyLabelText = CreateFieldLabel(contentContainer.transform, "FreqLabel", new Vector2(1, 1), new Vector2(-12, -78), Localization.Get("frequency_label"));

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
        inputRect2.anchorMin = new Vector2(0, 1);
        inputRect2.anchorMax = new Vector2(0, 1);
        inputRect2.pivot = new Vector2(0, 1);
        inputRect2.anchoredPosition = new Vector2(12, -216);
        inputRect2.sizeDelta = new Vector2(150, 32);

        countLabelText = CreateFieldLabel(contentContainer.transform, "CountLabel", new Vector2(0, 1), new Vector2(12, -198), Localization.Get("count_label"));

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

        #region Third Input Field (Marker Beats)

        GameObject inputFieldObj3 = new GameObject("MarkerInput");
        inputFieldObj3.transform.SetParent(contentContainer.transform, false);
        var inputRect3 = inputFieldObj3.AddComponent<RectTransform>();
        inputRect3.anchorMin = new Vector2(1, 1);
        inputRect3.anchorMax = new Vector2(1, 1);
        inputRect3.pivot = new Vector2(1, 1);
        inputRect3.anchoredPosition = new Vector2(-12, -216);
        inputRect3.sizeDelta = new Vector2(150, 32);

        markerLabelText = CreateFieldLabel(contentContainer.transform, "MarkerLabel", new Vector2(1, 1), new Vector2(-12, -198), Localization.Get("marker_label"));

        var inputBg3 = inputFieldObj3.AddComponent<Image>();
        inputBg3.color = new Color(0.25f, 0.25f, 0.25f, 1f);

        var inputField3 = inputFieldObj3.AddComponent<InputField>();
        inputField3.contentType = InputField.ContentType.IntegerNumber; // 间隔必须整数
        inputField3.characterLimit = 6;

        GameObject inputText3 = new GameObject("Text");
        inputText3.transform.SetParent(inputFieldObj3.transform, false);
        var inputTextRect3 = inputText3.AddComponent<RectTransform>();
        inputTextRect3.anchorMin = Vector2.zero;
        inputTextRect3.anchorMax = Vector2.one;
        inputTextRect3.offsetMin = new Vector2(10, 0);
        inputTextRect3.offsetMax = new Vector2(-10, 0);

        var inputTextComponent3 = inputText3.AddComponent<Text>();
        inputTextComponent3.font = font;
        inputTextComponent3.fontSize = 16;
        inputTextComponent3.color = Color.white;
        inputTextComponent3.alignment = TextAnchor.MiddleLeft;
        inputTextComponent3.supportRichText = false;
        inputTextComponent3.horizontalOverflow = HorizontalWrapMode.Overflow;
        inputTextComponent3.verticalOverflow = VerticalWrapMode.Overflow;
        inputField3.textComponent = inputTextComponent3;
        inputField3.text = "0";

        GameObject inputPlaceholder3 = new GameObject("Placeholder");
        inputPlaceholder3.transform.SetParent(inputFieldObj3.transform, false);
        var placeholderRect3 = inputPlaceholder3.AddComponent<RectTransform>();
        placeholderRect3.anchorMin = Vector2.zero;
        placeholderRect3.anchorMax = Vector2.one;
        placeholderRect3.offsetMin = new Vector2(10, 0);
        placeholderRect3.offsetMax = new Vector2(-10, 0);

        var placeholderText3 = inputPlaceholder3.AddComponent<Text>();
        placeholderText3.text = Localization.Get("enter_marker_beats");
        placeholderText3.font = font;
        placeholderText3.fontSize = 16;
        placeholderText3.color = new Color(0.5f, 0.5f, 0.5f, 1f);
        placeholderText3.alignment = TextAnchor.MiddleLeft;
        placeholderText3.horizontalOverflow = HorizontalWrapMode.Overflow;
        placeholderText3.verticalOverflow = VerticalWrapMode.Overflow;
        inputField3.placeholder = placeholderText3;

        markerBeatsInputField = inputField3;

        #endregion

        #region End Frequency (滑音终点：第二音调 + 第二频率)

        // 第二音调下拉（滑音终点）
        toneDropdown2 = CreateToneDropdownWidget(contentContainer.transform, new Vector2(12, -156), "ToneDropdown2", null);
        endToneLabelText = CreateFieldLabel(contentContainer.transform, "EndToneLabel", new Vector2(0, 1), new Vector2(12, -138), Localization.Get("end_tone"));

        GameObject inputFieldObj4 = new GameObject("EndFreqInput");
        inputFieldObj4.transform.SetParent(contentContainer.transform, false);
        var inputRect4 = inputFieldObj4.AddComponent<RectTransform>();
        inputRect4.anchorMin = new Vector2(1, 1);
        inputRect4.anchorMax = new Vector2(1, 1);
        inputRect4.pivot = new Vector2(1, 1);
        inputRect4.anchoredPosition = new Vector2(-12, -156);
        inputRect4.sizeDelta = new Vector2(150, 32);

        endFreqLabelText = CreateFieldLabel(contentContainer.transform, "EndFreqLabel", new Vector2(1, 1), new Vector2(-12, -138), Localization.Get("end_freq"));

        var inputBg4 = inputFieldObj4.AddComponent<Image>();
        inputBg4.color = new Color(0.25f, 0.25f, 0.25f, 1f);

        endFreqInputField = inputFieldObj4.AddComponent<InputField>();
        endFreqInputField.contentType = InputField.ContentType.DecimalNumber; // 只允许输入小数和整数
        endFreqInputField.characterLimit = 10;

        GameObject inputText4 = new GameObject("Text");
        inputText4.transform.SetParent(inputFieldObj4.transform, false);
        var inputTextRect4 = inputText4.AddComponent<RectTransform>();
        inputTextRect4.anchorMin = Vector2.zero;
        inputTextRect4.anchorMax = Vector2.one;
        inputTextRect4.offsetMin = new Vector2(10, 0);
        inputTextRect4.offsetMax = new Vector2(-10, 0);

        var inputTextComponent4 = inputText4.AddComponent<Text>();
        inputTextComponent4.font = font;
        inputTextComponent4.fontSize = 16;
        inputTextComponent4.color = Color.white;
        inputTextComponent4.alignment = TextAnchor.MiddleLeft;
        inputTextComponent4.supportRichText = false;
        inputTextComponent4.horizontalOverflow = HorizontalWrapMode.Overflow;
        inputTextComponent4.verticalOverflow = VerticalWrapMode.Overflow;
        endFreqInputField.textComponent = inputTextComponent4;
        endFreqInputField.text = "";

        GameObject inputPlaceholder4 = new GameObject("Placeholder");
        inputPlaceholder4.transform.SetParent(inputFieldObj4.transform, false);
        var placeholderRect4 = inputPlaceholder4.AddComponent<RectTransform>();
        placeholderRect4.anchorMin = Vector2.zero;
        placeholderRect4.anchorMax = Vector2.one;
        placeholderRect4.offsetMin = new Vector2(10, 0);
        placeholderRect4.offsetMax = new Vector2(-10, 0);

        inputPlaceholderTextEnd = inputPlaceholder4.AddComponent<Text>();
        inputPlaceholderTextEnd.text = Localization.Get("enter_end_freq");
        inputPlaceholderTextEnd.font = font;
        inputPlaceholderTextEnd.fontSize = 16;
        inputPlaceholderTextEnd.color = new Color(0.5f, 0.5f, 0.5f, 1f);
        inputPlaceholderTextEnd.alignment = TextAnchor.MiddleLeft;
        inputPlaceholderTextEnd.horizontalOverflow = HorizontalWrapMode.Overflow;
        inputPlaceholderTextEnd.verticalOverflow = VerticalWrapMode.Overflow;
        endFreqInputField.placeholder = inputPlaceholderTextEnd;

        // 第二音调下拉：完全复制第一个下拉的逻辑（记录位置 + 选择强制刷新 + 同步频率）
        if (lastDropdownValue2 >= toneDropdown2.options.Count) lastDropdownValue2 = 0;
        toneDropdown2.value = lastDropdownValue2;
        toneDropdown2.RefreshShownValue();

        // 监听下拉菜单值变化，保存选择（同第一个）
        toneDropdown2.onValueChanged.AddListener(value =>
        {
            lastDropdownValue2 = value;
        });

        // 选择时强制刷新显示 + 同步到第二频率输入框（同第一个）
        toneDropdown2.onValueChanged.AddListener(value =>
        {
            toneDropdown2.value = value;
            if (endFreqInputField != null && toneDropdown2.options.Count > value)
                endFreqInputField.text = ToneInfo.allTones[toneDropdown2.options[value].text].Item2.ToString();
        });

        #endregion

        #region Apply Button

        GameObject buttonObj = new GameObject("ApplyButton");
        buttonObj.transform.SetParent(contentContainer.transform, false);
        var buttonRect = buttonObj.AddComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0, 0);
        buttonRect.anchorMax = new Vector2(0.333f, 0);
        buttonRect.pivot = new Vector2(0.5f, 0);
        buttonRect.anchoredPosition = Vector2.zero;
        buttonRect.offsetMin = new Vector2(12, 12);
        buttonRect.offsetMax = new Vector2(-6, 52);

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
            // 频率/数量解析：空、非法或频率≤0 时提示并中止，避免除零产生 NaN/Infinity
            if (!double.TryParse(inputField.text, out double hz) || hz <= 0 ||
                !double.TryParse(inputField2.text, out double countVal))
            {
                instance.ShowNotification(Localization.Get("fill_fields"), Color.red);
                return;
            }

            double markerBeats = 0;
            if (markerBeatsInputField != null && !markerBeatsInputField.text.IsNullOrEmpty())
            {
                double.TryParse(markerBeatsInputField.text, out markerBeats);
                if (markerBeats > 0 && markerBeats < 1) markerBeats = 1; // 间隔不小于1
                if (markerBeats > 0) markerBeats = Math.Round(markerBeats); // 必须整数
            }
            bool outer = outerToggle != null && outerToggle.isOn;
            bool byBeats = beatsCalcToggle != null && beatsCalcToggle.isOn;
            bool autoSpeed = true; // 自动变速始终启用

            var selectedFloor = instance.selectedFloors[0];
            var bpm = selectedFloor.speed * instance.levelData.songSettings.GetFloat("bpm");
            //BPM转为的频率
            var hzFormBPM = bpm / 60;
            // 66.66 > 60 && 66.66 < 120
            // 去除 if-else 限制：无论频率是否在 BPM 合理范围内，都生成标记并自动变速（SetSpeed 使 BPM 与频率匹配）
            var multiplier = hz / hzFormBPM;
            double bpmFactor = Math.Pow(2, Math.Floor(Math.Log(multiplier, 2)));
            float dir = selectedFloor.floatDirection;
            if (dir < 0f) dir = 0f;
            // 角度用变速后的有效倍率计算（CLI 段1 式），保证音调精确 = 输入频率
            double segAngle = outer ? 180 - 360 * hzFormBPM * bpmFactor / hz
                                    : 180 - 180 * hzFormBPM * bpmFactor / hz;
            double tileBeats = FreqTrackLogic.TileBeats(0, segAngle); // 每块拍数
            int count;
            if (byBeats)
            {
                // 按拍子数计算：输入为拍数（不小于0.5），换算成块数（四舍五入使段总拍最接近输入）
                double beats = Math.Max(countVal, 0.5);
                count = tileBeats > 0.00001 ? Math.Max(2, (int)Math.Round(beats / tileBeats) + 1) : 1;
            }
            else
            {
                count = Math.Max(1, (int)Math.Round(countVal));
            }
            var stamps = new List<FreqTrackLogic.MarkerStamp>();
            var result = AddSegmentsAsFloor(multiplier, count, dir, markerBeats, outer, stamps);
            int baseSeqID = selectedFloor.seqID;
            // 自动变速：BPM = hz×60×每块拍数（外圈tileBeats天然2倍→newBpm为内圈2倍，显示BPM内外圈一致、频率=输入）
            double newBpm = hz * 60.0 * tileBeats;
            double displayBpm = tileBeats > 0.00001 ? newBpm / tileBeats : 0;   // 游戏实际BPM(每块拍数换算)
            double pitchHz = displayBpm / 60.0;                                  // 频率 = 显示BPM/60（每秒块数）
            Log(
                $"[Tone Selector] Apply 外圈={outer} 拍数模式={byBeats}\n" +
                $"  输入: hz={hz:F3}, 数量/拍数={countVal}, 标记间隔={markerBeats}\n" +
                $"  BPM: 当前={bpm:F1}, hzFormBPM={hzFormBPM:F4}, multiplier={multiplier:F4}, bf={bpmFactor:F0}, dir={dir}\n" +
                $"  角度: segAngle={segAngle:F2}°, 每块拍数={tileBeats:F4}\n" +
                $"  块数: count={count}, 期望拍数={(byBeats ? Math.Max(countVal, 0.5) : 0):F2}, 段总拍≈{(count - 1) * tileBeats:F3}\n" +
                $"  变速: newBpm={newBpm:F0}, 游戏实际BPM={displayBpm:F1}, 频率≈{pitchHz:F3}Hz (输入{hz:F3})");
            {
                AddSpeedEvent(instance, baseSeqID, newBpm);
            }
            if (stamps.Count > 0)
                ReportStampsToLog(stamps, newBpm, "Apply", markerBeats);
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
        });

        #endregion
        #region Noise Button

        GameObject noiseButtonObj = new GameObject("NoiseButton");
        noiseButtonObj.transform.SetParent(contentContainer.transform, false);
        var noiseButtonRect = noiseButtonObj.AddComponent<RectTransform>();
        noiseButtonRect.anchorMin = new Vector2(0.667f, 0);
        noiseButtonRect.anchorMax = new Vector2(1, 0);
        noiseButtonRect.pivot = new Vector2(0.5f, 0);
        noiseButtonRect.anchoredPosition = Vector2.zero;
        noiseButtonRect.offsetMin = new Vector2(6, 12);
        noiseButtonRect.offsetMax = new Vector2(-12, 52);

        var noiseButtonBg = noiseButtonObj.AddComponent<Image>();
        noiseButtonBg.color = new Color(0.55f, 0.35f, 0.15f, 1f); // 橙色，区分应用按钮

        var noiseButton = noiseButtonObj.AddComponent<Button>();
        noiseButton.targetGraphic = noiseButtonBg;

        var noiseColors = noiseButton.colors;
        noiseColors.normalColor = new Color(0.55f, 0.35f, 0.15f, 1f);
        noiseColors.highlightedColor = new Color(0.65f, 0.45f, 0.25f, 1f);
        noiseColors.pressedColor = new Color(0.45f, 0.3f, 0.12f, 1f);
        noiseButton.colors = noiseColors;

        GameObject noiseButtonLabel = new GameObject("Text");
        noiseButtonLabel.transform.SetParent(noiseButtonObj.transform, false);
        var noiseButtonLabelRect = noiseButtonLabel.AddComponent<RectTransform>();
        noiseButtonLabelRect.anchorMin = Vector2.zero;
        noiseButtonLabelRect.anchorMax = Vector2.one;
        noiseButtonLabelRect.sizeDelta = Vector2.zero;

        noiseButtonText = noiseButtonLabel.AddComponent<Text>();
        noiseButtonText.text = Localization.Get("generate_noise");
        noiseButtonText.font = font;
        noiseButtonText.fontSize = 16;
        noiseButtonText.fontStyle = FontStyle.Bold;
        noiseButtonText.color = Color.white;
        noiseButtonText.alignment = TextAnchor.MiddleCenter;
        noiseButtonText.horizontalOverflow = HorizontalWrapMode.Overflow;
        noiseButtonText.verticalOverflow = VerticalWrapMode.Overflow;

        var noiseButtonShadow = noiseButtonLabel.AddComponent<Shadow>();
        noiseButtonShadow.effectColor = new Color(0, 0, 0, 0.5f);
        noiseButtonShadow.effectDistance = new Vector2(2, -2);

        // 噪音生成：按第一频率的基准角度，每块随机 ±90° 生成一段噪音
        noiseButton.onClick.AddListener(() =>
        {
            var instance = scnEditor.instance;
            // 频率/数量解析：空、非法或频率≤0 时提示并中止，避免除零产生 NaN/Infinity
            if (!double.TryParse(inputField.text, out double hz) || hz <= 0 ||
                !double.TryParse(inputField2.text, out double countVal))
            {
                instance.ShowNotification(Localization.Get("fill_fields"), Color.red);
                return;
            }

            var selectedFloor = instance.selectedFloors[0];
            var bpm = selectedFloor.speed * instance.levelData.songSettings.GetFloat("bpm");
            var hzFormBPM = bpm / 60;
            var multiplier = hz / hzFormBPM;
            double bpmFactor = Math.Pow(2, Math.Floor(Math.Log(multiplier, 2)));
            float dir = selectedFloor.floatDirection;
            if (dir < 0f) dir = 0f;

            bool outer = outerToggle != null && outerToggle.isOn;
            bool byBeats = beatsCalcToggle != null && beatsCalcToggle.isOn;
            // 角度用变速后的有效倍率计算（CLI 段1 式），保证音调精确 = 输入频率
            double segAngle = outer ? 180 - 360 * hzFormBPM * bpmFactor / hz
                                    : 180 - 180 * hzFormBPM * bpmFactor / hz; // 第一频率对应的基准角度
            double tileBeats = FreqTrackLogic.TileBeats(0, segAngle); // 每块拍数
            int count;
            if (byBeats)
            {
                // 按拍子数计算：输入为拍数（不小于0.5），换算成块数（四舍五入使段总拍最接近输入）
                double beats = Math.Max(countVal, 0.5);
                count = tileBeats > 0.00001 ? Math.Max(2, (int)Math.Round(beats / tileBeats) + 1) : 1;
            }
            else
            {
                count = Math.Max(1, (int)Math.Round(countVal));
            }
            var result = GenerateNoiseSegment(segAngle, count, dir);

            int baseSeqID = selectedFloor.seqID;
            // 自动变速：BPM = hz×60×每块拍数（外圈tileBeats天然2倍→newBpm为内圈2倍，显示BPM内外圈一致、频率=输入）
            double newBpm = hz * 60.0 * tileBeats;
            double displayBpm = tileBeats > 0.00001 ? newBpm / tileBeats : 0;   // 游戏实际BPM(每块拍数换算)
            double pitchHz = displayBpm / 60.0;                                  // 频率 = 显示BPM/60（每秒块数）
            Log(
                $"[Tone Selector] Noise 外圈={outer} 拍数模式={byBeats}\n" +
                $"  输入: hz={hz:F3}, 数量/拍数={countVal}, 标记间隔=0\n" +
                $"  BPM: 当前={bpm:F1}, hzFormBPM={hzFormBPM:F4}, multiplier={multiplier:F4}, bf={bpmFactor:F0}, dir={dir}\n" +
                $"  角度: segAngle={segAngle:F2}°, 每块拍数={tileBeats:F4}\n" +
                $"  块数: count={count}, 期望拍数={(byBeats ? Math.Max(countVal, 0.5) : 0):F2}, 段总拍≈{(count - 1) * tileBeats:F3}\n" +
                $"  变速: newBpm={newBpm:F0}, 游戏实际BPM={displayBpm:F1}, 频率≈{pitchHz:F3}Hz (输入{hz:F3})");
            {
                AddSpeedEvent(instance, baseSeqID, newBpm);
            }
            int shift = result.Count;
            foreach (var evt in instance.events)
                if (evt.floor > baseSeqID) evt.floor += shift;
            foreach (var dec in instance.decorations)
                if (dec.floor > baseSeqID) dec.floor += shift;
            var angleData = instance.levelData.angleData;
            if (baseSeqID == angleData.Count)
                foreach (var a in result) angleData.Add((float)a);
            else
                for (int i = result.Count - 1; i >= 0; i--)
                    angleData.Insert(baseSeqID, (float)result[i]);
            instance.RemakePath();
        });

        #endregion
        #region Glide Button (滑音)

        GameObject glideButtonObj = new GameObject("GlideButton");
        glideButtonObj.transform.SetParent(contentContainer.transform, false);
        var glideButtonRect = glideButtonObj.AddComponent<RectTransform>();
        glideButtonRect.anchorMin = new Vector2(0.333f, 0);
        glideButtonRect.anchorMax = new Vector2(0.667f, 0);
        glideButtonRect.pivot = new Vector2(0.5f, 0);
        glideButtonRect.anchoredPosition = Vector2.zero;
        glideButtonRect.offsetMin = new Vector2(6, 12);
        glideButtonRect.offsetMax = new Vector2(-6, 52);

        var glideButtonBg = glideButtonObj.AddComponent<Image>();
        glideButtonBg.color = new Color(0.35f, 0.45f, 0.75f, 1f); // 蓝紫色，区分滑音

        var glideButton = glideButtonObj.AddComponent<Button>();
        glideButton.targetGraphic = glideButtonBg;

        var glideColors = glideButton.colors;
        glideColors.normalColor = new Color(0.35f, 0.45f, 0.75f, 1f);
        glideColors.highlightedColor = new Color(0.45f, 0.55f, 0.85f, 1f);
        glideColors.pressedColor = new Color(0.25f, 0.35f, 0.6f, 1f);
        glideButton.colors = glideColors;

        GameObject glideButtonLabel = new GameObject("Text");
        glideButtonLabel.transform.SetParent(glideButtonObj.transform, false);
        var glideButtonLabelRect = glideButtonLabel.AddComponent<RectTransform>();
        glideButtonLabelRect.anchorMin = Vector2.zero;
        glideButtonLabelRect.anchorMax = Vector2.one;
        glideButtonLabelRect.sizeDelta = Vector2.zero;

        glideButtonText = glideButtonLabel.AddComponent<Text>();
        glideButtonText.text = Localization.Get("generate_glide");
        glideButtonText.font = font;
        glideButtonText.fontSize = 16;
        glideButtonText.fontStyle = FontStyle.Bold;
        glideButtonText.color = Color.white;
        glideButtonText.alignment = TextAnchor.MiddleCenter;
        glideButtonText.horizontalOverflow = HorizontalWrapMode.Overflow;
        glideButtonText.verticalOverflow = VerticalWrapMode.Overflow;

        var glideButtonShadow = glideButtonLabel.AddComponent<Shadow>();
        glideButtonShadow.effectColor = new Color(0, 0, 0, 0.5f);
        glideButtonShadow.effectDistance = new Vector2(2, -2);

        // 滑音生成：从第一频率(起点)滑到第二频率(终点)，按时长渐变；Count 输入框作为时长(秒)
        glideButton.onClick.AddListener(() =>
        {
            var instance = scnEditor.instance;
            // 起始频率解析：空、非法或≤0 时提示并中止
            if (!double.TryParse(inputField.text, out double startHz) || startHz <= 0)
            {
                instance.ShowNotification(Localization.Get("fill_fields"), Color.red);
                return;
            }

            double endHz = startHz;
            // 终点频率：优先取终点频率输入框；为空时兜底从第二音调下拉当前选中项读取
            bool hasEnd = endFreqInputField != null && !endFreqInputField.text.IsNullOrEmpty()
                          && double.TryParse(endFreqInputField.text, out endHz);
            if (!hasEnd && toneDropdown2 != null && toneDropdown2.options.Count > toneDropdown2.value)
                hasEnd = double.TryParse(ToneInfo.allTones[toneDropdown2.options[toneDropdown2.value].text].Item2.ToString(), out endHz);
            if (!hasEnd || endHz <= 0)
            {
                instance.ShowNotification(Localization.Get("fill_end_freq"), Color.red);
                return;
            }
            double countVal = 0;
            double.TryParse(inputField2.text, out countVal); // 固定数量=目标块数 / 拍数=目标拍数
            if (countVal <= 0) countVal = 32; // Count 空/0 时默认 32（否则会只生成极少块）
            bool byBeats = beatsCalcToggle != null && beatsCalcToggle.isOn;
            double markerBeats = 0;
            if (markerBeatsInputField != null && !markerBeatsInputField.text.IsNullOrEmpty())
            {
                double.TryParse(markerBeatsInputField.text, out markerBeats);
                if (markerBeats > 0 && markerBeats < 1) markerBeats = 1;
                if (markerBeats > 0) markerBeats = Math.Round(markerBeats);
            }
            bool outer = outerToggle != null && outerToggle.isOn;

            var selectedFloor = instance.selectedFloors[0];
            var bpm = selectedFloor.speed * instance.levelData.songSettings.GetFloat("bpm");
            var hzFormBPM = bpm / 60;
            float dir = selectedFloor.floatDirection;
            if (dir < 0f) dir = 0f;

            // 变速系数：按两端较低频率折叠（CLI glide 式）
            double minF = Math.Min(startHz, endHz);
            int ln = (int)Math.Floor(Math.Log(minF / hzFormBPM, 2));
            double bpmFactor = Math.Pow(2, ln);

            // 总砖块数按固定数量/拍子数安排：拍数模式→生成到目标拍数；固定数量→生成到目标块数
            // 缓速函数：easeDropdown 选择（0-29），频率 Hz 线性 + 缓速曲线
            int easeType = easeDropdown != null ? easeDropdown.value : 0;
            var stamps = new List<FreqTrackLogic.MarkerStamp>();
            List<double> result;
            if (byBeats)
                result = FreqTrackLogic.AddSegmentsAsFloorGlideDur(startHz, endHz, 1e9, hzFormBPM, bpmFactor, outer, dir, markerBeats, stamps, Math.Max(countVal, 0.05), 0, easeType);
            else
                result = FreqTrackLogic.AddSegmentsAsFloorGlideDur(startHz, endHz, 1e9, hzFormBPM, bpmFactor, outer, dir, markerBeats, stamps, 0, Math.Max(1, (int)Math.Round(countVal)), easeType);

            int baseSeqID = selectedFloor.seqID;
            // CLI glide 变速：BPM = 当前×bf×(外圈×2)
            double newBpm = bpm * bpmFactor * (outer ? 2 : 1);
            AddSpeedEvent(instance, baseSeqID, newBpm);

            string easeName = (easeDropdown != null && easeDropdown.value < EaseNames.Length) ? EaseNames[easeDropdown.value] : "Linear";
            Log($"[Tone Selector] Glide 滑音 外圈={outer} 拍数模式={byBeats} 缓速={easeName}\n" +
                $"  输入: 起始Hz={startHz:F3}, 终点Hz={endHz:F3}, 数量/拍数={countVal}, 标记间隔={markerBeats}\n" +
                $"  BPM: 当前={bpm:F1}, bf={bpmFactor:F0}, newBpm={newBpm:F0}, dir={dir}\n" +
                $"  生成: 块数={result.Count}");
            if (stamps.Count > 0)
                ReportStampsToLog(stamps, newBpm, "Glide", markerBeats);

            int shift = result.Count;
            foreach (var evt in instance.events)
                if (evt.floor > baseSeqID) evt.floor += shift;
            foreach (var dec in instance.decorations)
                if (dec.floor > baseSeqID) dec.floor += shift;
            var angleData = instance.levelData.angleData;
            if (baseSeqID == angleData.Count)
                foreach (var a in result) angleData.Add((float)a);
            else
                for (int i = result.Count - 1; i >= 0; i--)
                    angleData.Insert(baseSeqID, (float)result[i]);
            instance.RemakePath();
        });

        #endregion
        #region Ease Selector (滑音缓速)

        easeDropdown = CreateStringDropdownWidget(contentContainer.transform, new Vector2(12, -276), "EaseDropdown", EaseNames, lastEaseValue, v => lastEaseValue = v);
        easeLabelText = CreateFieldLabel(contentContainer.transform, "EaseLabel", new Vector2(0, 1), new Vector2(12, -258), Localization.Get("ease_label"));

        #endregion
        #region Option Toggles (Outer/BeatsCalc/AutoSpeed)

        outerToggle = CreateToggle(contentContainer.transform, "OuterToggle", new Vector2(12, -40), Localization.Get("outer_toggle"), false);
        beatsCalcToggle = CreateToggle(contentContainer.transform, "BeatsToggle", new Vector2(163, -40), Localization.Get("beats_toggle"), false);
        outerToggleText = outerToggle.GetComponentInChildren<Text>();
        beatsToggleText = beatsCalcToggle.GetComponentInChildren<Text>();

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

        // 打印面板布局 ASCII 预览图（便于核对排版）
        Log(
            "┌───── FreqTrack 面板布局 (340x380, 中心偏下) ─────┐\n" +
            "│  y=-10   [▼] Tone Selector 音调选择器\n" +
            "│  y=-38   Start Tone 起始音调      Frequency 频率\n" +
            "│  y=-56   ┌Tone1 ▾┐               ┌Freq1    ┐\n" +
            "│  y=-98   End Tone 滑音终点       End Freq 终点Hz\n" +
            "│  y=-116  ┌Tone2 ▾┐               ┌EndFreq  ┐\n" +
            "│  y=-158  Count 数量               Marker 标记\n" +
            "│  y=-176  ┌Count   ┐               ┌Marker   ┐\n" +
            "│  y=-218  Ease 缓速\n" +
            "│  y=-236  ┌Ease ▾ (Linear...)\n" +
            "│  y=-290  [ ]Outer 外圈   [ ]Beats 拍数\n" +
            "│  底部     ┌Apply┐  ┌Glide┐  ┌Noise┐\n" +
            "└────────────────────────────────────────┘");

        // 提高 UI 像素密度（Canvas.referencePixelsPerUnit），尝试缓解大字号文字模糊
        // 注：Unity 的 Text/Font 无 dynamicPixelsPerUnit，Canvas.referencePixelsPerUnit 是可调的像素密度参数
        var panelCanvas = toneSelectorPanel.GetComponentInParent<Canvas>();
        if (panelCanvas != null)
        {
            panelCanvas.referencePixelsPerUnit = Mathf.Max(panelCanvas.referencePixelsPerUnit, 200f);
        }

        // 面板创建完成后应用当前语言的思源字体
        RefreshAllFonts();

        toneSelectorPanel.SetActive(false);
    }

    public static void UpdateLanguage()
    {
        if (toneSelectorPanel == null) return;

        int lang = Main.Settings.language;
        if (lang == lastLanguage) return;

        lastLanguage = lang;

        // 切换语言时同步切换思源字体（英文 SourceSans3 / 中文 SourceHanSansSC）
        RefreshAllFonts();

        // 更新输入框占位符文本
        if (inputPlaceholderText != null)
        {
            inputPlaceholderText.text = Localization.Get("enter_frequency");
        }

        if (inputPlaceholderText2 != null)
        {
            inputPlaceholderText2.text = Localization.Get("enter_count");
        }

        // 更新标记间隔占位符
        if (markerBeatsInputField != null && markerBeatsInputField.placeholder is Text markerPlaceholder)
        {
            markerPlaceholder.text = Localization.Get("enter_marker_beats");
        }

        // 更新标题
        if (titleText != null)
        {
            titleText.text = Localization.Get("tone_selector");
        }

        // 更新应用按钮文本
        if (applyButtonText != null)
        {
            applyButtonText.text = Localization.Get("apply_tone");
        }

        // 更新噪音按钮文本
        if (noiseButtonText != null)
        {
            noiseButtonText.text = Localization.Get("generate_noise");
        }

        // 更新滑音按钮文本
        if (glideButtonText != null)
        {
            glideButtonText.text = Localization.Get("generate_glide");
        }

        // 更新终点频率占位符
        if (inputPlaceholderTextEnd != null)
        {
            inputPlaceholderTextEnd.text = Localization.Get("enter_end_freq");
        }

        // 更新滑音缓速标签
        if (easeLabelText != null)
        {
            easeLabelText.text = Localization.Get("ease_label");
        }

        // 更新外圈/拍数 toggle 标签
        if (outerToggleText != null)
        {
            outerToggleText.text = Localization.Get("outer_toggle");
        }

        if (beatsToggleText != null)
        {
            beatsToggleText.text = Localization.Get("beats_toggle");
        }

        // 更新各字段标签（起始/终点音调、频率、数量、插入拍间隔）
        if (startToneLabelText != null) startToneLabelText.text = Localization.Get("start_tone");
        if (frequencyLabelText != null) frequencyLabelText.text = Localization.Get("frequency_label");
        if (endToneLabelText != null) endToneLabelText.text = Localization.Get("end_tone");
        if (endFreqLabelText != null) endFreqLabelText.text = Localization.Get("end_freq");
        if (countLabelText != null) countLabelText.text = Localization.Get("count_label");
        if (markerLabelText != null) markerLabelText.text = Localization.Get("marker_label");
    }

    // 受开关控制的日志输出（Settings.enableFreqTrackLogs），关闭时静默
    public static void Log(string message)
    {
        if (Main.Settings == null || !Main.Settings.enableFreqTrackLogs) return;
        Main.Mod.Logger.Log(message);
    }

    // 按当前语言加载思源字体（英文 SourceSans3 / 中文 SourceHanSansSC），失败时回退游戏默认字体
    private static Font LoadSourceHanFont()
    {
        string path = Main.Settings.language == 1
            ? "sourcehansans/chinesesimplified/SourceHanSansSC-Normal"
            : "sourcehansans/latin/SourceSans3-Normal";
        var loaded = Resources.Load<Font>(path);
        return loaded != null ? loaded : RDString.fontData.font;
    }

    // 将当前语言字体应用到面板所有 Text（面板创建后 / 切换语言时调用）
    private static void RefreshAllFonts()
    {
        if (toneSelectorPanel == null) return;
        var f = LoadSourceHanFont();
        font = f;
        foreach (var t in toneSelectorPanel.GetComponentsInChildren<Text>(true))
            t.font = f;
    }

    public static List<double> AddSegmentsAsFloor(double multiplier = 2, int count = 32, double angleOffset = 0, double intervalBeats = 0, bool outer = false, List<FreqTrackLogic.MarkerStamp>? markers = null)
    {
        // 委托到统一逻辑（FreqTrackLogic.cs 同步版，支持跳变标记拍）
        // 角度用变速后的有效倍率（bpmFactor 折叠），与 UI segAngle 一致，保证音调精确匹配输入
        double bpmFactor = Math.Pow(2, Math.Floor(Math.Log(multiplier, 2)));
        double angle = outer ? 180 - 360 * bpmFactor / multiplier : 180 - 180 * bpmFactor / multiplier;
        if (intervalBeats > 0)
            return FreqTrackLogic.AddSegmentsAsFloorBeatGrid(angle, count, angleOffset, intervalBeats, markers);
        return FreqTrackLogic.AddSegmentsAsFloor(angle, count, angleOffset, 0);
    }

    // 标记时间戳逐差对比：每个标记 target 的累计拍位（秒 = 拍×60/BPM），相邻相减定位间隔异常
    // 异常判定：与期望间隔偏差 >0.5 拍
    private static void ReportStampsToLog(List<FreqTrackLogic.MarkerStamp> markers, double bpm, string label, double expectBeats)
    {
        if (markers == null || markers.Count == 0) return;
        double spb = 60.0 / bpm;
        Log($"[标记时间戳] {label}: {markers.Count} 个标记, 逐差对比 (期望间隔 {expectBeats:F1} 拍 ≈ {expectBeats * spb:F3}s)");
        double prev = 0;
        int bad = 0;
        for (int k = 0; k < markers.Count; k++)
        {
            var m = markers[k];
            double pos = m.Beat;
            double gap = k == 0 ? pos : pos - prev;
            bool isBad = k > 0 && Math.Abs(gap - expectBeats) > 0.5;
            if (isBad) bad++;
            Log($"  #{k + 1,3} floor={m.Floor,4} 拍位={pos,7:F3} 秒={m.Beat * spb,7:F3} 差={gap,6:F3}{(isBad ? " ⚠" : "")}");
            prev = pos;
        }
        Log($"  ... 偏离期望>0.5拍 共 {bad} 组");
    }

    // 创建一个带复选框和标签的 Toggle
    private static Toggle CreateToggle(Transform parent, string name, Vector2 pos, string label, bool defVal)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(150, 28);

        var img = go.AddComponent<Image>();
        img.color = new Color(0.22f, 0.22f, 0.22f, 1f);
        var tgl = go.AddComponent<Toggle>();
        tgl.targetGraphic = img;

        var check = new GameObject("Checkmark");
        check.transform.SetParent(go.transform, false);
        var crt = check.AddComponent<RectTransform>();
        crt.anchorMin = new Vector2(0, 0.5f);
        crt.anchorMax = new Vector2(0, 0.5f);
        crt.pivot = new Vector2(0.5f, 0.5f);
        crt.anchoredPosition = new Vector2(13, 0);
        crt.sizeDelta = new Vector2(18, 18);
        var cimg = check.AddComponent<Image>();
        cimg.color = new Color(0.35f, 0.8f, 0.5f, 1f);
        tgl.graphic = cimg;

        var lgo = new GameObject("Label");
        lgo.transform.SetParent(go.transform, false);
        var lrt = lgo.AddComponent<RectTransform>();
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.offsetMin = new Vector2(30, 0);
        lrt.offsetMax = new Vector2(-4, 0);
        var lbl = lgo.AddComponent<Text>();
        lbl.text = label;
        lbl.font = font;
        lbl.fontSize = 13;
        lbl.color = Color.white;
        lbl.alignment = TextAnchor.MiddleLeft;
        lbl.horizontalOverflow = HorizontalWrapMode.Overflow;
        lbl.verticalOverflow = VerticalWrapMode.Overflow;

        tgl.isOn = defVal;
        return tgl;
    }

    // 为输入框创建上方说明标签
    private static Text CreateFieldLabel(Transform parent, string name, Vector2 anchor, Vector2 pos, string text)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(150, 14);
        var lbl = go.AddComponent<Text>();
        lbl.text = text;
        lbl.font = font;
        lbl.fontSize = 13;
        lbl.fontStyle = FontStyle.Bold;
        lbl.color = Color.white;
        lbl.alignment = TextAnchor.MiddleLeft;
        lbl.horizontalOverflow = HorizontalWrapMode.Overflow;
        lbl.verticalOverflow = VerticalWrapMode.Overflow;
        // 阴影提升清晰度
        var shadow = go.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.6f);
        shadow.effectDistance = new Vector2(1, -1);
        return lbl;
    }

    // 创建音调下拉选择器（复用：第二/滑音终点频率），选中项同步到 syncField
    private static Dropdown CreateToneDropdownWidget(Transform parent, Vector2 pos, string name, InputField syncField)
    {
        GameObject dropdownObj = new GameObject(name);
        dropdownObj.transform.SetParent(parent, false);
        var dropdownRect = dropdownObj.AddComponent<RectTransform>();
        dropdownRect.anchorMin = new Vector2(0, 1);
        dropdownRect.anchorMax = new Vector2(0, 1);
        dropdownRect.pivot = new Vector2(0, 1);
        dropdownRect.anchoredPosition = pos;
        dropdownRect.sizeDelta = new Vector2(150, 32);

        var dd = dropdownObj.AddComponent<Dropdown>();
        dd.options.Clear();
        dd.options.AddRange(ToneInfo.allTones.Select(x => new Dropdown.OptionData(x.Key)));
        dd.onValueChanged.AddListener(value =>
        {
            if (syncField != null && dd.options.Count > value)
                syncField.text = ToneInfo.allTones[dd.options[value].text].Item2.ToString();
        });

        var bg = dropdownObj.AddComponent<Image>();
        bg.color = new Color(0.25f, 0.25f, 0.25f, 1f);

        // Label
        GameObject lbl = new GameObject("Label");
        lbl.transform.SetParent(dropdownObj.transform, false);
        var lr = lbl.AddComponent<RectTransform>();
        lr.anchorMin = Vector2.zero;
        lr.anchorMax = Vector2.one;
        lr.offsetMin = new Vector2(10, 0);
        lr.offsetMax = new Vector2(-25, 0);
        var lt = lbl.AddComponent<Text>();
        lt.text = "Major";
        lt.font = font;
        lt.fontSize = 16;
        lt.color = Color.white;
        lt.alignment = TextAnchor.MiddleLeft;
        lt.horizontalOverflow = HorizontalWrapMode.Overflow;
        lt.verticalOverflow = VerticalWrapMode.Overflow;
        dd.captionText = lt;

        // Arrow
        GameObject arw = new GameObject("Arrow");
        arw.transform.SetParent(dropdownObj.transform, false);
        var ar = arw.AddComponent<RectTransform>();
        ar.anchorMin = new Vector2(1, 0);
        ar.anchorMax = new Vector2(1, 1);
        ar.pivot = new Vector2(1, 0.5f);
        ar.sizeDelta = new Vector2(20, 0);
        var at = arw.AddComponent<Text>();
        at.text = "▼";
        at.font = font;
        at.fontSize = 14;
        at.color = Color.white;
        at.alignment = TextAnchor.MiddleCenter;
        at.horizontalOverflow = HorizontalWrapMode.Overflow;
        at.verticalOverflow = VerticalWrapMode.Overflow;

        // Template
        GameObject template = new GameObject("Template");
        template.transform.SetParent(dropdownObj.transform, false);
        var tr = template.AddComponent<RectTransform>();
        tr.anchorMin = new Vector2(0, 0);
        tr.anchorMax = new Vector2(1, 0);
        tr.pivot = new Vector2(0.5f, 1);
        tr.anchoredPosition = new Vector2(0, 2);
        tr.sizeDelta = new Vector2(0, 120);
        var tbg = template.AddComponent<Image>();
        tbg.color = new Color(0.25f, 0.25f, 0.25f, 0f);
        var sr = template.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.movementType = ScrollRect.MovementType.Clamped; // 限制滚动范围，不超出底部

        GameObject viewport = new GameObject("Viewport");
        viewport.transform.SetParent(template.transform, false);
        var vr = viewport.AddComponent<RectTransform>();
        vr.anchorMin = Vector2.zero;
        vr.anchorMax = Vector2.one;
        vr.sizeDelta = Vector2.zero;
        viewport.AddComponent<Mask>();
        var vi = viewport.AddComponent<Image>();
        vi.color = new Color(0.25f, 0.25f, 0.25f, 1f);

        GameObject content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        var cr = content.AddComponent<RectTransform>();
        cr.anchorMin = new Vector2(0, 1);
        cr.anchorMax = new Vector2(1, 1);
        cr.pivot = new Vector2(0.5f, 1);
        cr.anchoredPosition = Vector2.zero;
        cr.sizeDelta = new Vector2(0, 120);

        // Scrollbar（隐藏）
        GameObject scrollbar = new GameObject("Scrollbar");
        scrollbar.transform.SetParent(template.transform, false);
        var sbr = scrollbar.AddComponent<RectTransform>();
        sbr.anchorMin = new Vector2(1, 0);
        sbr.anchorMax = new Vector2(1, 1);
        sbr.pivot = new Vector2(1, 1);
        sbr.sizeDelta = new Vector2(15, 0);
        sbr.localScale = new Vector3(0, 1, 1);
        var sbi = scrollbar.AddComponent<Image>();
        sbi.color = new Color(0.15f, 0.15f, 0.15f, 0f);
        var sb = scrollbar.AddComponent<Scrollbar>();
        sb.direction = Scrollbar.Direction.BottomToTop;
        GameObject slidingArea = new GameObject("Sliding Area");
        slidingArea.transform.SetParent(scrollbar.transform, false);
        var sar = slidingArea.AddComponent<RectTransform>();
        sar.anchorMin = Vector2.zero;
        sar.anchorMax = Vector2.one;
        sar.offsetMin = new Vector2(2, 2);
        sar.offsetMax = new Vector2(-2, -2);
        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(slidingArea.transform, false);
        var hr = handle.AddComponent<RectTransform>();
        hr.anchorMin = Vector2.zero;
        hr.anchorMax = Vector2.one;
        hr.sizeDelta = Vector2.zero;
        var hi = handle.AddComponent<Image>();
        hi.color = new Color(0.5f, 0.5f, 0.5f, 0f);
        sb.handleRect = hr;
        sb.targetGraphic = hi;

        GameObject item = new GameObject("Item");
        item.transform.SetParent(content.transform, false);
        var ir = item.AddComponent<RectTransform>();
        ir.anchorMin = new Vector2(0, 1);
        ir.anchorMax = new Vector2(1, 1);
        ir.pivot = new Vector2(0.5f, 1);
        ir.sizeDelta = new Vector2(0, 30);
        var ib = item.AddComponent<Image>();
        ib.color = new Color(0.2f, 0.2f, 0.2f, 1f);
        var it = item.AddComponent<Toggle>();
        it.targetGraphic = ib;
        it.isOn = true;
        GameObject il = new GameObject("Item Label");
        il.transform.SetParent(item.transform, false);
        var ilr = il.AddComponent<RectTransform>();
        ilr.anchorMin = Vector2.zero;
        ilr.anchorMax = Vector2.one;
        ilr.offsetMin = new Vector2(10, 0);
        ilr.offsetMax = new Vector2(-10, 0);
        var ilt = il.AddComponent<Text>();
        ilt.text = "Option";
        ilt.font = font;
        ilt.fontSize = 16;
        ilt.color = Color.white;
        ilt.alignment = TextAnchor.MiddleLeft;
        ilt.horizontalOverflow = HorizontalWrapMode.Overflow;
        ilt.verticalOverflow = VerticalWrapMode.Overflow;

        dd.template = tr;
        dd.itemText = ilt;
        sr.content = cr;
        sr.viewport = vr;
        sr.verticalScrollbar = sb;
        sr.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
        template.SetActive(false);
        dd.value = 0;
        dd.RefreshShownValue();
        return dd;
    }

    // 创建字符串选项下拉（用于滑音缓速函数选择）
    private static Dropdown CreateStringDropdownWidget(Transform parent, Vector2 pos, string name, string[] options, int selectedValue, Action<int> onChange)
    {
        GameObject dropdownObj = new GameObject(name);
        dropdownObj.transform.SetParent(parent, false);
        var dropdownRect = dropdownObj.AddComponent<RectTransform>();
        dropdownRect.anchorMin = new Vector2(0, 1);
        dropdownRect.anchorMax = new Vector2(1, 1);
        dropdownRect.pivot = new Vector2(0.5f, 1);
        dropdownRect.offsetMin = new Vector2(12, pos.y - 32); // 左侧边距12，高度32
        dropdownRect.offsetMax = new Vector2(-12, pos.y);     // 撑满宽度（右12边距）

        var dd = dropdownObj.AddComponent<Dropdown>();
        dd.options.Clear();
        foreach (var o in options) dd.options.Add(new Dropdown.OptionData(o));
        dd.onValueChanged.AddListener(value => onChange?.Invoke(value));

        var bg = dropdownObj.AddComponent<Image>();
        bg.color = new Color(0.25f, 0.25f, 0.25f, 1f);

        // Label
        GameObject lbl = new GameObject("Label");
        lbl.transform.SetParent(dropdownObj.transform, false);
        var lr = lbl.AddComponent<RectTransform>();
        lr.anchorMin = Vector2.zero;
        lr.anchorMax = Vector2.one;
        lr.offsetMin = new Vector2(10, 0);
        lr.offsetMax = new Vector2(-25, 0);
        var lt = lbl.AddComponent<Text>();
        lt.text = "Linear";
        lt.font = font;
        lt.fontSize = 14;
        lt.color = Color.white;
        lt.alignment = TextAnchor.MiddleLeft;
        lt.horizontalOverflow = HorizontalWrapMode.Overflow;
        lt.verticalOverflow = VerticalWrapMode.Overflow;
        dd.captionText = lt;

        // Arrow
        GameObject arw = new GameObject("Arrow");
        arw.transform.SetParent(dropdownObj.transform, false);
        var ar = arw.AddComponent<RectTransform>();
        ar.anchorMin = new Vector2(1, 0);
        ar.anchorMax = new Vector2(1, 1);
        ar.pivot = new Vector2(1, 0.5f);
        ar.sizeDelta = new Vector2(20, 0);
        var at = arw.AddComponent<Text>();
        at.text = "▼";
        at.font = font;
        at.fontSize = 14;
        at.color = Color.white;
        at.alignment = TextAnchor.MiddleCenter;
        at.horizontalOverflow = HorizontalWrapMode.Overflow;
        at.verticalOverflow = VerticalWrapMode.Overflow;

        // Template
        GameObject template = new GameObject("Template");
        template.transform.SetParent(dropdownObj.transform, false);
        var tr = template.AddComponent<RectTransform>();
        tr.anchorMin = new Vector2(0, 0);
        tr.anchorMax = new Vector2(1, 0);
        tr.pivot = new Vector2(0.5f, 1);
        tr.anchoredPosition = new Vector2(0, 2);
        tr.sizeDelta = new Vector2(0, 120); // 与其他下拉一致，限制展开列表高度避免超出面板底部
        var tbg = template.AddComponent<Image>();
        tbg.color = new Color(0.25f, 0.25f, 0.25f, 0f);
        var sr = template.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.movementType = ScrollRect.MovementType.Clamped; // 限制滚动范围，不超出底部

        GameObject viewport = new GameObject("Viewport");
        viewport.transform.SetParent(template.transform, false);
        var vr = viewport.AddComponent<RectTransform>();
        vr.anchorMin = Vector2.zero;
        vr.anchorMax = Vector2.one;
        vr.offsetMin = Vector2.zero;
        vr.offsetMax = Vector2.zero;
        viewport.AddComponent<Mask>();
        var vi = viewport.AddComponent<Image>();
        vi.color = new Color(0.25f, 0.25f, 0.25f, 1f);

        GameObject content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        var cr = content.AddComponent<RectTransform>();
        cr.anchorMin = new Vector2(0, 1);
        cr.anchorMax = new Vector2(1, 1);
        cr.pivot = new Vector2(0.5f, 1);
        cr.anchoredPosition = Vector2.zero;
        cr.sizeDelta = new Vector2(0, options.Length * 30);

        // Scrollbar（隐藏）
        GameObject scrollbar = new GameObject("Scrollbar");
        scrollbar.transform.SetParent(template.transform, false);
        var sbr = scrollbar.AddComponent<RectTransform>();
        sbr.anchorMin = new Vector2(1, 0);
        sbr.anchorMax = new Vector2(1, 1);
        sbr.pivot = new Vector2(1, 1);
        sbr.sizeDelta = new Vector2(15, 0);
        sbr.localScale = new Vector3(0, 1, 1);
        var sbi = scrollbar.AddComponent<Image>();
        sbi.color = new Color(0.15f, 0.15f, 0.15f, 0f);
        var sb = scrollbar.AddComponent<Scrollbar>();
        sb.direction = Scrollbar.Direction.BottomToTop;
        GameObject slidingArea = new GameObject("Sliding Area");
        slidingArea.transform.SetParent(scrollbar.transform, false);
        var sar = slidingArea.AddComponent<RectTransform>();
        sar.anchorMin = Vector2.zero;
        sar.anchorMax = Vector2.one;
        sar.offsetMin = new Vector2(2, 2);
        sar.offsetMax = new Vector2(-2, -2);
        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(slidingArea.transform, false);
        var hr = handle.AddComponent<RectTransform>();
        hr.anchorMin = Vector2.zero;
        hr.anchorMax = Vector2.one;
        hr.sizeDelta = Vector2.zero;
        var hi = handle.AddComponent<Image>();
        hi.color = new Color(0.5f, 0.5f, 0.5f, 0f);
        sb.handleRect = hr;
        sb.targetGraphic = hi;

        GameObject item = new GameObject("Item");
        item.transform.SetParent(content.transform, false);
        var ir = item.AddComponent<RectTransform>();
        ir.anchorMin = new Vector2(0, 1);
        ir.anchorMax = new Vector2(1, 1);
        ir.pivot = new Vector2(0.5f, 1);
        ir.sizeDelta = new Vector2(0, 30);
        var ib = item.AddComponent<Image>();
        ib.color = new Color(0.2f, 0.2f, 0.2f, 1f);
        var it = item.AddComponent<Toggle>();
        it.targetGraphic = ib;
        it.isOn = true;
        GameObject il = new GameObject("Item Label");
        il.transform.SetParent(item.transform, false);
        var ilr = il.AddComponent<RectTransform>();
        ilr.anchorMin = Vector2.zero;
        ilr.anchorMax = Vector2.one;
        ilr.offsetMin = new Vector2(10, 0);
        ilr.offsetMax = new Vector2(-10, 0);
        var ilt = il.AddComponent<Text>();
        ilt.text = "Option";
        ilt.font = font;
        ilt.fontSize = 14;
        ilt.color = Color.white;
        ilt.alignment = TextAnchor.MiddleLeft;
        ilt.horizontalOverflow = HorizontalWrapMode.Overflow;
        ilt.verticalOverflow = VerticalWrapMode.Overflow;

        dd.template = tr;
        dd.itemText = ilt;
        sr.content = cr;
        sr.viewport = vr;
        sr.verticalScrollbar = sb;
        sr.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
        template.SetActive(false);
        if (selectedValue < 0 || selectedValue >= options.Length) selectedValue = 0;
        dd.value = selectedValue;
        dd.RefreshShownValue();
        return dd;
    }

    // 在段首添加 SetSpeed 变速事件
    private static void AddSpeedEvent(scnEditor instance, int floor, double bpm)
    {
        // 应用前先清理当前砖块上已有的变速事件，避免重复/堆积
        for (int i = instance.events.Count - 1; i >= 0; i--)
        {
            var old = instance.events[i];
            if (old.floor == floor && old.eventType == LevelEventType.SetSpeed)
                instance.events.RemoveAt(i);
        }
        var evt = new LevelEvent(floor, LevelEventType.SetSpeed);
        evt["speedType"] = SpeedType.Bpm; // 枚举值（游戏用 (SpeedType)强转读取，字符串会失败）
        evt["beatsPerMinute"] = (float)bpm;
        evt["bpmMultiplier"] = 1f;
        evt["angleOffset"] = 0f;
        instance.events.Add(evt);
        instance.RemakePath(); // 触发重算，让 SetSpeed 生效
    }

    // 噪音段：以基准角度 angle 为中心，每块随机 ±90° 偏移（角度步长 = angle + Random(-90, 90)）
    public static List<double> GenerateNoiseSegment(double angle, int count, double angleOffset = 0)
    {
        var list = new List<double>();
        double current = angleOffset;
        for (int i = 1; i < count; i++)
        {
            double offset = UnityEngine.Random.Range(-25f, 25f);
            current = FreqTrackLogic.NormalizeAngle(current + angle + offset);
            list.Add(current);
        }
        return list;
    }
    
    
    public static IEnumerator UpdateDropdownScroll()
    {
        // 等待列表实例化（Dropdown.Show 后列表在后续帧才完全就绪）
        yield return null;
        yield return null;
        yield return null;
        var list = GameObject.Find("Dropdown List");
        if (list == null) yield break;

        // 按所属 dropdown（list 的父级是所属 dropdown）
        Dropdown dd = toneDropdown;
        if (toneDropdown2 != null && list.transform.parent == toneDropdown2.transform) dd = toneDropdown2;
        else if (easeDropdown != null && list.transform.parent == easeDropdown.transform) dd = easeDropdown;

        // 结构：Dropdown List -> [0]Viewport->Content, [1]Scrollbar
        var scrollbar = list.transform.GetChild(1).GetComponent<Scrollbar>();
        var viewport = list.transform.Find("Viewport") as RectTransform;
        var content = viewport != null ? viewport.Find("Content") as RectTransform : null;
        FixDropdownLayout(content, dd, scrollbar);

        // 定位到当前选中项
        int sel = Mathf.Clamp(dd.value, 0, dd.options.Count - 1);
        float np = dd.options.Count > 1 ? (float)sel / (dd.options.Count - 1) : 0f;
        scrollbar.value = Mathf.Clamp01(1f - np);
    }

    // 修正 Dropdown 展开列表布局：跳过模板自带 item、强制 item 高 30 排列、content 高度=有效项×30、滚动条尺寸
    private static void FixDropdownLayout(RectTransform content, Dropdown dd, Scrollbar scrollbar)
    {
        const float itemH = 30f;
        if (content == null || content.childCount == 0) return;

        // item[0] 若为模板自带项（文本不在选项中，如 'Option'）则跳过并隐藏
        int start = 0;
        var firstText = content.GetChild(0).GetComponentInChildren<Text>(true);
        bool firstInOptions = firstText != null && dd.options.Exists(o => o.text == firstText.text);
        if (!firstInOptions) start = 1;
        if (start > 0) content.GetChild(0).gameObject.SetActive(false);

        int valid = content.childCount - start;
        for (int i = start; i < content.childCount; i++)
        {
            var rt = content.GetChild(i) as RectTransform;
            if (rt == null) continue;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = new Vector2(0, -(i - start) * itemH);
            rt.sizeDelta = new Vector2(0, itemH);
        }
        content.sizeDelta = new Vector2(content.sizeDelta.x, valid * itemH);

        if (scrollbar != null && content.parent is RectTransform view && view.rect.height > 0f)
            scrollbar.size = Mathf.Clamp01(view.rect.height / (valid * itemH));
    }
}