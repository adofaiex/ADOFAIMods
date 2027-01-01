using System;
using System.Text;
using System.Text.RegularExpressions;
using ADOFAI;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Profiling;

namespace InformationDisplay
{
    public class InformationDisplay : MonoBehaviour
    {
        public static InformationDisplay? Instance;

        private Font? defaultFont;
        public double maxRealBPM;
        private AccessTools.FieldRef<object, float>? averageAngle;
        private const float updateInterval = 1.0f;
        private float accum;
        private int frames;
        private float timeLeft;
        private double currentBPM;

        private float FPS;
        public int combo;
        public int textSize = 40;
        public int maxKPS;
        public readonly CallRateTracker rateTracker = new();

        private float memoryUsage;

        // 缓存：避免每帧遍历事件列表 / Cache: avoid iterating events every frame
        private string cachedNextBPM = "";
        private int cachedNextBPMSeq = -1;

        // 可复用 StringBuilder，减少 GC 分配 / Reusable StringBuilder to reduce GC allocations
        private readonly StringBuilder displayBuilder = new(1024);
        private readonly StringBuilder scoreBuilder = new(256);

        // ===== 性能缓存：GUIStyle 只创建一次，文本只在数据/设置变化时重建 =====
        // ===== Perf cache: styles created once, text rebuilt only when data/settings change =====
        private GUIStyle? mainStyle;
        private GUIStyle? shadowStyle;
        private int lastSettingsHash;
        private bool stylesReady;

        private string cachedBaseText = "";
        private string cachedLeftText = "";
        private string cachedScoreText = "";
        private string cachedHitOffsetText = "";
        private string cachedComboText = "";
        private string cachedBaseShadowText = "";
        private string cachedLeftShadowText = "";
        private string cachedScoreShadowText = "";
        private string cachedHitOffsetShadowText = "";
        private string cachedComboShadowText = "";
        private bool baseValid;
        private bool leftValid;
        private bool scoreValid;
        private bool hitOffsetValid;
        private bool comboValid;

        // 基础信息快照 / Base info snapshot
        private double snapCurBpm, snapRealBpm, snapMaxBpm, snapMaxRealBpm, snapKps, snapMarginScale;
        private int snapRealKps, snapMaxKps;
        private float snapFps;
        private string snapNextBpm = "";

        // 左上信息快照 / Left-upper info snapshot
        private int snapTimeNow, snapTimeTotal, snapSeq, snapFloorCount, snapDeaths;
        private bool snapHasMusic;
        private float snapAcc, snapXAcc, snapMemory;
        private string snapLevelName = "", snapDebugText = "";

        // 分数快照 / Score snapshot
        private readonly int[] snapHits = new int[10];

        // 命中偏移快照 / Hit offset snapshot
        private float snapAverageAngle;
        private bool snapHasAverageAngle;

        // 连击快照 / Combo snapshot
        private int snapCombo;

        private int lastErrorHash;
        private static readonly Color FullAccColor = new Color(255, 218, 0);

        private static Settings Settings => Main.Settings;

