using System;
using System.Collections.Generic;
using System.Linq;
using ADOFAI;
using HarmonyLib;
using UnityEngine;

namespace EditorExtensions.RotateFix;

[HarmonyPatch]
public static class RotateFixPatches
{
	public static bool rotating;

	[HarmonyPatch(typeof(scnEditor), "RotateFloor")]
	public static class RotateFloorPatch
	{
		public static void Prefix()
		{
			rotating = true;
		}

		public static void Postfix()
		{
			rotating = false;
		}
	}

	[HarmonyPatch(typeof(scnEditor), "RotateSelection")]
	public static class RotateSelectionPatch
	{
		public static void Prefix()
		{
			rotating = true;
		}

		public static void Postfix()
		{
			rotating = false;
		}
	}

	[HarmonyPatch(typeof(FloorHelper), "RotateBy90", typeof(char), typeof(bool))]
	public static class CustomAngleRotationPatch1
	{
		private static readonly string codes = "UoTEJpRAMCBYDVFZNxLWHQGq";

		public static bool Prefix(char pathId, bool clockwise, ref char __result)
		{
			if (!rotating)
			{
				return true;
			}
			Main.Mod?.Logger.Log($"CustomAngleRotation: rotating char '{pathId}' by {Main.Settings.customAngle}°, clockwise={clockwise}");
			__result = pathId;
			int num = codes.IndexOf(pathId);
			if (num == -1)
			{
				return false;
			}
			for (num += (clockwise ? 1 : (-1)) * (int)(Main.Settings.customAngle / 15f); num < 0; num += codes.Length)
			{
			}
			num %= codes.Length;
			__result = codes[num];
			return false;
		}
	}

	[HarmonyPatch(typeof(FloorHelper), "RotateBy90", typeof(float), typeof(bool))]
	public static class CustomAngleRotationPatch2
	{
		public static bool Prefix(float angle, bool clockwise, ref float __result)
		{
			if (!rotating)
			{
				return true;
			}
			Main.Mod?.Logger.Log($"CustomAngleRotation: rotating float {angle} by {Main.Settings.customAngle}°, clockwise={clockwise}");
			__result = angle;
			if (angle == 999f)
			{
				return false;
			}
			__result = angle + (float)((!clockwise) ? 1 : (-1)) * Main.Settings.customAngle;
			return false;
		}
	}
}
