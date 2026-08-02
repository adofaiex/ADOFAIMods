using System;
using System.Collections.Generic;
using System.Linq;
using ADOFAI;
using EditorExtensions;
using HarmonyLib;
using UnityEngine;

namespace FreqTrack.DisableLimit;

[HarmonyPatch]
public static class DisableLimitPatch
{
	[HarmonyPatch(typeof(PropertyInfo), "Validate", typeof(float))]
	public static class P_PropertyInfo_Validate_float
	{
		public static bool Prefix(ref float __result, float value)
		{
			if (!Main.Settings.enableDisableLimit) return true;
			Main.Mod.Logger.Log("DisableLimitPatch1");
			__result = value;
			return false;
		}
	}

	[HarmonyPatch(typeof(PropertyInfo), "Validate", typeof(int))]
	public static class P_PropertyInfo_Validate_int
	{
		public static bool Prefix(ref int __result, int value)
		{
			if (!Main.Settings.enableDisableLimit) return true;
			__result = value;
			return false;
		}
	}

	[HarmonyPatch(typeof(PropertyInfo), "Validate", typeof(Vector2), typeof(bool))]
	public static class P_PropertyInfo_Validate_Vector2
	{
		public static bool Prefix(ref Vector2 __result, Vector2 value)
		{
			if (!Main.Settings.enableDisableLimit) return true;
			__result = value;
			return false;
		}
	}

	[HarmonyPatch(typeof(EditorSpeedIndicator), "ShiftSpeed")]
	public static class P_EditorSpeedIndicator_ShiftSpeed
	{
		public static bool Prefix(EditorSpeedIndicator __instance, int direction)
		{
			if (!Main.Settings.enableDisableLimit) return true;
			int shortcutPlaySpeed = ((Input.GetKey((KeyCode)304) || Input.GetKey((KeyCode)303)) ? 1 : 10) * direction + Persistence.shortcutPlaySpeed;
			Persistence.shortcutPlaySpeed = shortcutPlaySpeed;
			shortcutPlaySpeed = Persistence.shortcutPlaySpeed;
			__instance.percent.text = shortcutPlaySpeed + "%";
			return false;
		}
	}

	[HarmonyPatch(typeof(Persistence), "set_shortcutPlaySpeed")]
	public static class P_Persistence_SetShortcutPlaySpeed
	{
		public static bool Prefix(int value)
		{
			if (!Main.Settings.enableDisableLimit) return true;
			Persistence.generalPrefs.SetInt("shortcutPlaySpeed", value);
			return false;
		}
	}

	[HarmonyPatch(typeof(SettingsMenu), "UpdateSetting")]
	public static class P_SettingsMenu_UpdateSetting
	{
		public static void Prefix(PauseSettingButton setting)
		{
			if (!Main.Settings.enableDisableLimit) return;
			setting.hasRange = false;
		}
	}

	[HarmonyPatch(typeof(PracticeTimeline), "UpdateSpeed")]
	public static class P_PracticeTimeline_UpdateSpeed
	{
		public static bool Prefix(PracticeTimeline __instance)
		{
			if (!Main.Settings.enableDisableLimit) return true;
			int num = (int)AccessTools.Field(typeof(PracticeTimeline), "speedPercent").GetValue(__instance);
			__instance.speedText.text = num + "%";
			return false;
		}
	}