        private void Awake()
        {
            // 单例保护：避免多个组件同时 OnGUI 导致文字重复叠层
            // Singleton guard: prevent duplicate OnGUI drawing (overlapping text layers)
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            defaultFont = RDString.fontData.font;

            try
            {
                averageAngle = AccessTools.FieldRefAccess<float>(typeof(scrHitErrorMeter), "averageAngle");
            }
            catch (Exception e)
            {
                averageAngle = null;
                Debug.LogWarning($"InformationDisplay: failed to bind scrHitErrorMeter.averageAngle: {e.Message}");
            }

            if (scrUIController.instance != null)
                scrUIController.instance.txtDebug.transform.localScale = Settings.resetAutoPlayText ? Vector3.zero : Vector3.one;
            maxKPS = 0;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        /// <summary>
        /// 确保当前 scrController 上挂载且仅挂载一个组件
        /// Ensure the current scrController has exactly one component attached
        /// </summary>
        public static void EnsureAttached()
        {
            if (Instance != null) return;
            var controller = scrController.instance;
            if (controller == null) return;
            if (controller.GetComponent<InformationDisplay>() == null)
                controller.gameObject.AddComponent<InformationDisplay>();
        }

        public static void ReCreate()
        {
            var old = Instance;
            Instance = null;
            if (old != null)
                Destroy(old);
            EnsureAttached();
        }

        private void Update()
        {
            if (Instance != this) return;
            var controller = scrController.instance;
            if (controller == null) return;

            var mod = Main.Mod;
            if (!controller.paused && !ADOBase.isLevelSelect && !RDC.noHud && mod != null && mod.Enabled)
            {
                timeLeft -= Time.deltaTime;
                accum += Time.timeScale / Time.deltaTime;
                ++frames;
                if (timeLeft <= 0.0)
                {
                    FPS = accum / frames;
                    timeLeft = updateInterval;
                    accum = 0.0f;
                    frames = 0;

                    UpdateSystemMonitoring();
                }

                // 只在轨道变化时重新计算下一个变速 / Only recompute next BPM when floor changes
                if (controller.currentSeqID != cachedNextBPMSeq)
                {
                    cachedNextBPM = ComputeNextSetBPM();
                    cachedNextBPMSeq = controller.currentSeqID;
                }
            }
        }

        private void UpdateSystemMonitoring()
        {
            try
            {
                memoryUsage = Profiler.GetTotalAllocatedMemoryLong() / (1024f * 1024f);
                int currentKPS = rateTracker.GetCallsPerSecond();
                if (currentKPS > maxKPS)
                {
                    maxKPS = currentKPS;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error updating system monitoring: {e.Message}");
            }
        }

        private void OnGUI()
        {
            // 仅由当前实例绘制；IMGUI 只在 Repaint 事件真正渲染
            // Only the active instance draws; IMGUI renders on Repaint events only
            if (Instance != this) return;
            var evt = Event.current;
            if (evt == null || evt.type != EventType.Repaint) return;

            var controller = scrController.instance;
            if (controller == null) return;
            var mod = Main.Mod;
            if (mod == null || !mod.Enabled) return;
            if (controller.paused || ADOBase.isLevelSelect || RDC.noHud) return;

            var ui = ADOBase.uiController;
            if (ui != null && ui.txtLevelName != null)
                ui.txtLevelName.gameObject.SetActive(!Settings.resetAutoPlayText);

            if (defaultFont == null)
                defaultFont = Resources.Load<Font>("cjkfont/cjkFonts-regular-normalized");

            UpdateSettingsAndStyles();
            RefreshCachedTexts(controller);

            if (mainStyle == null) return;

            Vector2 screenSize = new(Screen.width, Screen.height);
            Vector2 shadowOffset = new(2, 2);

            DrawLabel(cachedBaseText, cachedBaseShadowText, TextAnchor.UpperRight, Vector2.zero, screenSize, shadowOffset);
            DrawLabel(cachedLeftText, cachedLeftShadowText, TextAnchor.UpperLeft, Vector2.zero, screenSize, shadowOffset);
            DrawLabel(cachedScoreText, cachedScoreShadowText, TextAnchor.LowerCenter, Vector2.zero, screenSize, shadowOffset);

            Vector2 hitPos = GetHitOffsetPos();
            if (ADOBase.isMobile) hitPos -= new Vector2(0, 20);
            DrawLabel(cachedHitOffsetText, cachedHitOffsetShadowText, TextAnchor.LowerCenter, hitPos, screenSize, shadowOffset);

            DrawLabel(cachedComboText, cachedComboShadowText, TextAnchor.UpperCenter, Vector2.zero, screenSize, shadowOffset);
        }

        private static readonly Regex ColorTagRegex = new Regex("<color=[^>]*>", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>
        /// 富文本颜色标签会覆盖 GUIStyle 的阴影颜色，使彩色文字的阴影与正文同色而看起来像重影；
        /// 阴影副本需要把颜色标签统一替换成黑色。
        /// </summary>
        private static string ToShadowText(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf("<color", StringComparison.OrdinalIgnoreCase) < 0)
                return text;
            return ColorTagRegex.Replace(text, "<color=#000000FF>");
        }

        private void DrawLabel(string text, string shadowText, TextAnchor anchor, Vector2 position, Vector2 screenSize, Vector2 shadowOffset)
        {
            if (string.IsNullOrEmpty(text) || mainStyle == null) return;

            mainStyle.alignment = anchor;

            // 阴影仅在开启时绘制，正文始终绘制一次（修复重复叠字）
            // Shadow drawn only when enabled, main text always drawn once (fixes duplicated layers)
            if (Settings.showShadow && shadowStyle != null)
            {
                shadowStyle.alignment = anchor;
                var drawShadow = string.IsNullOrEmpty(shadowText) ? text : shadowText;
                GUI.Label(new Rect(position + shadowOffset, screenSize), drawShadow, shadowStyle);
            }

            GUI.Label(new Rect(position, screenSize), text, mainStyle);
        }

        private static int ComputeSettingsHash(Settings s)
        {
            unchecked
            {
                int h = 17;
                h = h * 31 + s.fontSize;
                h = h * 31 + s.leftOffset;
                h = h * 31 + s.rightOffset;
                h = h * 31 + s.topOffset;
                h = h * 31 + s.downOffset;
                h = h * 31 + (s.showShadow ? 1 : 0);
                h = h * 31 + (s.enableSpeedText ? 1 : 0);
                h = h * 31 + (s.enableMaxSpeedText ? 1 : 0);
                h = h * 31 + (s.enableKPSText ? 1 : 0);
                h = h * 31 + (s.enableMaxKPSText ? 1 : 0);
                h = h * 31 + (s.enableFPSText ? 1 : 0);
                h = h * 31 + (s.enableMarginScaleText ? 1 : 0);
                h = h * 31 + (s.enableAverageAngleText ? 1 : 0);
                h = h * 31 + (s.enableScoreText ? 1 : 0);
                h = h * 31 + (s.enableTimeText ? 1 : 0);
                h = h * 31 + (s.enableTrackText ? 1 : 0);
                h = h * 31 + (s.enableAccuracyText ? 1 : 0);
                h = h * 31 + (s.enableProgressText ? 1 : 0);
                h = h * 31 + (s.enableAttemptsText ? 1 : 0);
                h = h * 31 + (s.enableComboText ? 1 : 0);
                h = h * 31 + (s.enableNextBPMText ? 1 : 0);
                h = h * 31 + (s.enableMemoryUsageText ? 1 : 0);
                h = h * 31 + (s.resetAutoPlayText ? 1 : 0);
                return h;
            }
        }

        private void UpdateSettingsAndStyles()
        {
            var s = Settings;
            int hash = ComputeSettingsHash(s);
            if (stylesReady && hash == lastSettingsHash && mainStyle != null && shadowStyle != null)
                return;

            lastSettingsHash = hash;
            stylesReady = true;
            textSize = s.fontSize;

            mainStyle ??= new GUIStyle(GUIStyle.none);
            shadowStyle ??= new GUIStyle(GUIStyle.none);

            var padding = new RectOffset(s.leftOffset, s.rightOffset, s.topOffset, s.downOffset);
            ConfigureStyle(mainStyle, padding, Color.white);
            ConfigureStyle(shadowStyle, padding, Color.black);

            // 设置变化后所有文本都要重建，下一个变速也重新计算
            baseValid = leftValid = scoreValid = hitOffsetValid = comboValid = false;
            cachedNextBPMSeq = -1;
        }

        private void ConfigureStyle(GUIStyle style, RectOffset padding, Color textColor)
        {
            style.normal.textColor = textColor;
            style.font = defaultFont;
            style.fontSize = Settings.fontSize;
            // 必须显式开启富文本，否则 <color> / <size> 标签会被当成普通文字
            // Rich text must be enabled explicitly, otherwise <color>/<size> tags are rendered literally
            style.richText = true;
            style.padding = padding;
            style.wordWrap = false;
            style.alignment = TextAnchor.UpperLeft;
        }

        private void RefreshCachedTexts(scrController controller)
        {
            // 各区块相互隔离，单个数据源异常不会影响后面的 HUD（例如连击）
            // Blocks are isolated so one faulty data source cannot hide the rest of the HUD
            try { RefreshBaseInfo(controller); } catch (Exception e) { LogErrorOnce(e); }
            try { RefreshLeftUpper(controller); } catch (Exception e) { LogErrorOnce(e); }
            try { RefreshScore(controller); } catch (Exception e) { LogErrorOnce(e); }
            try { RefreshHitOffset(controller); } catch (Exception e) { LogErrorOnce(e); }
            try { RefreshCombo(); } catch (Exception e) { LogErrorOnce(e); }
        }

        private void LogErrorOnce(Exception e)
        {
            int hash = (e.GetType().FullName ?? "").GetHashCode() ^ (e.Message ?? "").GetHashCode();
            if (hash == lastErrorHash) return;
            lastErrorHash = hash;
            Debug.LogWarning($"[InformationDisplay] refresh error: {e}");
        }

        private void RefreshBaseInfo(scrController controller)
        {
            var s = Settings;

            double curBpm = 0, realBpm = 0, maxBpm = 0, maxRealBpm = 0, kps = 0;
            int realKps = 0;
            int maxKpsValue = maxKPS;
            float fpsValue = FPS;
            double marginScale = 100;

            if (s.enableSpeedText)
            {
                var game = scnGame.instance;
                var conductor = scrConductor.instance;
                float levelBPM = conductor != null ? conductor.bpm : 0f;
                if (game != null && game.levelData != null)
                    levelBPM = game.levelData.bpm;

                currentBPM = levelBPM;
                realBpm = levelBPM;

                if (controller.currentSeqID != 0)
                    realBpm = GetRealBPM(controller, levelBPM);

                var planetarySystem = GetPlanetarySystem();
                if (planetarySystem != null && planetarySystem.speed != 0)
                    currentBPM = levelBPM * planetarySystem.speed;

                float pitch;
                if (game != null && game.levelData != null)
                    pitch = game.levelData.pitch / 100f;
                else if (conductor != null && conductor.song != null)
                    pitch = conductor.song.pitch;
                else
                    pitch = 1f;
                if (ADOBase.isScnGame)
                    pitch *= GCS.currentSpeedTrial;

                float playbackSpeed = scnEditor.instance == null ? 1 : scnEditor.instance.playbackSpeed;
                currentBPM *= playbackSpeed * pitch;
                realBpm *= playbackSpeed * pitch;
                if (maxRealBPM < realBpm) maxRealBPM = realBpm;
                kps = realBpm / 60;

                curBpm = currentBPM;
                maxRealBpm = maxRealBPM;
                var lm = ADOBase.lm;
                maxBpm = lm != null ? lm.highestBPM * playbackSpeed * pitch : 0;
                realKps = rateTracker.GetCallsPerSecond();
            }

            if (s.enableMarginScaleText)
            {
                marginScale = controller.currFloor == null
                    ? 100
                    : Math.Round(controller.currFloor.marginScale * 100);
            }

            bool changed = !baseValid
                || snapCurBpm != curBpm
                || snapRealBpm != realBpm
                || snapMaxBpm != maxBpm
                || snapMaxRealBpm != maxRealBpm
                || snapKps != kps
                || snapRealKps != realKps
                || snapMaxKps != maxKpsValue
                || snapFps != fpsValue
                || snapMarginScale != marginScale
                || !string.Equals(snapNextBpm, cachedNextBPM, StringComparison.Ordinal);
            if (!changed) return;

            snapCurBpm = curBpm;
            snapRealBpm = realBpm;
            snapMaxBpm = maxBpm;
            snapMaxRealBpm = maxRealBpm;
            snapKps = kps;
            snapRealKps = realKps;
            snapMaxKps = maxKpsValue;
            snapFps = fpsValue;
            snapMarginScale = marginScale;
            snapNextBpm = cachedNextBPM;
            baseValid = true;

            var sb = displayBuilder.Clear();

            if (s.enableSpeedText)
            {
                sb.AppendLine($"{T("当前BPM", "Current BPM")}: {curBpm:F4}" +
                              (cachedNextBPM.Length > 0 ? $" | {T("下一个", "Next")}: {cachedNextBPM}" : "") +
                              (s.enableMaxSpeedText ? $" | {T("最大", "Max")}: {maxBpm:F4}" : ""));
                sb.AppendLine($"{T("实际BPM", "Real BPM")}: {realBpm:F4}" + (s.enableMaxSpeedText ? $" | {T("最大", "Max")}: {maxRealBpm:F4}" : ""));
                if (s.enableKPSText)
                {
                    sb.AppendLine($"KPS: {kps:F4}" + (s.enableMaxKPSText ? $" | {T("最大", "Max")}: {(maxRealBPM / 60):F4}" : ""));
                    sb.AppendLine($"{T("实际KPS", "Real KPS")}: {realKps}" + (s.enableMaxKPSText ? $" | {T("最大", "Max")}: {maxKpsValue}" : ""));
                }
            }

            if (s.enableFPSText)
            {
                sb.AppendLine($"FPS: {fpsValue}");
            }

            if (s.enableMarginScaleText)
            {
                sb.AppendLine();
                sb.AppendLine($"{T("判定区间", "Margin Scale")}: {marginScale}%");
            }

            cachedBaseText = sb.ToString();
            cachedBaseShadowText = ToShadowText(cachedBaseText);
        }

        private static PlanetarySystem? GetPlanetarySystem()
        {
            var manager = scrPlayerManager.instance;
            if (manager == null || manager.players == null || manager.players.Length == 0) return null;
            var player = manager.players[0];
            return player != null ? player.planetarySystem : null;
        }

        private static double GetRealBPM(scrController controller, double bpm)
        {
            if (controller.currFloor == null)
                return bpm;

            var next = controller.currFloor.nextfloor;
            if (next != null)
            {
                double entryTime = controller.currFloor.entryTime;
                double nextEntryTime = next.entryTime;
                double delta = nextEntryTime - entryTime;
                return delta > 0 ? 60 / delta : bpm;
            }

            var planetarySystem = GetPlanetarySystem();
            return planetarySystem != null ? bpm * planetarySystem.speed : bpm;
        }

        private void RefreshLeftUpper(scrController controller)
        {
            var s = Settings;

            int timeNow = 0, timeTotal = 0;
            bool hasMusic = false;
            if (s.enableTimeText)
            {
                var conductor = scrConductor.instance;
                if (conductor != null)
                {
                    var song = conductor.song;
                    var clip = song != null ? song.clip : null;
                    hasMusic = clip != null;
                    if (clip != null && song != null)
                    {
                        timeNow = (int)song.time;
                        timeTotal = (int)clip.length;
                    }
                    else if (controller.currFloor != null)
                    {
                        timeNow = (int)controller.currFloor.entryTime;
                        var lm = ADOBase.lm;
                        if (lm != null && lm.listFloors != null && lm.listFloors.Count > 0)
                            timeTotal = (int)lm.listFloors[lm.listFloors.Count - 1].entryTime;
                    }
                }
            }

            int seq = controller.currentSeqID;
            int floorCount = 1;
            var levelMaker = ADOBase.lm;
            if (levelMaker != null && levelMaker.listFloors != null && levelMaker.listFloors.Count > 0)
                floorCount = levelMaker.listFloors.Count;

            float acc = 0f, xAcc = 0f;
            var mistakes = controller.mistakesManager;
            if (s.enableAccuracyText && mistakes != null)
            {
                acc = mistakes.percentAcc;
                xAcc = mistakes.percentXAcc;
            }

            int deaths = scrController.deaths;

            string levelName = "", debugText = "";
            if (s.resetAutoPlayText)
            {
                string artist = "";
                string song = "";
                if (!controller.gameworld)
                {
                    var game = scnGame.instance;
                    if (game != null && game.levelData != null)
                    {
                        artist = game.levelData.artist;
                        song = game.levelData.song;
                    }
                }
                else
                {
                    var ui = ADOBase.uiController;
                    if (ui != null && ui.txtLevelName != null)
                        song = ui.txtLevelName.text;
                }

                if (string.IsNullOrEmpty(artist)) levelName = song ?? "";
                else if (string.IsNullOrEmpty(song)) levelName = artist;
                else levelName = artist + " - " + song;

                var ui2 = ADOBase.uiController;
                if (ui2 != null && ui2.txtDebug != null)
                    debugText = ui2.txtDebug.text ?? "";
            }

            float memory = memoryUsage;

            bool changed = !leftValid
                || snapTimeNow != timeNow || snapTimeTotal != timeTotal || snapHasMusic != hasMusic
                || snapSeq != seq || snapFloorCount != floorCount
                || snapAcc != acc || snapXAcc != xAcc
                || snapDeaths != deaths
                || snapMemory != memory
                || !string.Equals(snapLevelName, levelName, StringComparison.Ordinal)
                || !string.Equals(snapDebugText, debugText, StringComparison.Ordinal);
            if (!changed) return;

            snapTimeNow = timeNow;
            snapTimeTotal = timeTotal;
            snapHasMusic = hasMusic;
            snapSeq = seq;
            snapFloorCount = floorCount;
            snapAcc = acc;
            snapXAcc = xAcc;
            snapDeaths = deaths;
            snapMemory = memory;
            snapLevelName = levelName;
            snapDebugText = debugText;
            leftValid = true;

            var sb = displayBuilder.Clear();

            if (s.enableTimeText)
            {
                var now = TimeSpan.FromSeconds(timeNow);
                var tot = TimeSpan.FromSeconds(timeTotal);
                sb.AppendLine($"{now.Minutes}:{now.Seconds:D2}/{tot.Minutes}:{tot.Seconds:D2}");
            }

            if (s.enableTrackText)
            {
                sb.AppendLine($"{T("当前轨道", "Current Track")}: {seq}/{floorCount - 1}");
            }

            if (s.enableAccuracyText)
            {
                Color color = mistakes != null && mistakes.percentXAcc.Equals(1f)
                    ? FullAccColor
                    : Color.white;
                string hex = color.ToHex();
                sb.AppendLine($"{T("精准度", "Accuracy")}: <color={hex}>{acc * 100f}%</color>");
                sb.AppendLine($"X{T("精准度", " Accuracy")}: <color={hex}>{xAcc * 100f}%</color>");
            }

            if (s.enableProgressText)
            {
                float progress = floorCount > 1 ? seq * 1f / (floorCount - 1) * 100f : 0f;
                sb.AppendLine($"{T("进度", "Progress")}: {progress:F2}%");
            }

            if (s.enableAttemptsText)
            {
                sb.AppendLine($"{T("尝试次数", "Attempts")}: {deaths}");
            }

            if (s.resetAutoPlayText)
            {
                sb.AppendLine(levelName);
                var colors = RDConstants.data.hitMarginColoursUI;
                sb.AppendLine($"<color={colors.colourPerfect.ToHex()}>{debugText}</color>");
            }
            else
            {
                sb.AppendLine();
            }

            if (s.enableMemoryUsageText)
            {
                sb.AppendLine($"{T("内存占用", "Memory Usage")}: {memory:F2} MB");
            }

            cachedLeftText = sb.ToString();
            cachedLeftShadowText = ToShadowText(cachedLeftText);
        }

        private void RefreshScore(scrController controller)
        {
            if (!Settings.enableScoreText)
            {
                cachedScoreText = "";
                cachedScoreShadowText = "";
                scoreValid = true;
                return;
            }

            scrMarginTracker? tracker = null;
            var manager = scrPlayerManager.instance;
            if (manager != null && manager.players != null && manager.players.Length > 0 && manager.players[0] != null)
                tracker = manager.players[0].marginTracker;
            if (tracker == null)
            {
                cachedScoreText = "";
                cachedScoreShadowText = "";
                return;
            }

            int failOverload = tracker.GetHits(HitMargin.FailOverload);
            int tooEarly = tracker.GetHits(HitMargin.TooEarly);
            int veryEarly = tracker.GetHits(HitMargin.VeryEarly);
            int earlyPerfect = tracker.GetHits(HitMargin.EarlyPerfect);
            // 兼容 3.3.x (Perfect) 与 3.4+ (PerfectMinus/XPerfect/PerfectPlus)
            int perfect = Compat.GetPerfectHits(tracker);
            int latePerfect = tracker.GetHits(HitMargin.LatePerfect);
            int veryLate = tracker.GetHits(HitMargin.VeryLate);
            int tooLate = tracker.GetHits(HitMargin.TooLate);
            int failMiss = tracker.GetHits(HitMargin.FailMiss);
            int auto = tracker.GetHits(HitMargin.Auto);

            bool changed = !scoreValid
                || snapHits[0] != failOverload || snapHits[1] != tooEarly || snapHits[2] != veryEarly
                || snapHits[3] != earlyPerfect || snapHits[4] != perfect || snapHits[5] != latePerfect
                || snapHits[6] != veryLate || snapHits[7] != tooLate || snapHits[8] != failMiss
                || snapHits[9] != auto;
            if (!changed) return;

            snapHits[0] = failOverload;
            snapHits[1] = tooEarly;
            snapHits[2] = veryEarly;
            snapHits[3] = earlyPerfect;
            snapHits[4] = perfect;
            snapHits[5] = latePerfect;
            snapHits[6] = veryLate;
            snapHits[7] = tooLate;
            snapHits[8] = failMiss;
            snapHits[9] = auto;
            scoreValid = true;

            var colors = RDConstants.data.hitMarginColoursUI;
            var s = scoreBuilder.Clear();
            s.Append(Result(failOverload, colors.colourFail));
            s.Append(' ');
            s.Append(Result(tooEarly, colors.colourTooEarly));
            s.Append(' ');
            s.Append(Result(veryEarly, colors.colourVeryEarly));
            s.Append(' ');
            s.Append(Result(earlyPerfect, colors.colourLittleEarly));
            s.Append(' ');
            s.Append(Result(perfect, colors.colourPerfect, auto));
            s.Append(' ');
            s.Append(Result(latePerfect, colors.colourLittleLate));
            s.Append(' ');
            s.Append(Result(veryLate, colors.colourVeryLate));
            s.Append(' ');
            s.Append(Result(tooLate, colors.colourTooLate));
            s.Append(' ');
            s.Append(Result(failMiss, colors.colourFail));
            cachedScoreText = s.ToString();
            cachedScoreShadowText = ToShadowText(cachedScoreText);

            static string Result(int resultCount, Color color, int autoCount = 0)
            {
                return autoCount == 0
                    ? $"<color={color.ToHex()}>{resultCount}</color>"
                    : $"<color={color.ToHex()}>{resultCount}({autoCount})</color>";
            }
        }

        private void RefreshHitOffset(scrController controller)
        {
            bool show = Settings.enableAverageAngleText && Persistence.hitErrorMeterSize != ErrorMeterSize.Off;
            float angle = 0f;
            bool hasAngle = false;

            if (show && averageAngle != null && controller.errorMeter != null)
            {
                angle = averageAngle(controller.errorMeter);
                hasAngle = true;
            }

            if (hitOffsetValid && snapHasAverageAngle == hasAngle && (!hasAngle || snapAverageAngle == angle))
                return;

            snapHasAverageAngle = hasAngle;
            snapAverageAngle = angle;
            hitOffsetValid = true;
            cachedHitOffsetText = hasAngle ? $"{angle:N2}°" : "";
            cachedHitOffsetShadowText = ToShadowText(cachedHitOffsetText);
        }

        private void RefreshCombo()
        {
            if (!Settings.enableComboText)
            {
                cachedComboText = "";
                cachedComboShadowText = "";
                comboValid = true;
                return;
            }

            if (comboValid && snapCombo == combo) return;

            snapCombo = combo;
            comboValid = true;
            cachedComboText = $"{Size("Combo", 60)}\n{combo}";
            cachedComboShadowText = ToShadowText(cachedComboText);
        }

        private Vector2 GetHitOffsetPos()
        {
            if (Persistence.hitErrorMeterShape == ErrorMeterShape.Curved) return new(0, -40);
            switch (Persistence.hitErrorMeterSize)
            {
                case ErrorMeterSize.ExtraLarge:
                    return new(0, -130);
                case ErrorMeterSize.Large:
                    return new(0, -110);
                case ErrorMeterSize.Normal:
                    return new(0, -95);
                case ErrorMeterSize.Small:
                    return new(0, -75);
                default: return new(114514, 1919810);
            }
        }

        /// <summary>
        /// 计算下一个变速事件（较重操作，只在轨道变化时调用）
        /// </summary>
        private string ComputeNextSetBPM()
        {
            if (!Settings.enableNextBPMText)
                return "";

            var game = scnGame.instance;
            var levelData = game != null ? game.levelData : null;
            if (levelData == null)
                return "";

            var controller = scrController.instance;
            int currentSeq = controller != null ? controller.currentSeqID : 0;

            float pitch = levelData.pitch / 100f;
            if (ADOBase.isScnGame)
                pitch *= GCS.currentSpeedTrial;

            float playbackSpeed = scnEditor.instance == null ? 1 : scnEditor.instance.playbackSpeed;

            var events = levelData.levelEvents;
            if (events == null) return "";

            foreach (var evt in events)
            {
                if (evt.eventType != LevelEventType.SetSpeed)
                    continue;
                if (evt.floor <= currentSeq)
                    continue;

                var speedType = (SpeedType)evt["speedType"];

                double nextBpm;
                if (speedType == SpeedType.Bpm)
                {
                    nextBpm = Convert.ToDouble(evt["beatsPerMinute"]);
                }
                else
                {
                    // 倍速类型：基于当前基础BPM直接计算 / Multiplier type: compute from current base BPM
                    double multiplier = Convert.ToDouble(evt["bpmMultiplier"]);
                    nextBpm = currentBPM * multiplier;
                }

                nextBpm *= playbackSpeed * pitch;
                return $"{nextBpm:F4}";
            }

            return "";
        }

        private static string Size(string str, int size)
        {
            return "<size=" + size + ">" + str + "</size>";
        }

        private static string T(string zh, string en)
        {
            return RDString.language == SystemLanguage.English ? en : zh;
        }
    }
}
