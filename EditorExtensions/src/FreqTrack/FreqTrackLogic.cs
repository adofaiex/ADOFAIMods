using System;
using System.Collections.Generic;

namespace EditorExtensions.FreqTrack
{
    // 跳变标记拍生成纯逻辑（与 EditorExtensions/FreqTrack/FreqTrackUI.cs 内实现保持一致）
    public static class FreqTrackLogic
    {
        // 一块砖的时长（单位：设定 BPM 下的拍）——手作风格口径 mod(180-(exit-entry),360)/180。
        // 注意：与游戏 scrMisc.GetAngleMoved（mod(exit-entry,360)/180）不同，但手作参考关卡
        // 标记对(落点=w−180)在此口径下守恒(tA+tB≡t0)，游戏实际会快 1 拍（可接受）。
        public static double TileBeats(double entry, double exit)
        {
            double d = exit - entry;
            double m = ((180 - d) % 360 + 360) % 360;
            return m / 180.0;
        }

        public static double NormalizeAngle(double a)
        {
            return ((a % 360) + 360) % 360;
        }

        // 30 种缓速函数（t∈[0,1] → eased）：0 Linear, 1-3 Sine, 4-6 Quad, 7-9 Cubic, 10-12 Quart,
        // 13-15 Quint, 16-18 Expo, 19-21 Circ, 22-24 Back, 25-27 Elastic, 28-29 Bounce(In/Out)
        private static double OutBounce(double t)
        {
            const double n1 = 7.5625, d1 = 2.75;
            if (t < 1 / d1) return n1 * t * t;
            else if (t < 2 / d1) { t -= 1.5 / d1; return n1 * t * t + 0.75; }
            else if (t < 2.5 / d1) { t -= 2.25 / d1; return n1 * t * t + 0.9375; }
            else { t -= 2.625 / d1; return n1 * t * t + 0.984375; }
        }

        public static double Ease(double t, int type)
        {
            if (t <= 0) return 0;
            if (t >= 1) return 1;
            switch (type)
            {
                case 0: return t; // Linear
                case 1: return 1 - Math.Cos(t * Math.PI / 2); // InSine
                case 2: return Math.Sin(t * Math.PI / 2); // OutSine
                case 3: return -(Math.Cos(Math.PI * t) - 1) / 2; // InOutSine
                case 4: return t * t; // InQuad
                case 5: return t * (2 - t); // OutQuad
                case 6: return t < 0.5 ? 2 * t * t : -1 + (4 - 2 * t) * t; // InOutQuad
                case 7: return t * t * t; // InCubic
                case 8: return (t - 1) * (t - 1) * (t - 1) + 1; // OutCubic
                case 9: return t < 0.5 ? 4 * t * t * t : (t - 1) * (2 * t - 2) * (2 * t - 2) + 1; // InOutCubic
                case 10: return t * t * t * t; // InQuart
                case 11: return 1 - (t - 1) * (t - 1) * (t - 1) * (t - 1); // OutQuart
                case 12: return t < 0.5 ? 8 * t * t * t * t : 1 - 8 * (t - 1) * (t - 1) * (t - 1) * (t - 1); // InOutQuart
                case 13: return t * t * t * t * t; // InQuint
                case 14: return 1 + (t - 1) * (t - 1) * (t - 1) * (t - 1) * (t - 1); // OutQuint
                case 15: return t < 0.5 ? 16 * t * t * t * t * t : 1 + 16 * (t - 1) * (t - 1) * (t - 1) * (t - 1) * (t - 1); // InOutQuint
                case 16: return t == 0 ? 0 : Math.Pow(2, 10 * t - 10); // InExpo
                case 17: return t >= 1 ? 1 : 1 - Math.Pow(2, -10 * t); // OutExpo
                case 18: return t == 0 ? 0 : t >= 1 ? 1 : t < 0.5 ? Math.Pow(2, 20 * t - 10) / 2 : (2 - Math.Pow(2, -20 * t + 10)) / 2; // InOutExpo
                case 19: return 1 - Math.Sqrt(1 - t * t); // InCirc
                case 20: return Math.Sqrt(1 - (t - 1) * (t - 1)); // OutCirc
                case 21: return t < 0.5 ? (1 - Math.Sqrt(1 - 4 * t * t)) / 2 : (Math.Sqrt(1 - (2 * t - 3) * (2 * t - 3)) + 1) / 2; // InOutCirc
                case 22: return 2.70158 * t * t * t - 1.70158 * t * t; // InBack
                case 23: return 1 + 2.70158 * (t - 1) * (t - 1) * (t - 1) + 1.70158 * (t - 1) * (t - 1); // OutBack
                case 24: // InOutBack
                    {
                        const double c1 = 1.70158, c2 = c1 * 1.525;
                        return t < 0.5 ? (Math.Pow(2 * t, 2) * ((c2 + 1) * 2 * t - c2)) / 2
                                       : (Math.Pow(2 * t - 2, 2) * ((c2 + 1) * (2 * t - 2) + c2) + 2) / 2;
                    }
                case 25: // InElastic
                    { const double c4 = 2 * Math.PI / 3; return -Math.Pow(2, 10 * t - 10) * Math.Sin((t * 10 - 10.75) * c4); }
                case 26: // OutElastic
                    { const double c4 = 2 * Math.PI / 3; return Math.Pow(2, -10 * t) * Math.Sin((t * 10 - 0.75) * c4) + 1; }
                case 27: // InOutElastic
                    { const double c5 = 2 * Math.PI / 4.5; return t < 0.5 ? -(Math.Pow(2, 20 * t - 10) * Math.Sin((20 * t - 11.125) * c5)) / 2 : (Math.Pow(2, -20 * t + 10) * Math.Sin((20 * t - 11.125) * c5)) / 2 + 1; }
                case 28: return 1 - OutBounce(1 - t); // InBounce
                case 29: return OutBounce(t); // OutBounce
                default: return t;
            }
        }

