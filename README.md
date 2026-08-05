# ADOFAIMods

**A Dance of Fire and Ice（ADOFAI）Mod 集合 / Mod Collection**

本仓库包含两个独立的 Unity Mod（均为 **Unity Mod Manager** 格式）：

| Mod | 类型 | 作用 |
|---|---|---|
| **EditorExtensions** | 编辑器增强 | 频率轨道铺设、自定义旋转角度、解除输入限制、快捷打开文件 |
| **InformationDisplay** | 游戏内 HUD | 实时显示速度 / 连击 / 精准度 / FPS / 内存等大量信息 |

> 模块归属：**FreqTrack** 由 StArray 与 AI 助手共同研发；**CustomRotateAngle** 与 **DisableLimit** 为第三方作品，本仓库仅做整合集成。

---

## 1. EditorExtensions

编辑器扩展 Mod（`EditorExtensions/`），包含 4 个功能模块：

### 1.1 FreqTrack — 频率轨道铺设工具

按**频率（音高）**在轨道上自动铺设砖块的编辑器工具，支持三种生成方式，并**自动变速**使音高与 BPM 精确匹配（0 误差）。

- **应用音调**：按当前频率生成一段固定频率砖块
- **滑音**：从起始频率沿缓速曲线**渐变**到终点频率（30 种缓速函数）
- **生成噪音**：以基准角度为中心，每块随机偏移 ±25°
- **插入拍间隔**：每隔 N 拍插入「跳变标记对」，节奏完全不变
- **内圈 / 外圈** 两种角度公式；**拍数模式**（按拍数 / 按块数计算）
- 十二平均律音调选择器（C0~B8，A4=440Hz），中英双语界面，思源字体

📄 详细说明见 [`FreqTrack使用说明_中文.md`](FreqTrack使用说明_中文.md) / [`FreqTrack使用说明_EN.md`](FreqTrack使用说明_EN.md)

### 1.2 CustomRotateAngle — 自定义旋转角度（第三方整合）

将编辑器默认的 90° 旋转替换为**自定义角度**（`自定义角度` 设置项，默认 90°）。
- 勾选启用后，旋转砖块时按自定义角度步进（15° 整数倍）
- 同时作用于字符路径（`char` 旋转）与浮点角度（`float` 旋转）两种旋转方式

### 1.3 DisableLimit — 解除输入限制（第三方整合）

解除 ADOFAI 编辑器中各种不合理的输入限制：
- 解除属性校验限制（`PropertyInfo.Validate` 对 float / int / Vector2）
- 解除播放速度限制（ShiftSpeed / 快捷键速度 / 练习时间线速度）
- 解除事件添加限制（`AddEventAtSelected`）与事件按钮启用限制

### 1.4 QuickOpen — 快捷打开

在选择关卡界面**快速打开本地文件**：
- 支持拖入 `.adofai` / `.zip` 关卡文件
- 限制为单文件、仅支持这两种格式

### 设置项

Mod 设置界面（中英双语，实时切换）：
| 设置项 | 说明 |
|---|---|
| Enable FreqTrack | FreqTrack 总开关 |
| Enable FreqTrack Logs | FreqTrack 详细日志开关（默认关） |
| Enable QuickOpen | 快捷打开开关 |
| Enable DisableLimit | 解除输入限制开关 |
| Custom Angle | 自定义旋转角度（度） |
| English / 中文 | 界面语言切换 |

---

## 2. InformationDisplay

游戏内信息显示 Mod（`InformationDisplay/`），在游戏画面中叠加一个**实时信息 HUD**，数据从游戏中读取并缓存，不逐帧遍历事件，性能开销低。

### 显示项（可在设置中逐项开关）

- **速度信息**：当前速度、最大速度、KPS（每秒砖块数）、最大 KPS
- **关卡信息**：FPS、判定比例（Margin Scale）、平均角度、分数、时间、轨道、精准度、进度、尝试次数、连击、下一 BPM
- **系统信息**：内存占用

### 设置项

| 设置项 | 说明 |
|---|---|
| 字号 / 显示阴影 | 显示样式 |
| 上/下/左/右边距 | HUD 位置偏移 |
| 各显示项开关 | 逐项显示/隐藏 |

