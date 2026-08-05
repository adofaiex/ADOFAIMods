using UnityEngine;
using UnityModManagerNet;
using EditorExtensions.FreqTrack;

namespace EditorExtensions
{
    public class Settings : UnityModManager.ModSettings
    {
        public int language = 0;

        public bool enableFreqTrack = true;
        public bool enableFreqTrackLogs = false;
        public bool enableQuickOpen = true;
        public bool enableDisableLimit = true;
        public float customAngle = 90f;

        public void OnGUI(UnityModManager.ModEntry modEntry)
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Toggle(language == 0, "English", GUILayout.Width(100)))
                language = 0;
               
            if (GUILayout.Toggle(language == 1, "中文", GUILayout.Width(100)))
                language = 1;
            GUILayout.EndHorizontal();

            // 语言切换后刷新 FreqTrack 面板文本（面板未创建时内部自动忽略）
            FreqTrackUI.UpdateLanguage();

            GUILayout.Space(10);

            enableFreqTrack = GUILayout.Toggle(
                enableFreqTrack,
                Localization.Get("enable_freq_track")
            );

            enableFreqTrackLogs = GUILayout.Toggle(
                enableFreqTrackLogs,
                Localization.Get("enable_freq_track_logs")
            );

            enableQuickOpen = GUILayout.Toggle(
                enableQuickOpen,
                Localization.Get("enable_quick_open")
            );

            enableDisableLimit = GUILayout.Toggle(
                enableDisableLimit,
                Localization.Get("enable_disable_limit")
            );

            GUILayout.Space(10);
            GUILayout.BeginHorizontal();
            GUILayout.Label(Localization.Get("custom_angle"), GUILayout.Width(150));
            if (float.TryParse(
                    GUILayout.TextField(customAngle.ToString(), GUILayout.Width(100)),
                    out float newAngle))
            {
                customAngle = newAngle;
            }
            GUILayout.EndHorizontal();
        }

        /// <summary>
        /// Called when saving GUI / 保存设置时调用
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