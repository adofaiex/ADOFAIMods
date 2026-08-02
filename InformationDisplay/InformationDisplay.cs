using System;
using System.Linq;
using System.Reflection;
using System.Text;
using ADOFAI;
using HarmonyLib;
using InformationDisplay;
using UnityEngine;
using UnityEngine.Profiling;

namespace InformationDisplay
{
    public class InformationDisplay : MonoBehaviour
    {
        public static InformationDisplay Instance;
        
        private Font defaultFont;
        public double maxRealBPM;
        private AccessTools.FieldRef<object,float> averageAngle;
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
        
        private static Settings Settings => Main.Settings;
        
        private void Awake()
        {
            Instance = this; 
            defaultFont = RDString.fontData.font;
            averageAngle = AccessTools.FieldRefAccess<float>(typeof(scrHitErrorMeter), "averageAngle");
            scrUIController.instance.txtDebug.transform.localScale = Settings.resetAutoPlayText ? Vector3.zero : Vector3.one;
            maxKPS = 0;
        }

        public static void ReCreate()
        {
            Destroy(Instance);
            scrController.instance.gameObject.AddComponent<InformationDisplay>();
        }

        private void Update()
        {
            if (!scrController.instance.paused && !ADOBase.isLevelSelect && !RDC.noHud && Main.Mod.Enabled)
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
                textSize = Settings.fontSize;
                
                // 只在轨道变化时重新计算下一个变速 / Only recompute next BPM when floor changes
                if (scrController.instance.currentSeqID != cachedNextBPMSeq)
                {
                    cachedNextBPM = ComputeNextSetBPM();
                    cachedNextBPMSeq = scrController.instance.currentSeqID;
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
            if (!scrController.instance.paused && !ADOBase.isLevelSelect && !RDC.noHud && Main.Mod.Enabled)
            {
                ADOBase.uiController.txtLevelName.gameObject.SetActive(!Settings.resetAutoPlayText);
                if (defaultFont == null) defaultFont = Resources.Load<Font>("cjkfont/cjkFonts-regular-normalized");
                GUIStyle style = new(GUIStyle.none)
                {
                    normal =
                    {
                        textColor = Color.white
                    },
                    font = defaultFont,
                    fontSize = textSize,
                    padding = new (Settings.leftOffset, Settings.rightOffset,
                        Settings.topOffset, Settings.downOffset)
                };
                Vector2 size = new(Screen.width, Screen.height);

                GUIStyle shadowStyle = new GUIStyle(style);
                if (Settings.showShadow) shadowStyle.normal.textColor = Color.black;

                style.alignment = TextAnchor.UpperRight;
                shadowStyle.alignment = TextAnchor.UpperRight;
                Vector2 shadowOffset = new Vector2(2, 2);
                GUI.Label(new Rect(shadowOffset, size), GetBaseDisplayInfo(), shadowStyle);
                if (Settings.showShadow) GUI.Label(new Rect(Vector2.zero, size), GetBaseDisplayInfo(), style);

                style.alignment = TextAnchor.UpperLeft;
                shadowStyle.alignment = TextAnchor.UpperLeft;
                GUI.Label(new Rect(shadowOffset, size), GetLeftUpperContent(), shadowStyle);
                if (Settings.showShadow) GUI.Label(new Rect(Vector2.zero, size), GetLeftUpperContent(), style);

                TextAnchor scoreAnchor = TextAnchor.LowerCenter;
                style.alignment = scoreAnchor;
                shadowStyle.alignment = scoreAnchor;
                GUI.Label(new Rect(shadowOffset, size), GetCurrentScore(), shadowStyle);
                if (Settings.showShadow) GUI.Label(new Rect(Vector2.zero, size), GetCurrentScore(), style);
                
                Vector2 pos = GetHitOffsetPos();
                pos -= ADOBase.isMobile ? new Vector2(0, 20) : Vector2.zero;
                GUI.Label(new Rect(pos + shadowOffset, size), GetHitOffset(), shadowStyle);
                if (Settings.showShadow) GUI.Label(new Rect(pos, size), GetHitOffset(), style);

                style.alignment = TextAnchor.UpperCenter;
                shadowStyle.alignment = TextAnchor.UpperCenter;
                GUI.Label(new Rect(shadowOffset, size), GetCombo(), shadowStyle);
                if (Settings.showShadow) GUI.Label(new Rect(Vector2.zero, size), GetCombo(), style);
            }
        }

        private static string T(string zh, string en)
        {
            return RDString.language == SystemLanguage.English ? en : zh;
        }

        private string GetBaseDisplayInfo()
        {
            var sb = displayBuilder.Clear();
        
            if (Settings.enableSpeedText)
            {
                float levelBPM = scnGame.instance?.levelData.bpm ?? scrConductor.instance.bpm;
                currentBPM = levelBPM;
                double realBPM = levelBPM;
            
                if (scrController.instance.currentSeqID != 0) realBPM = GetRealBPM(levelBPM);

                if (scrController.instance.planetarySystem.speed != 0)
                {
                    currentBPM = levelBPM * scrController.instance.planetarySystem.speed;
                }

                float pitch = scnGame.instance != null
                    ? scnGame.instance.levelData.pitch / 100f
                    : scrConductor.instance.song.pitch;
                if (ADOBase.isScnGame)
                {
                    pitch *= GCS.currentSpeedTrial;
                }

                float playbackSpeed = scnEditor.instance == null ? 1 : scnEditor.instance.playbackSpeed;
                currentBPM *= playbackSpeed * pitch;
                realBPM *= playbackSpeed * pitch;
                maxRealBPM = maxRealBPM < realBPM ? realBPM : maxRealBPM;
                double kps = realBPM / 60;
                
                sb.AppendLine($"{T("当前BPM", "Current BPM")}: {currentBPM:F4}" +
                              (cachedNextBPM.Length > 0 ? $" | {T("下一个", "Next")}: {cachedNextBPM}" : "") +
                              (Settings.enableMaxSpeedText ? $" | {T("最大", "Max")}: {ADOBase.lm.highestBPM * playbackSpeed * pitch:F4}" :""));
                sb.AppendLine($"{T("实际BPM", "Real BPM")}: {realBPM:F4}" + (Settings.enableMaxSpeedText ? $" | {T("最大", "Max")}: {maxRealBPM:F4}" :""));
                if (Settings.enableKPSText)
                {
                    sb.AppendLine($"KPS: {kps:F4}" + (Settings.enableMaxKPSText ? $" | {T("最大", "Max")}: {(maxRealBPM / 60):F4}" : ""));
                    sb.AppendLine($"{T("实际KPS", "Real KPS")}: {rateTracker.GetCallsPerSecond()}" + (Settings.enableMaxKPSText ? $" | {T("最大", "Max")}: {maxKPS}" : ""));
                }
            }
            
            if (Settings.enableFPSText)
            {
                sb.AppendLine($"FPS: {FPS}");
            }
            
            if (Settings.enableMarginScaleText)
            {
                sb.AppendLine();
                double marginScale = scrController.instance.currFloor == null
                    ? 100
                    : Math.Round(scrController.instance.currFloor.marginScale * 100);
                sb.AppendLine($"{T("判定区间", "Margin Scale")}: {marginScale}%");
            }
            
            return sb.ToString();

            double GetRealBPM(double bpm)
            {
                if (scrController.instance.currFloor == null)
                {
                    return bpm;
                }
                if (scrController.instance.currFloor.nextfloor != null)
                {
                    double entryTime = scrController.instance.currFloor.entryTime;
                    double nextEntryTime = scrController.instance.currFloor.nextfloor.entryTime;
                    return 60 / (nextEntryTime - entryTime);
                }
                return bpm * scrController.instance.planetarySystem.speed;
            }
        }

        private string GetHitOffset()
        {
            if (Settings.enableAverageAngleText && Persistence.hitErrorMeterSize != ErrorMeterSize.Off)
            {
                return $"{averageAngle(ADOBase.controller.errorMeter):N2}°";
            }
            return "";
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

        private string GetCurrentScore()
        {
            if (!Settings.enableScoreText)
            {
                return "";
            }
            
            var colors = RDConstants.data.hitMarginColoursUI;
            int perfect = GetHits(HitMargin.Perfect);
            int earlyPerfect = GetHits(HitMargin.EarlyPerfect);
            int latePerfect = GetHits(HitMargin.LatePerfect);
            int veryEarly = GetHits(HitMargin.VeryEarly);
            int veryLate = GetHits(HitMargin.VeryLate);             
            int tooEarly = GetHits(HitMargin.TooEarly);             
            int failMiss = GetHits(HitMargin.FailMiss);             
            int failOverload = GetHits(HitMargin.FailOverload);             
            int auto = GetHits(HitMargin.Auto);             
            int tooLate = GetHits(HitMargin.TooLate);

            string space = " ";
            var s = scoreBuilder.Clear();
            s.Append(Result(failOverload, colors.colourFail));
            s.Append(space);
            s.Append(Result(tooEarly, colors.colourTooEarly));
            s.Append(space);
            s.Append(Result(veryEarly, colors.colourVeryEarly));
            s.Append(space);
            s.Append(Result(earlyPerfect, colors.colourLittleEarly));
            s.Append(space);
            s.Append(Result(perfect, colors.colourPerfect, auto));
            s.Append(space);
            s.Append(Result(latePerfect, colors.colourLittleLate));
            s.Append(space);
            s.Append(Result(veryLate, colors.colourVeryLate));
            s.Append(space);
            s.Append(Result(tooLate, colors.colourTooLate));
            s.Append(space);
            s.Append(Result(failMiss, colors.colourFail));
            return s.ToString();

            string Result(int resultCount, Color color, int autoCount = 0)
            {
                return autoCount == 0
                    ? $"<color={color.ToHex()}>{resultCount}</color>"
                    : $"<color={color.ToHex()}>{resultCount}({autoCount})</color>";
            }

            int GetHits(HitMargin hitMargin)
            {
                return scrController.instance.playerOne.marginTracker.GetHits(hitMargin);
            }
        }

        private string GetMusicPlayedTime()
        {
            bool hasMusic = scrConductor.instance.song.clip != null;
            TimeSpan now;
            TimeSpan tot;
            if (hasMusic)
            {
                now = TimeSpan.FromSeconds(scrConductor.instance.song.time);
                tot = TimeSpan.FromSeconds(scrConductor.instance.song.clip.length);
            }
            else
            {
                now = TimeSpan.FromSeconds(scrController.instance.currFloor.entryTime);
                tot = TimeSpan.FromSeconds(ADOBase.lm.listFloors.Last().entryTime);
            }
            return $"{now.Minutes}:{now.Seconds:D2}/{tot.Minutes}:{tot.Seconds:D2}";
        }

        private string GetLeftUpperContent()
        {
            var sb = displayBuilder.Clear();
            
            if (Settings.enableTimeText)
            {
                sb.AppendLine(GetMusicPlayedTime());
            }
            
            if (Settings.enableTrackText)
            {
                sb.AppendLine($"{T("当前轨道", "Current Track")}: {scrController.instance.currentSeqID}/{ADOBase.lm.listFloors.Count - 1}");
            }
            
            if (Settings.enableAccuracyText)
            {
                sb.AppendLine($"{T("精准度", "Accuracy")}: {GetAcc()}");
                sb.AppendLine($"X{T("精准度", " Accuracy")}: {GetAcc(true)}");
            }
            
            if (Settings.enableProgressText)
            {
                sb.AppendLine($"{T("进度", "Progress")}: {scrController.instance.currentSeqID * 1f / (ADOBase.lm.listFloors.Count - 1) * 100:F2}%");
            }
            
            if (Settings.enableAttemptsText)
            {
                sb.AppendLine($"{T("尝试次数", "Attempts")}: {scrController.deaths}");
            }

            if (Settings.resetAutoPlayText)
            {
                string artist = "";
                string song;
                if (!scrController.instance.gameworld) {
                    artist = scnGame.instance.levelData.artist;
                    song = scnGame.instance.levelData.song;
                }
                else
                {
                    song = ADOBase.uiController.txtLevelName.text;
                }
                string levelName;
                if (artist.IsNullOrEmpty() || artist.Length < 1)
                {
                    levelName = song;
                }
                else if (song.IsNullOrEmpty() || song.Length < 1)
                {
                    levelName = artist;
                }
                else
                {
                    levelName = artist + " - " + song;
                }
                sb.AppendLine(levelName);
                sb.AppendLine($"<color={RDConstants.data.hitMarginColoursUI.colourPerfect.ToHex()}>{scrUIController.instance.txtDebug.text}</color>");
            }
            else
            {
                sb.AppendLine();
            }
           
            if (Settings.enableMemoryUsageText)
            {
                sb.AppendLine($"{T("内存占用", "Memory Usage")}: {memoryUsage:F2} MB");
            }
            
            return sb.ToString();

            string GetAcc(bool XAcc = false)
            {
                Color color = scrController.instance.mistakesManager.percentXAcc.Equals(1f)
                    ? new Color(255, 218, 0)
                    : Color.white;
                return XAcc
                    ? $"<color={color.ToHex()}>{scrController.instance.mistakesManager.percentXAcc * 100f}%</color>"
                    : $"<color={color.ToHex()}>{scrController.instance.mistakesManager.percentAcc * 100f}%</color>";
            }
        }

        /// <summary>
        /// 计算下一个变速事件（较重操作，只在轨道变化时调用）
        private string ComputeNextSetBPM()
        {
            if (!Settings.enableNextBPMText)
                return "";

            var levelData = scnGame.instance?.levelData;
            if (levelData == null)
                return "";

            int currentSeq = scrController.instance.currentSeqID;

            float pitch = scnGame.instance != null
                ? scnGame.instance.levelData.pitch / 100f
                : scrConductor.instance.song.pitch;
            if (ADOBase.isScnGame)
                pitch *= GCS.currentSpeedTrial;

            float playbackSpeed = scnEditor.instance == null ? 1 : scnEditor.instance.playbackSpeed;

            foreach (var evt in levelData.levelEvents)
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

        private string GetCombo()
        {
            if (Settings.enableComboText)
            {
                return $"{Size("Combo",60)}\n{combo}";
            }

            return "";
        }

        private string Size(string str, int size)
        {
            return "<size=" + size + ">" + str + "</size>";
        }
    }
}