using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace EditorExtensions.FreqTrack;
[HarmonyPatch]
public partial class FreqTrackUI
{
    public static GameObject toneSelectorPanel = null;
    public static Font font = RDString.fontData.font;
    private static int lastDropdownValue; // 保存上次选择的下拉菜单值
    private static int lastDropdownValue2; // 保存第二(滑音终点)下拉的选择值
    private static int lastEaseValue; // 保存滑音缓速函数选择值
    private static bool isPanelVisible = true; // 面板显示状态
    private static int lastLanguage = -1;

    [HarmonyPatch(typeof(scnEditor), nameof(scnEditor.ToggleAngleInputMode))]
    [HarmonyPostfix]
    public static void scnEditor_SelectFloor_Patch(scnEditor __instance)
    {
        Log("OnToggleAngleInputMode");
        if (!Main.Settings.enableFreqTrack) return;
        if (toneSelectorPanel == null)
        {
            ToneInfo.Init();
            CreateToneSelectorPanel(__instance);
            var method = typeof(scnEditor).GetMethod("CreateFloor", BindingFlags.NonPublic | BindingFlags.Instance, null, new[] { typeof(float), typeof(bool), typeof(bool) }, null);
            CreateFloor = Delegate.CreateDelegate(typeof(Action<float,bool,bool>),__instance, method) as Action<float,bool,bool>;
        }

        bool shouldBeActive = __instance.floorButtonArbitraryContainer.activeSelf;
        toneSelectorPanel.SetActive(shouldBeActive);
    }

    [HarmonyPatch(typeof(Dropdown), nameof(Dropdown.Show))]
    [HarmonyPostfix]
    public static void Dropdown_Show_Postfix(Dropdown __instance)
    {
        if (!Main.Settings.enableFreqTrack) return;
        // 三个下拉（第一音调/终点音调/缓速）展开时都自动滚动到上次选择
        if (__instance == toneDropdown || __instance == toneDropdown2 || __instance == easeDropdown)
        {
            __instance.StartCoroutine(UpdateDropdownScroll());
        }
    }

}