        // 标记点时间戳：生成时记录每个标记 target 块的序列位置与累计拍位（相对段起点）。
        // 用于"标记时间戳逐差对比"校验（CLI --mode level 输出），逐差定位间隔异常的标记。
        public struct MarkerStamp
        {
            public int Floor;     // target 的 1-based floor（相对段起点）
            public double Beat;   // target 起点累计拍（手作口径）
        }

        // ================= 统一标记拍 target 选择（滑音/内外圈共用） =================
        // 给定 would-be 块（入口 entry → 落点 w，正常时长 t0）与候选 target 角，
        // 判定能否以标记对覆盖：tA=TileBeats(entry,target)、tB=TileBeats(target,landing)，
        // 要求 tA+tB≡t0（零漂移，手作口径）且 tA,tB≥0.05 拍。

        // 精确放置：落点固定 w−180（与手作参考一致，跳变感强）。
        // 下限放宽到 0.00001 拍：允许极短跳变（如 tA=0.003），保留 target 使标记间隔精确 intervalBeats。
        private static bool TryExact(double entry, double w, double t0, int tgt, out double landing)
        {
            double ta = TileBeats(entry, tgt);
            double tb = TileBeats(tgt, NormalizeAngle(w - 180));
            if (ta >= 0.00001 && tb >= 0.00001 && Math.Abs(ta + tb - t0) < 1e-9)
            {
                landing = NormalizeAngle(w - 180);
                return true;
            }
            landing = 0;
            return false;
        }

        // 危险区落点微调：tB := t0−tA，落点 = tgt + 180 − tB×180（不再固定 w−180，后续整体相位偏移）。
        private static bool TryAdjusted(double entry, double t0, int tgt, out double landing)
        {
            double ta = TileBeats(entry, tgt);
            double need = t0 - ta;
            if (need >= 0.00001)
            {
                double land = NormalizeAngle(tgt + 180 - need * 180);
                double tb = TileBeats(tgt, land);
                if (tb >= 0.00001 && Math.Abs(ta + tb - t0) < 1e-9)
                {
                    landing = land;
                    return true;
                }
            }
            landing = 0;
            return false;
        }

