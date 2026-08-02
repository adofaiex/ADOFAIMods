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
            if (InformationDisplay.Instance == null)
                scrController.instance.gameObject.AddComponent<InformationDisplay>();
        }

        [HarmonyPatch(typeof(scrController), "TogglePauseGame")]
        [HarmonyPrefix]
        private static void scrController_TogglePauseGame_Prefix()
        {
            if (InformationDisplay.Instance == null)
                scrController.instance.gameObject.AddComponent<InformationDisplay>();
            InformationDisplay.Instance.combo = 0;
            InformationDisplay.Instance.maxRealBPM = 0;
            InformationDisplay.Instance.maxKPS = 0;
        }

        [HarmonyPatch(typeof(scrPlanet), "MoveToNextFloor")]
        [HarmonyPostfix]
        private static void scrController_Hit_Postfix(scrController __instance)
        {
            if (!__instance.currFloor.midSpin)
                InformationDisplay.Instance?.rateTracker.TrackCall();
        }

        [HarmonyPatch(typeof(scrMarginTracker), "AddHit")]
        [HarmonyPostfix]
        private static void scrMistakesManager_AddHit_Postfix(HitMargin hit)
        {
            if (hit == HitMargin.Perfect || hit == HitMargin.Auto)
                InformationDisplay.Instance.combo++;
            else
                InformationDisplay.Instance.combo = 0;
        }
    }
}