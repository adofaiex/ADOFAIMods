using System.Collections.Generic;

namespace EditorExtensions
{
    public static class Localization
    {
        private static readonly Dictionary<string, (string en, string zh)> _translations = new()
        {
            // Settings GUI
            ["enable_freq_track"] = ("Enable FreqTrack", "启用频率轨道铺设工具"),
            ["enable_quick_open"] = ("Enable QuickOpen", "启用快捷打开"),
            ["enable_disable_limit"] = ("Enable DisableLimit", "解除输入限制"),
            ["custom_angle"] = ("Custom Angle: ", "自定义角度: "),

            // Tone Selector Panel
            ["enter_frequency"] = ("Enter Frequency", "输入频率"),
            ["enter_count"] = ("Enter Count", "输入数量"),
            ["apply_tone"] = ("Apply Tone", "应用音调"),

            // Notifications
            ["fill_fields"] = ("Please fill in frequency and count!", "请填写频率和数量!"),
            ["reduce_bpm"] = ("Please reduce BPM or frequency", "请减小BPM或频率"),
            ["drag_single_file"] = ("Only one file can be dragged in", "只能拖入一个文件"),
            ["drag_adofai_zip"] = ("Only .adofai or .zip files can be dragged in", "只能拖入adofai或zip文件"),
        };

        public static string Get(string key)
        {
            if (!_translations.TryGetValue(key, out var pair))
                return key;

            return Main.Settings.language == 1 ? pair.zh : pair.en;
        }
    }
}