        // 统一选择：依次尝试 t1 精确 → t2 精确 → t1 微调 → t2 微调。
        // 返回 true 时 markTarget/landing 为选中的 target 与落点（tA+tB≡t0 零漂移）；
        // 返回 false 时两候选均不可行（调用方应跳过该网格点）。
        private static bool TryPlaceMarker(double entry, double w, double t0, int t1, int t2, out int markTarget, out double landing)
        {
            if (TryExact(entry, w, t0, t1, out landing)) { markTarget = t1; return true; }
            if (TryExact(entry, w, t0, t2, out landing)) { markTarget = t2; return true; }
            if (TryAdjusted(entry, t0, t1, out landing)) { markTarget = t1; return true; }
            if (TryAdjusted(entry, t0, t2, out landing)) { markTarget = t2; return true; }
            markTarget = t1;
            landing = 0;
            return false;
        }

        /// <summary>
        /// 生成新砖块的角度序列（不含起点砖块）。
        /// markerEveryTiles > 0 时，每隔该数量的砖块把一块替换为两块的跳变标记拍：
        /// 先跳到特殊角 target，再落回旋转 180° 的位置；两块合计时长精确等于一块正常时长（节奏不变），
        /// 且两块各自时长 ≥ 0.05 拍。target 优先按"路径在右半圈跳 180°、左半圈跳 0°"的规则选择
        /// （与手作参考一致），规则角不满足节奏要求时回退另一侧；
        /// 标记 would-be 落在危险区（0° 附近/180° 附近）时，标记提前到危险区前最后一个合法位置
        /// （如 would-be 0° → 345°），与手作参考段的处理方式一致，并移除被跳过的正常砖。
        /// </summary>
        public static List<double> AddSegmentsAsFloor(double angle, int count, double angleOffset = 0, int markerEveryTiles = 0)
        {
            var segments = new List<double>();
            double current = angleOffset;
            if (markerEveryTiles <= 0)
            {
                for (int i = 1; i < count; i++)
                {
                    current += angle;
                    segments.Add(current);
                }
                return segments;
            }

            double normalBeats = TileBeats(0, angle);
            int nextMarker = markerEveryTiles;
            for (int i = 1; i < count; i++)
            {
                current += angle;
                if (i == nextMarker)
                {
                    double? chosen = null;
                    int back = 0;
                    for (int k = 0; k < markerEveryTiles - 1; k++)
                    {
                        double w = NormalizeAngle(current - k * angle);
                        double theta = w - angle;
                        int ruleTarget = w <= 180 ? 180 : 0;
                        // 共用统一 target 选择：规则角精确 → 另一侧精确（与手作参考一致，仅精确不放微调）
                        if (TryExact(theta, w, normalBeats, ruleTarget, out _))
                            chosen = ruleTarget;
                        else if (TryExact(theta, w, normalBeats, 180 - ruleTarget, out _))
                            chosen = 180 - ruleTarget;
                        if (chosen != null) { back = k; break; }
                    }
                    if (chosen == null)
                    {
                        nextMarker++;
                        segments.Add(current);
                        continue;
                    }
                    if (back > 0)
                        segments.RemoveRange(segments.Count - back, back);
                    current -= back * angle + 180; // 落点 = would-be − 180（手作风格）
                    segments.Add(chosen.Value);
                    segments.Add(current);
                    nextMarker += markerEveryTiles;
                }
                else
                {
                    segments.Add(current);
                }
            }
            return segments;
        }

