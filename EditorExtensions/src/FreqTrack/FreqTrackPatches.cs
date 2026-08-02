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
    private static bool isPanelVisible = true; // 面板显示状态
    private static int lastLanguage = -1;

    [HarmonyPatch(typeof(scnEditor), nameof(scnEditor.ToggleAngleInputMode))]
    [HarmonyPostfix]
    public static void scnEditor_SelectFloor_Patch(scnEditor __instance)
    {
        Main.Mod.Logger.Log("OnToggleAngleInputMode");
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
        if (__instance == toneDropdown)
        {
            __instance.StartCoroutine(UpdateDropdownScroll());
        }
    }

}