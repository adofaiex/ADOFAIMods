# FreqTrack Usage Guide

**Frequency Track Floor Placing Tool**

An ADOFAI editor mod that automatically places floors along the track according to frequency (pitch). It supports three generation modes: **fixed-frequency segment**, **glide (frequency sweep)**, and **noise segment**, and automatically changes BPM so the pitch exactly matches the input frequency.

---

## 1. Installation & Enable

1. Put the compiled `EditorExtensions` mod into ADOFAI's Mods folder.
2. Open the **Mod Settings** (Unity Mod Manager window) in-game.
3. Tick **Enable FreqTrack**.
4. Optional: switch between **English / 中文** language in settings; tick **Enable FreqTrack Logs** to output detailed debug logs (off by default).

> After switching language the panel text refreshes immediately (including font switching: SourceSans3 for English / Source Han Sans SC for Chinese).

---

## 2. Opening the Panel

In the ADOFAI editor, the FreqTrack panel shows/hides automatically when you **toggle Angle Input Mode** (`ToggleAngleInputMode`, the "Angle" button at the bottom-left of the editor).

The panel works together with a **selected starting floor** — generated floors are inserted after the currently selected floor.

---

## 3. Panel Layout

```
┌─────────────────────────────────────────────┐
│ [▼]  Tone Selector                          │  ← collapse button + title
│  [x] Outer      [ ] Beats                   │  ← mode toggles (width = input)
│  Start Tone            Frequency            │
│  ┌tone dropdown▾┐         ┌freq input┐      │
│  End Tone              End Frequency        │
│  ┌end tone dropdown▾┐      ┌end freq input┐ │
│  Count (Beats toggle)  Insert Beats Interval│
│  ┌count input┐          ┌interval input┐    │
│  Glide Ease                                 │
│  ┌ease dropdown▾ (Linear...)┐              │
│  [Apply Tone]  [Glide]  [Generate Noise]    │  ← three buttons
└─────────────────────────────────────────────┘
```

| Control | Description |
|---|---|
| Collapse button `▼/▶` | Expand / collapse the panel |
| **Outer** | Generates using the outer-loop (large circle) angle formula; higher frequency → larger circle |
| **Beats** | When on, the Count input is treated as **beats**; when off, as **floors** |
| **Start Tone** | Equal-temperament pitch dropdown (C0~B8, A4=440Hz); selecting fills the frequency automatically |
| **Frequency** | Start frequency (Hz), editable manually |
| **End Tone** | Glide end pitch dropdown |
| **End Frequency** | Glide end frequency (Hz) |
| **Count** | Off = target floor count; On (Beats) = target beat count |
| **Insert Beats Interval** | Insert a "jump marker pair" every N beats (0 = none), rhythm unchanged |
| **Glide Ease** | Easing function for frequency change during glide (30 types) |
| **Apply Tone** | Generate a segment of **constant frequency** |
| **Glide** | Generate a segment **sweeping** from start to end frequency |
| **Generate Noise** | Generate a noise segment with random offsets around the base frequency |

---

## 4. Core Concepts

### Frequency, BPM and Floors
- **Frequency (Hz) = floors per second = displayed BPM ÷ 60**. E.g., 120 BPM → 2 floors/s → 2Hz.
- Beats per floor (hand-made convention):
  $$TileBeats(entry, exit) = \frac{((180-(exit-entry))\bmod 360+360)\bmod 360}{180}$$

### Auto BPM Change
No matter the current BPM, the mod writes a `SetSpeed` event at the start of the segment:
$$newBpm = hz \times 60 \times TileBeats(0, segAngle)$$

So the **audible pitch in-game exactly equals the input frequency** (zero error). For outer loops, beats per floor is naturally ×2, and the displayed BPM stays consistent between inner and outer loops.

### Angle Formula
- Inner loop: $segAngle = 180 - 180 \times \frac{hzFormBPM \times bpmFactor}{hz}$
- Outer loop: $segAngle = 180 - 360 \times \frac{hzFormBPM \times bpmFactor}{hz}$
- $hzFormBPM$ = current BPM / 60; $bpmFactor$ = power-of-2 folded multiplier (keeps the angle in a sane range)

### Pitch Selector
Based on **12-tone equal temperament**, referenced to A4 = 440Hz, range C0 (16.352Hz) ~ B8 (7902.133Hz). Selecting a pitch fills the frequency input automatically; you can also type a custom value.

---

## 5. Feature Details

### 5.1 Apply Tone — Fixed-Frequency Segment
1. Select a starting floor.
2. Choose a **Start Tone** or type a **Frequency**.
3. Set **Count** (floors or beats).
4. Optional: set **Insert Beats Interval** (insert markers every N beats; must be an integer ≥ 1).
5. Optional: enable **Outer**.
6. Click **Apply Tone**.