        // 滑音（按时长）：频率从 startHz 按音分线性（指数）渐变到 endHz，持续 durationSeconds 秒；
        // 每块砖的时长 = 1/当前瞬时频率（时间按 1/频率 步进），砖块数由频率曲线自动推导；
        // BPM 事件保持起始单个事件（中途不调速，仅靠角度变化实现）；
        // 外圈时频率越高 |角度| 越小、圈越大（反之越小），频率跨过下限会翻转转向（限制后续再加）
        // intervalBeats > 0 时，按严格拍网格插入跳变标记拍对：
        // 标记块必须精确覆盖 intervalBeats 拍网格点，target 拍位精确 = 网格点（0 误差）。
        // tA = nextMarker − beatCursor；target 角度 = entry + (180 − tA×180) 使 TileBeats(entry,target)=tA；
        // 落点角度 = target + (180 − tB×180)，tB = t0 − tA，保持 tA+tB≡t0 守恒（零漂移）；
        // tA/tB < 0.00001 拍不可行时跳过该网格点（推进到下一网格点，避免连续跳过）。
        public static List<double> AddSegmentsAsFloorGlideDur(double startHz, double endHz, double durationSeconds, double hzFormBPM, double bpmFactor, bool outerLoop, double angleOffset = 0, double intervalBeats = 0, List<MarkerStamp>? markers = null, double targetBeats = 0, int targetCount = 0, int easeType = -1)
        {
            var segments = new List<double>();
            double current = NormalizeAngle(angleOffset);
            double deltaCents = 1200 * Math.Log(endHz / startHz, 2);
            // 自动时间分辨率（subdiv）：保证每块拍数 ≤ intervalBeats，避免 intervalBeats 过密时
            // 低频块（每块 t0 可能 > 1 拍@设定BPM）跨多个网格点导致无法精确标记。
            // 用最低频率估算最大块拍数，subdiv = ceil(t0Max / intervalBeats)，每周期等分 subdiv 块。
            int subdiv = 1;
            if (intervalBeats > 0)
            {
                double fmin = Math.Min(startHz, endHz);
                double angleMax = outerLoop
                    ? 180 - 360 * hzFormBPM * bpmFactor / fmin
                    : 180 - 180 * hzFormBPM * bpmFactor / fmin;
                double t0Max = TileBeats(0, NormalizeAngle(angleMax));
                subdiv = Math.Max(1, (int)Math.Ceiling(t0Max / intervalBeats));
                if (subdiv > 64) subdiv = 64; // 上限保护
            }
            double t = 0;
            double beatCursor = 0;
            double nextMarker = intervalBeats;
            int safety = 0;
            // 停止条件：按时长 / 按目标拍数(targetBeats) / 按目标块数(targetCount)；UI 滑音用拍数或块数控制总砖块数
            bool byBeatsStop = targetBeats > 0;
            bool byCountStop = targetCount > 0;
            while (safety++ < 1000000)
            {
                if (t >= durationSeconds) break;
                if (byBeatsStop && beatCursor >= targetBeats) break;
                if (byCountStop && segments.Count >= targetCount) break;
                // 频率渐变进度：按时长→时间进度；按拍数→拍数进度；按块数→块数进度
                // （duration 极大/按块数停止时 progress=t/duration≈0 会导致 freq 恒为起始值、角度不渐变）
                double progress;
                if (byBeatsStop) progress = Math.Min(beatCursor / targetBeats, 1.0);
                else if (byCountStop) progress = Math.Min((double)segments.Count / targetCount, 1.0);
                else progress = durationSeconds > 0 ? t / durationSeconds : 0;
                // 频率曲线：easeType<0 音分线性(指数)；否则 Hz 线性 + 30 种缓速
                double freq;
                if (easeType < 0)
                    freq = startHz * Math.Pow(2, deltaCents * progress / 1200);
                else
                    freq = startHz + (endHz - startHz) * Ease(progress, easeType);
                double angle = outerLoop
                    ? 180 - 360 * hzFormBPM * bpmFactor / freq
                    : 180 - 180 * hzFormBPM * bpmFactor / freq;
                // 拍数均分拆块：手作口径 TileBeats=(180-d)/180 非线性，角度均分会让每原块多 (subdiv-1) 拍；
                // 用 stepAngle = 180-(180-angle)/subdiv 使每小块 t0 = 原t0/subdiv，总拍守恒。
                double stepAngle = 180 - (180 - angle) / subdiv; // 每个 subdiv 小块的旋转角度（保证 t0 均分）
                double stepT = (1.0 / freq) / subdiv; // 每个 subdiv 小块的时长
                for (int s = 0; s < subdiv; s++)
                {
                    double entry = current;
                    double w = NormalizeAngle(current + stepAngle);
                    double t0 = TileBeats(entry, w);
                    if (intervalBeats > 0 && beatCursor + t0 >= nextMarker - 1e-9)
                    {
                        // 精确网格标记（方案G，0 误差）：target 拍位精确 = 网格点 nextMarker。
                        // tA = nextMarker - beatCursor；target 角度 = entry + (180 - tA*180) 使 TileBeats(entry,target)=tA；
                        // 落点角度 = target + (180 - tB*180)，tB = t0 - tA，保持 tA+tB≡t0 守恒（零漂移）。
                        double tA = nextMarker - beatCursor;
                        if (tA > 0.00001 && t0 - tA > 0.00001)
                        {
                            double tB = t0 - tA;
                            double markTarget = NormalizeAngle(entry + 180 - tA * 180);
                            double landing = NormalizeAngle(markTarget + 180 - tB * 180);
                            if (markers != null)
                                markers.Add(new MarkerStamp { Floor = segments.Count + 1, Beat = beatCursor + tA }); // = nextMarker
                            segments.Add(markTarget);
                            current = landing;
                            segments.Add(current);
                            beatCursor += t0;
                            nextMarker += intervalBeats;
                            t += stepT;
                            continue;
                        }
                        // 危险区：tA/tB 太短 → 跳过该网格点（推进到下一网格点避免连续跳过）
                        segments.Add(w);
                        current = w;
                        beatCursor += t0;
                        nextMarker += intervalBeats;
                        t += stepT;
                        continue;
                    }
                    segments.Add(w);
                    current = w;
                    beatCursor += t0;
                    t += stepT;
                }
            }
            return segments;
        }

