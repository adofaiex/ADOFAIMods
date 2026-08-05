using System.Collections.Generic;

namespace EditorExtensions
{
    public static class Localization
    {
        private static readonly Dictionary<string, (string en, string zh)> _translations = new()
        {
            // Settings GUI
            ["enable_freq_track"] = ("Enable FreqTrack", "启用频率轨道铺设工具"),
            ["enable_freq_track_logs"] = ("Enable FreqTrack Logs", "启用频率轨道日志"),
            ["enable_quick_open"] = ("Enable QuickOpen", "启用快捷打开"),
            ["enable_disable_limit"] = ("Enable DisableLimit", "解除输入限制"),
            ["custom_angle"] = ("Custom Angle: ", "自定义角度: "),

            // Tone Selector Panel
            ["tone_selector"] = ("Tone Selector", "音调选择器"),
            ["enter_frequency"] = ("Enter Frequency", "输入频率"),
            ["enter_count"] = ("Enter Count", "输入数量"),
            ["enter_marker_beats"] = ("Marker beats (0=none)", "标记间隔拍(0=无)"),
            ["apply_tone"] = ("Apply Tone", "应用音调"),
            ["generate_noise"] = ("Generate Noise", "生成噪音"),
            ["generate_glide"] = ("Glide", "滑音"),
            ["enter_end_freq"] = ("Enter End Frequency", "输入终点频率"),
            ["outer_toggle"] = ("Outer", "外圈"),
            ["beats_toggle"] = ("Beats", "拍数"),
            ["ease_label"] = ("Glide Ease", "滑音缓速"),
            ["start_tone"] = ("Start Tone", "起始音调"),
            ["frequency_label"] = ("Frequency", "频率"),
            ["end_tone"] = ("End Tone", "终点音调"),
            ["end_freq"] = ("End Frequency", "终点频率"),
            ["count_label"] = ("Count (Beats toggle)", "数量(拍数开关控制)"),
            ["marker_label"] = ("Insert Beats Interval", "插入拍间隔"),

            // Notifications
            ["fill_fields"] = ("Please fill in frequency and count!", "请填写频率和数量!"),
            ["fill_end_freq"] = ("Please enter end frequency for glide!", "请填写滑音终点频率!"),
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
