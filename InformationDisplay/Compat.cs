using System;
using System.Collections.Generic;
using System.Reflection;

namespace InformationDisplay
{
    /// <summary>
    /// 兼容不同 ADOFAI 版本的 HitMargin 判定：
    /// 3.3.x 及更早：Perfect / Auto
    /// 3.4+：Perfect 细分为 PerfectMinus / XPerfect / PerfectPlus，并由 HitMarginHelper 定义 Perfect 集合
    /// </summary>
    internal static class Compat
    {
        /// <summary>
        /// 用于分数栏 "Perfect" 计数的判定值（不含 Auto）
        /// </summary>
        public static readonly int[] PerfectMargins = ResolvePerfectMargins();

        /// <summary>
        /// 用于连击计数的"完美"判定值集合
        /// </summary>
        public static readonly int[] ComboMargins = ResolveComboMargins();

        public static bool IsComboMargin(HitMargin hit)
        {
            int value = (int)hit;
            var margins = ComboMargins;
            for (int i = 0; i < margins.Length; i++)
            {
                if (margins[i] == value)
                    return true;
            }
            return false;
        }

        public static int GetPerfectHits(scrMarginTracker tracker)
        {
            int total = 0;
            var margins = PerfectMargins;
            for (int i = 0; i < margins.Length; i++)
                total += tracker.GetHits((HitMargin)margins[i]);
            return total;
        }

        private static int[] ResolvePerfectMargins()
        {
            // 老版本：HitMargin.Perfect
            var single = ResolveByNames("Perfect");
            if (single.Length > 0) return single;

            // 3.4+：PerfectMinus / XPerfect / PerfectPlus
            return ResolveByNames("PerfectMinus", "XPerfect", "PerfectPlus");
        }

        private static int[] ResolveComboMargins()
        {
            // 3.4+ 直接用游戏自己的完美集合定义（PerfectHitMargins）
            var helper = typeof(HitMargin).Assembly.GetType("HitMarginHelper");
            if (helper != null)
            {
                var field = helper.GetField("PerfectHitMargins", BindingFlags.Public | BindingFlags.Static);
                if (field != null && field.GetValue(null) is Array margins && margins.Length > 0)
                {
                    var result = new int[margins.Length];
                    for (int i = 0; i < margins.Length; i++)
                        result[i] = Convert.ToInt32(margins.GetValue(i));
                    return result;
                }
            }

            // 回退：按名称解析（覆盖 3.3.x 的 Perfect/Auto 与 3.4+ 的新判定）
            return ResolveByNames("Perfect", "PerfectMinus", "XPerfect", "PerfectPlus", "Auto");
        }

        private static int[] ResolveByNames(params string[] names)
        {
            var type = typeof(HitMargin);
            var list = new List<int>(names.Length);
            foreach (var name in names)
            {
                if (Enum.IsDefined(type, name))
                    list.Add((int)Enum.Parse(type, name));
            }
            return list.ToArray();
        }
    }
}