	[HarmonyPatch(typeof(scnEditor), "AddEventAtSelected")]
	public static class P_scnEditor_AddEventAtSelected
	{
		public static bool Prefix(scnEditor __instance, LevelEventType eventType)
		{
			if (!Main.Settings.enableDisableLimit) return true;
			if (!__instance.SelectionIsSingle())
			{
				return false;
			}
			int sequenceID = __instance.selectedFloors[0].seqID;
			using (new SaveStateScope(__instance))
			{
				LevelEvent levelEvent = __instance.events.Find(x => x.eventType == eventType && x.floor == sequenceID);
				bool flag = Array.Exists(EditorConstants.toggleableTypes.ToArray(), element => element == eventType);
				if (levelEvent == null || !Array.Exists(EditorConstants.soloTypes.ToArray(), element => element == eventType) || flag)
				{
					if (eventType == LevelEventType.FreeRoam && !__instance.events.Exists(x => x.eventType == LevelEventType.PositionTrack && x.floor == sequenceID + 1))
					{
						LevelEvent levelEvent2 = new LevelEvent(__instance.selectedFloors[0].seqID + 1, LevelEventType.PositionTrack);
						levelEvent2["positionOffset"] = new Vector2(4f * Mathf.Sin((float)__instance.selectedFloors[0].exitangle), 4f * Mathf.Cos((float)__instance.selectedFloors[0].exitangle));
						levelEvent2.disabled["positionOffset"] = false;
						levelEvent2.disabled["opacity"] = false;
						levelEvent2["rotation"] = 0f;
						levelEvent2["scale"] = 100f;
						levelEvent2["opacity"] = 100f;
						__instance.events.Add(levelEvent2);
						LevelEvent levelEvent3 = new LevelEvent(__instance.selectedFloors[0].seqID + 1, LevelEventType.MoveCamera);
						levelEvent3.disabled["relativeTo"] = false;
						levelEvent3["relativeTo"] = CamMovementType.Player;
						__instance.events.Add(levelEvent3);
					}
					if (flag && levelEvent != null)
					{
						__instance.RemoveEvent(levelEvent);
						__instance.DecideInspectorTabsAtSelected();
					}
					else
					{
						AccessTools.Method(typeof(scnEditor), "AddEvent").Invoke(__instance, new object[2] { sequenceID, eventType });
						__instance.levelEventsPanel.selectedEventType = eventType;
						int count = __instance.events.FindAll(x => x.eventType == eventType && x.floor == sequenceID).Count;
						if (count == 1)
						{
							__instance.DecideInspectorTabsAtSelected();
							__instance.levelEventsPanel.ShowPanel(eventType);
						}
						else
						{
							__instance.levelEventsPanel.ShowPanel(eventType, count - 1);
						}
					}
					__instance.ApplyEventsToFloors();
					__instance.ShowEventIndicators(__instance.selectedFloors[0]);
				}
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(LevelEventButton), "set_enableButton")]
	public static class P_LevelEventButton_enableButton
	{
		public static bool Prefix()
		{
			if (!Main.Settings.enableDisableLimit) return true;
			return false;
		}
	}

	[HarmonyPatch(typeof(scnEditor), "UpdateCategoryVisibility")]
	public static class P_LevelEventButton_UpdateCategoryVisibility
	{
		public static bool Prefix(scnEditor __instance)
		{
			if (!Main.Settings.enableDisableLimit) return true;
			CategoryTab categoryTab = ((List<CategoryTab>)AccessTools.Field(typeof(scnEditor), "categoryTabs").GetValue(__instance)).Find(tab => tab.levelEventCategory == __instance.currentCategory);
			if (categoryTab != null && !categoryTab.gameObject.activeSelf)
			{
				AccessTools.Method(typeof(scnEditor), "CycleEventsPage").Invoke(__instance, new object[2] { false, false });
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(scnEditor), "RemoveEventAtSelected")]
	public static class P_scnEditor_RemoveEventAtSelected
	{
		public static bool Prefix(scnEditor __instance, LevelEventType eventType)
		{
			if (!Main.Settings.enableDisableLimit) return true;
			if (eventType == LevelEventType.None)
			{
				return false;
			}
			if (GCS.levelEventsInfo[eventType.ToString()].isDecoration)
			{
				__instance.DeleteMultiSelectionDecorations();
				return false;
			}
			int index = __instance.levelEventsPanel.EventNumOfTab(eventType);
			List<LevelEvent> selectedFloorEvents = __instance.GetSelectedFloorEvents(eventType);
			if (selectedFloorEvents == null || index >= selectedFloorEvents.Count)
			{
				return false;
			}
			using (new SaveStateScope(__instance))
			{
				__instance.RemoveEvent(selectedFloorEvents[index]);
				__instance.DecideInspectorTabsAtSelected();
				__instance.ApplyEventsToFloors();
				__instance.ShowEventIndicators(__instance.selectedFloors[0]);
				__instance.floorButtonCanvas.transform.position = __instance.selectedFloors[0].transform.position;
				if (eventType == LevelEventType.Hold)
				{
					__instance.RemakePath();
				}
			}
			return false;
		}
	}
}