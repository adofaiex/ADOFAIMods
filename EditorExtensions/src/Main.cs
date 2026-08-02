using System.Reflection;
using HarmonyLib;
using UnityModManagerNet;

namespace EditorExtensions
{
    public static class Main
    {
        public static UnityModManager.ModEntry? Mod { get; private set; }

        public static Harmony? Harmony { get; private set; }

        public static Settings Settings { get; private set; } = null!;

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            Mod = modEntry;

            Settings = Settings.Load(modEntry);

            modEntry.OnToggle = OnToggle;
            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = Settings.OnSaveGUI;

            Harmony = new Harmony(modEntry.Info.Id);
            return true;
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            if (value)
            {
                Harmony?.PatchAll(Assembly.GetExecutingAssembly());
            }
            else
            {
                Harmony?.UnpatchAll(modEntry.Info.Id);
            }

            return true;
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            Settings.OnGUI(modEntry);
        }
    }
}