---

## 3. 安装

1. 编译两个 Mod（见下）或使用发布版本。
2. 将 `EditorExtensions.dll` 与 `InformationDisplay.dll` 分别放入游戏 `Mods/` 目录下的对应文件夹（`Mods/EditorExtensions/`、`Mods/InformationDisplay/`），并放好各自 `Info.json`。
3. 启动游戏，在 **Unity Mod Manager** 中启用对应 Mod。

> 需要先安装 [Unity Mod Manager](https://github.com/newman55/unity-mod-manager)（ADOFAI 支持版本）。

---

## 4. 构建

需要 **.NET SDK**（EditorExtensions 目标框架 `netstandard2.1`，InformationDisplay 同理）。

```bash
# 构建整个解决方案
dotnet build

# 或分别构建
dotnet build EditorExtensions/EditorExtensions.csproj -c Release
dotnet build InformationDisplay/InformationDisplay.csproj -c Release
```

构建产物位于各自 `bin/Release/netstandard2.1/` 目录。

---

## 5. 目录结构

```
ADOFAIMods/
├── ADOFAIMods.slnx              # 解决方案
├── README.md                    # 本文件
├── FreqTrack使用说明_中文.md     # FreqTrack 中文使用说明
├── FreqTrack使用说明_EN.md      # FreqTrack English guide
├── EditorExtensions/            # Mod 1：编辑器扩展
│   ├── EditorExtensions.csproj
│   ├── Info.json
│   └── src/
│       ├── Main.cs              # Mod 入口（Harmony PatchAll）
│       ├── Settings.cs          # 设置界面（语言切换）
│       ├── Localization.cs      # 中英双语文本
│       ├── ResourceLoader.cs
│       ├── FreqTrack/           # 频率轨道铺设工具
│       │   ├── FreqTrackUI.cs       # 面板 UI + 生成逻辑
│       │   ├── FreqTrackLogic.cs    # 核心生成（角度/标记/缓速）
│       │   ├── FreqTrackPatches.cs  # Harmony 补丁
│       │   └── ToneInfo.cs          # 十二平均律音调表
│       ├── CustomRotateAngle/   # 自定义旋转角度
│       │   └── CustomRotateAnglePatch.cs
│       ├── DisableLimit/        # 解除输入限制
│       │   └── DisableLimitPatch.cs
│       └── QuickOpen/           # 快捷打开文件
│           ├── QuickOpenPatches.cs
│           └── B83.Win32.cs
└── InformationDisplay/          # Mod 2：游戏内信息显示
    ├── InformationDisplay.csproj
    ├── Info.json
    ├── Main.cs                  # Mod 入口
    ├── Settings.cs              # HUD 设置
    ├── InformationDisplay.cs    # HUD 绘制（OnGUI）
    ├── Patches.cs               # Harmony 补丁（数据采集）
    └── CallRateTracker.cs       # 调用频率统计
```

---

## 6. 技术要点

- 基于 **Harmony** 运行时补丁（`Harmony.PatchAll`），不改动游戏原文件。
- FreqTrack 的变速通过写入 `SetSpeed` 事件实现，频率与 BPM 精确换算（详见使用说明中的公式）。
- UI 全部运行时创建，不依赖预制体；中文界面使用思源黑体、英文使用 SourceSans3。
- InformationDisplay 数据采集通过 Harmony 补丁在关键事件触发，HUD 用 `OnGUI` 绘制。

---

## 7. 友情链接 / Friend Links

- **[CustomRotateAngle 自定义旋转角度](EditorExtensions/src/CustomRotateAngle/CustomRotateAnglePatch.cs)** — 第三方补丁源码（整合集成）
- **[DisableLimit 解除输入限制](EditorExtensions/src/DisableLimit/DisableLimitPatch.cs)** — 第三方补丁源码（整合集成）

> 这两个模块为第三方作品，版权归原作者所有，本仓库仅整合使用。

## License

- **FreqTrack** 由 StArray 与 AI 助手共同研发。
- **CustomRotateAngle**、**DisableLimit** 为第三方作品，版权归原作者所有，本仓库仅整合集成。
- **InformationDisplay** 由 StArray 开发。

仅供学习与交流使用。