        // 外圈跳变标记拍（拍子网格版，已验证与手作参考逐块一致）
        // 标记落在 intervalBeats 拍网格上（参考：8.000 拍 = tB + 6 正常砖 + tA）；
        // tA 每周期漂移 intervalBeats − 7×正常块时长，累计低于 0.05 拍时下一周期压缩为
        // 5 正常砖 + 标记对，同时 target 在 起始方向+180°/起始方向 间翻转（与手作参考一致）；
        // 末标记的 tB 若使收尾砖不足 0.05 拍，则改用收尾跳：目标 = would-be 本身、落点 = 起始方向；
        // 末尾补 6 正常砖 + 收尾砖（续接 would-be 的规则 target），总拍数恰为 intervalBeats 的整数倍。
        public static List<double> AddSegmentsAsFloorOuter(double angle, int count, double angleOffset = 0, double intervalBeats = 8.0)
        {
            var segments = new List<double>();
            double baseAngle = NormalizeAngle(angleOffset);
            double current = baseAngle;
            double normal = TileBeats(0, angle);
            double target = NormalizeAngle(baseAngle + 180);
            bool compressNext = false;
            int placed = 1;
            int safety = 0;
            // 收尾砖须 ≥ 0.05 拍 → 末标记 tB 不能超过该值
            double lastTbLimit = intervalBeats - 6 * normal - 0.05;
            while (placed < count && safety++ < 100000)
            {
                if (placed + 8 > count)
                {
                    while (placed < count - 1)
                    {
                        current += angle;
                        segments.Add(NormalizeAngle(current));
                        placed++;
                    }
                    double w2 = NormalizeAngle(current + angle);
                    segments.Add(NormalizeAngle(w2 - baseAngle) <= 180 ? NormalizeAngle(baseAngle + 180) : baseAngle);
                    placed++;
                    break;
                }
                int n = compressNext ? 5 : 6;
                compressNext = false;
                for (int i = 0; i < n && placed < count; i++)
                {
                    current += angle;
                    segments.Add(NormalizeAngle(current));
                    placed++;
                }
                if (placed >= count) break;
                double entry = current;
                double w = NormalizeAngle(entry + angle);
                bool last = placed + 10 > count;
                double tA = TileBeats(entry, target);
                double tB = TileBeats(target, NormalizeAngle(w - 180));
                bool closingJump = last && tB > lastTbLimit;
                if (closingJump)
                {
                    // 收尾跳：目标 = would-be 本身，落点 = 起始方向
                    target = w;
                    tA = TileBeats(entry, w);
                }
                segments.Add(target);
                placed++;
                if (placed >= count) break;
                current = closingJump ? baseAngle : NormalizeAngle(w - 180);
                segments.Add(current);
                placed++;
                if (tA + intervalBeats - 7 * normal < 0.05)
                {
                    compressNext = true;
                    target = NormalizeAngle(target + 180);
                }
            }
            return segments;
        }