Result: a constant-frequency segment is inserted after the selected floor, with auto BPM change so the pitch exactly equals the input frequency.

> If frequency ≤ 0 or inputs are empty, nothing is generated — a notification is shown instead (prevents NaN floors).

### 5.2 Glide — Frequency Sweep Segment
1. Select a starting floor.
2. Set the **start frequency** (Start Tone) and **end frequency** (End Tone / End Frequency input).
3. Set **Count** (target floors or beats).
4. Choose the **Glide Ease** function (default Linear).
5. Optional: **Insert Beats Interval**, **Outer**.
6. Click **Glide**.

Result: floor angles sweep continuously from start to end frequency following the easing curve, producing a smooth glide/pitch-bend effect.

- **By beats**: generates until the target beat count is reached (Beats toggle on).
- **By floors**: generates until the target floor count is reached.
- The speed multiplier is folded using the **lower** of the two frequencies, keeping the whole segment pitch-matched.

### 5.3 Generate Noise
1. Select a starting floor.
2. Set the **start frequency** and **Count** (floors or beats).
3. Optional: **Outer**.
4. Click **Generate Noise**.

Result: centered on the base angle of the current frequency, **each floor is randomly offset by ±25°**, producing a segment that sounds like noise (rhythm/frequency basis still matches the input).

### 5.4 Insert Beats Interval
Inserts a "jump marker pair" every specified number of beats: first jump to a special angle `target`, then land back at a position rotated 180°.
- The marker pair's total duration **exactly equals** one normal floor (rhythm completely unchanged).
- Often used to add "hit"/"accent" points inside sustained tones or glides.
- 0 means no insertion. Values below 1 are treated as 1; non-integers are rounded.

---

## 6. Glide Easing Functions (30 types)

| Category | Functions |
|---|---|
| Linear | Linear |
| Sine | InSine / OutSine / InOutSine |
| Quad | InQuad / OutQuad / InOutQuad |
| Cubic | InCubic / OutCubic / InOutCubic |
| Quart | InQuart / OutQuart / InOutQuart |
| Quint | InQuint / OutQuint / InOutQuint |
| Expo | InExpo / OutExpo / InOutExpo |
| Circ | InCirc / OutCirc / InOutCirc |
| Back | InBack / OutBack / InOutBack |
| Elastic | InElastic / OutElastic / InOutElastic |
| Bounce | InBounce / OutBounce |

- **In**: slow → fast; **Out**: fast → slow; **InOut**: slow at both ends, fast in the middle.
- Easing is applied to a **linear interpolation of frequency (Hz)**: $freq(t)=startHz+(endHz-startHz)\times Ease(t)$.
- With Elastic/Bounce the frequency briefly **overshoots the end value** before settling — great for dramatic glides.

---

## 7. Language & Settings

| Setting | Description |
|---|---|
| English / 中文 | Switch panel language (refreshes live, including fonts) |
| Enable FreqTrack | Master switch; when off the panel hides and functions do nothing |
| Enable QuickOpen / Enable DisableLimit | Other features of the same mod |
| Enable FreqTrack Logs | Outputs Apply/Glide/Noise detail logs, marker timestamps, panel layout (off by default; for debugging) |

---

## 8. Tips & FAQ

- **Pitch off?** Make sure the frequency is correct. The mod auto-changes BPM (SetSpeed); the in-game displayed BPM = frequency × 60. Enable logs to check `变速: newBpm=..., 频率≈...Hz`.
- **Only a few floors generated?** When Count is 0 or empty: Apply/Noise use 1 floor, Glide uses 32.
- **Want drum hits / accents?** Use **Insert Beats Interval** — the rhythm stays exactly the same.
- **Outer vs inner loop?** Outer doubles the beats per floor; at the same frequency the outer loop has fewer laps but looks larger. Pitch is identical.
- **Glide not sweeping?** Make sure end frequency differs from start; choose a non-linear easing (e.g. Elastic/Bounce) for a stronger effect.
- **Panel not showing?** Toggle Angle Input Mode once in the editor, or confirm the master switch is enabled.
- **No logs?** Tick "Enable FreqTrack Logs" in the Mod settings.

---

## Appendix: File Structure

- `EditorExtensions/src/FreqTrack/FreqTrackUI.cs` — panel UI + Apply/Glide/Noise logic
- `EditorExtensions/src/FreqTrack/FreqTrackLogic.cs` — core generation logic (angles/markers/easing)
- `EditorExtensions/src/FreqTrack/FreqTrackPatches.cs` — Harmony patches (panel display, dropdown scroll)
- `EditorExtensions/src/FreqTrack/ToneInfo.cs` — equal-temperament pitch-frequency table
- `EditorExtensions/src/Localization.cs` — bilingual texts
