using HarmonyLib;

namespace InformationDisplay
{
    /// <summary>
    /// Harmony patches for the mod
    /// Mod 的 Harmony 补丁
    /// </summary>
    [HarmonyPatch]
    public static class Patches
    {
        [HarmonyPatch(typeof(scrController), "Awake")]
        [HarmonyPostfix]
        private static void scrController_Awake_Postfix()
        {
            InformationDisplay.EnsureAttached();
        }

        [HarmonyPatch(typeof(scrController), "TogglePauseGame")]
        [HarmonyPrefix]
        private static void scrController_TogglePauseGame_Prefix()
        {
            InformationDisplay.EnsureAttached();
            var instance = InformationDisplay.Instance;
            if (instance == null) return;
            instance.combo = 0;
            instance.maxRealBPM = 0;
            instance.maxKPS = 0;
        }

        [HarmonyPatch(typeof(scrPlanet), "MoveToNextFloor")]
        [HarmonyPostfix]
        private static void scrPlanet_MoveToNextFloor_Postfix(scrPlanet __instance)
        {
            var floor = __instance != null ? __instance.currfloor : null;
            if (floor != null && !floor.midSpin)
                InformationDisplay.Instance?.rateTracker.TrackCall();
        }

        [HarmonyPatch(typeof(scrMarginTracker), "AddHit")]
        [HarmonyPostfix]
        private static void scrMarginTracker_AddHit_Postfix(HitMargin hit)
        {
            var instance = InformationDisplay.Instance;
            if (instance == null) return;
            if (Compat.IsComboMargin(hit))
                instance.combo++;
            else
                instance.combo = 0;
        }
    }
}