        // 固定角度严格拍网格版：每块时长恒为 TileBeats(0,angle)，beatCursor 累计，
        // 每跨过 intervalBeats 拍网格点插入跳变标记对（与 glide 的严格拍网格同一套 target 选择逻辑）。
        // 危险区（两 target 均不可行）落点微调 / 跳过网格点，保证总拍 = count×TileBeats(0,angle) 精确无漂移。
        public static List<double> AddSegmentsAsFloorBeatGrid(double angle, int count, double angleOffset = 0, double intervalBeats = 8.0, List<MarkerStamp>? markers = null)
        {
            var segments = new List<double>();
            double current = NormalizeAngle(angleOffset);
            double beatCursor = 0;
            double nextMarker = intervalBeats;
            double lastTB = 0;      // 上一标记对落点的 tB
            int normalCount = 0;    // 上一落点后累计正常砖数
            for (int i = 1; i < count; i++)
            {
                double entry = current;
                double w = NormalizeAngle(current + angle);
                double t0 = TileBeats(entry, w);
                if (intervalBeats > 0 && beatCursor + t0 >= nextMarker - 1e-9)
                {
                    // 候选 target 都守恒时，选使标记间隔最接近 intervalBeats 的：
                    // 间隔 ≈ lastTB(上一落点 tB) + normalCount×t0 + tA(当前标记)
                    double bestScore = double.MaxValue;
                    int bestTarget = -1;
                    double bestLanding = 0;
                    foreach (int cand in new[] { 180, 0 })
                    {
                        if (TryExact(entry, w, t0, cand, out double landing))
                        {
                            double tA = TileBeats(entry, cand);
                            double interval = lastTB + normalCount * t0 + tA;
                            double score = Math.Abs(interval - intervalBeats);
                            if (score < bestScore)
                            {
                                bestScore = score;
                                bestTarget = cand;
                                bestLanding = landing;
                            }
                        }
                    }
                    if (bestTarget >= 0)
                    {
                        if (markers != null)
                            markers.Add(new MarkerStamp { Floor = segments.Count + 1, Beat = beatCursor + TileBeats(entry, bestTarget) });
                        segments.Add(bestTarget);
                        current = bestLanding;
                        segments.Add(current);
                        lastTB = TileBeats(bestTarget, bestLanding);
                        normalCount = 0;
                        beatCursor += t0;
                        nextMarker += intervalBeats;
                        continue;
                    }
                    // 危险区：跳过该网格点（推进到下一网格点避免连续跳过）
                    segments.Add(w);
                    current = w;
                    beatCursor += t0;
                    nextMarker += intervalBeats;
                    normalCount++;
                    continue;
                }
                segments.Add(w);
                current = w;
                beatCursor += t0;
                normalCount++;
            }
            return segments;
        }
    }
}
