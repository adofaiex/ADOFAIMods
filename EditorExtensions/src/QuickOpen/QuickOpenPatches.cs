using System;
using System.IO;
using B83.Win32;
using EditorExtensions;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EditorExtensions.QuickOpen
{
    /// <summary>
    /// Harmony patches for the mod
    /// Mod 的 Harmony 补丁
    /// </summary>
    [HarmonyPatch]
    public static class QuickOpenPatches
    {
        private static string levelPath;
        /// <summary>
        /// Patch for scrController.Start method
        /// scrController.Start 方法的补丁
        /// </summary>
        [HarmonyPatch(typeof(scnLevelSelect), "Start")]
        public static class LevelSelectStart
        {
            /// <summary>
            /// Postfix patch - runs after the original method
            /// 后置补丁 - 在原方法之后运行
            /// </summary>
            /// <param name="__instance">scrController instance / scrController 实例</param> 
            public static void Postfix(scrController __instance)
            {
                if (!Main.Settings.enableQuickOpen) return;
                var cmdArgs = Environment.GetCommandLineArgs();
                if (cmdArgs.Length <= 1) return;
                string filePath = cmdArgs[1];
                Main.Mod.Logger.Log($"Command line argument: {filePath}");
                if (File.Exists(filePath) && (filePath.EndsWith(".adofai") || filePath.EndsWith(".zip")))
                {
                    levelPath = filePath;
                    SceneManager.LoadScene("scnEditor");
                }
            }
        }
        [HarmonyPatch(typeof(scnEditor), "Start")]
        public static class EditorStart
        {
            public static void Postfix(scnEditor __instance)
            {
                if (!Main.Settings.enableQuickOpen) return;
                if (levelPath != null)
                {
                    __instance.OpenLevel(levelPath);
                }
                UnityDragAndDropHook.InstallHook();
                Application.quitting += UnityDragAndDropHook.UninstallHook;
                UnityDragAndDropHook.OnDroppedFiles += (aFiles,aPos) =>
                { 
                    if (aFiles.Count == 0) return;
                    if (aFiles.Count > 1) __instance.ShowNotification(Localization.Get("drag_single_file"));
                    string filePath = aFiles[0];
                    if ((filePath.EndsWith(".adofai") || filePath.EndsWith(".zip")) && File.Exists(filePath))
                    {
                        __instance.OpenLevel(filePath);
                        return;
                    }
                    __instance.ShowNotification(Localization.Get("drag_adofai_zip"));
                };
            }
        }
    }
}
