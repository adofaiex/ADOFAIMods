using System;
using UnityEngine;
using UnityModManagerNet;

namespace InformationDisplay
{
    /// <summary>
    /// Mod settings class / Mod 设置类
    /// 使用 
    /// </summary>
    public class Settings : UnityModManager.ModSettings
    {
        #region 显示样式 / Display Style
        public int fontSize = 40;
        public bool showShadow = true;
        #endregion

        #region 边距偏移 / Margin Offsets
        public int leftOffset = 0;
        public int rightOffset = 0;
        public int topOffset = 0;
        public int downOffset = 0;
        #endregion

        #region 速度信息开关 / Speed Info Toggles
        public bool enableSpeedText = true;
        public bool enableMaxSpeedText = true;
        public bool enableKPSText = true;
        public bool enableMaxKPSText = true;
        #endregion

        #region 关卡与性能信息 / Level & Performance Info
        public bool enableFPSText = true;
        public bool enableMarginScaleText = true;
        public bool enableAverageAngleText = true;
        public bool enableScoreText = true;
        public bool enableTimeText = true;
        public bool enableTrackText = true;
        public bool enableAccuracyText = true;
        public bool enableProgressText = true;
        public bool enableAttemptsText = true;
        public bool enableComboText = true;
        public bool enableNextBPMText = true;

        #endregion

        #region 系统信息 / System Info
        public bool enableMemoryUsageText = true;
        #endregion

        #region 其他 / Misc 
        public bool resetAutoPlayText = false;
        #endregion
        
        public void OnGUI(UnityModManager.ModEntry modEntry)
        {
            var settings = this;
            GUILayout.BeginVertical();
            {
                settings.topOffset = Slider(Main.T("顶部偏移", "Top Offset"), settings.topOffset, 0, 100);
                settings.leftOffset = Slider(Main.T("左侧偏移", "Left Offset"), settings.leftOffset, 0, 100);
                settings.downOffset = Slider(Main.T("底部偏移", "Down Offset"), settings.downOffset, 0, 100);
                settings.rightOffset = Slider(Main.T("右侧偏移", "Right Offset"), settings.rightOffset, 0, 100);
                settings.fontSize = Slider(Main.T("字体大小", "Font Size"), settings.fontSize, 0, 100);

                settings.showShadow = GUILayout.Toggle(settings.showShadow, Main.T("显示阴影", "Show Shadow"));

                GUILayout.Space(10);

                settings.enableTimeText = GUILayout.Toggle(settings.enableTimeText, Main.T("显示时间", "Show Time"));
                settings.enableTrackText = GUILayout.Toggle(settings.enableTrackText, Main.T("显示轨道", "Show Track"));
                settings.enableProgressText = GUILayout.Toggle(settings.enableProgressText, Main.T("显示进度", "Show Progress"));
                settings.enableAttemptsText = GUILayout.Toggle(settings.enableAttemptsText, Main.T("显示尝试次数", "Show Attempts"));
                settings.enableComboText = GUILayout.Toggle(settings.enableComboText, Main.T("显示连击", "Show Combo"));
                settings.enableAccuracyText = GUILayout.Toggle(settings.enableAccuracyText, Main.T("显示精准度", "Show Accuracy"));
                settings.enableScoreText = GUILayout.Toggle(settings.enableScoreText, Main.T("显示分数", "Show Score"));
                settings.enableAverageAngleText = GUILayout.Toggle(settings.enableAverageAngleText, Main.T("显示平均角度", "Show Average Angle"));
                settings.enableSpeedText = GUILayout.Toggle(settings.enableSpeedText, Main.T("显示速度(BPM)", "Show Speed (BPM)"));
                if (settings.enableSpeedText)
                {
                    settings.enableMaxSpeedText = GUILayout.Toggle(settings.enableMaxSpeedText, Main.T("显示最大速度", "Show Max Speed"));
                    settings.enableKPSText = GUILayout.Toggle(settings.enableKPSText, Main.T("显示KPS", "Show KPS"));
                    if (settings.enableKPSText)
                    {
                        settings.enableMaxKPSText = GUILayout.Toggle(settings.enableMaxKPSText, Main.T("显示最大KPS", "Show Max KPS"));
                    }
                }
                else
                {
                    settings.enableMaxSpeedText = false;
                    settings.enableKPSText = false;
                    settings.enableMaxKPSText = false;
                }

                settings.enableMarginScaleText = GUILayout.Toggle(settings.enableMarginScaleText, Main.T("显示判定区间", "Show Margin Scale"));
                settings.enableFPSText = GUILayout.Toggle(settings.enableFPSText, Main.T("显示FPS", "Show FPS"));
                settings.enableNextBPMText = GUILayout.Toggle(settings.enableNextBPMText, Main.T("显示下一个变速", "Show Next BPM Change"));
                settings.enableMemoryUsageText = GUILayout.Toggle(settings.enableMemoryUsageText, Main.T("显示内存占用", "Show Memory Usage"));

                Toggle(Main.T("修改自动播放和标题位置", "Modify auto-play and title position"), ref settings.resetAutoPlayText, true, () =>
                {
                    var ui = scrUIController.instance;
                    if (ui != null && ui.txtDebug != null)
                        ui.txtDebug.transform.localScale = resetAutoPlayText ? Vector3.zero : Vector3.one;
                });
            }
            GUILayout.EndVertical();
        }
        
        private static int Slider(string label, int value, int min, int max)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, GUILayout.Width(100));
            value = (int)GUILayout.HorizontalSlider(value, min, max);
            GUILayout.Label(value.ToString());
            GUILayout.EndHorizontal();
            return value;
        }

        private static void Toggle(string label, ref bool value, bool enable, Action onClick)
        {
            if (enable && GUILayout.Button(
                    (value ? Main.T("禁用 ","Disable ") : 
                    Main.T("启用 ","Enable ")) + label))
            {
                value = !value;
                onClick();
            }
        }

        /// <summary>
        /// Called when saving settings / 保存设置时调用
        /// </summary>
        public void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            Save(modEntry);
        }

        /// <summary>
        /// Save settings / 保存设置
        /// </summary>
        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }

        /// <summary>
        /// Load settings / 加载设置
        /// </summary>
        public static Settings Load(UnityModManager.ModEntry modEntry)
        {
            return Load<Settings>(modEntry);
        }
    }
}