# SuzerainStoryGuide 开发与排错日志

## 已知坑与约束
- `VeinsLuaHelper` 位于 `Suzerain.Data.dll`（不在 `VeinsRuntime.dll`），运行时修改变量须走 `VeinsLuaHelper.RunInstant("Var = val", null)` 规避 IL2CPP 装箱问题。
- Unity 6000.3 IL2CPP 裁剪了 `GUIStyle(GUIStyle)` 拷贝构造与 `GUILayout.BeginArea`/`Toggle`，IMGUI 面板必须使用无参 `new GUIStyle()` 搭配 `GUI.DrawTexture`/`GUI.Label`/`GUI.Button`/`GUI.BeginScrollView` 显式布局。
- 生成 `BepInEx\interop` 必须经由 `steam://rungameid/1207650` 正常拉起游戏，直接运行 `Suzerain.exe -batchmode` 会因 Steam DRM 提前退出。
- 与 `ChoiceEffects`（哈基米天眼通，仅操作文本后缀）共存时，本 Mod 严格只操作富文本前缀（`PrefixOverlayTracker`），且两插件共享 `ChoiceEffects\Newtonsoft.Json.dll`。
- 反违心护航仅在 `CurrentTurnNo >= 1` 的局内生效（不干扰序章出身设定）；索德兰 `GovernmentBudget` 兜底下限固定为 `3`（切勿拉至 `>= 8`，防止误触黑色星期二事件）。
- `BepInEx\LogOutput.log` 为无 BOM UTF-8，在 Windows PowerShell 5.1 中排查需显式加 `-Encoding UTF8`。

- 游戏汉化 TMP 字体（思源宋体）不包含 `✦`/`⚠`/`☠` 等 Dingbats/Emoji 特殊符号，所有注入到 TMP 对话/法案/法令的徽章必须仅用纯中文与 ASCII 标点（如 `[完美线推荐·...]`），避免显示缺字方块 `□`。

- 判定当前战役勿依赖 `StoryPackConsts.*.STORY_PACK_NAME_IN_DATABASE` 字符串比对，应优先读 `StoryPackDetails.IsSordland`/`IsRizia`/`IsNeutralLens`，辅以 `GetIncludedVariableSetNames()`、Unity Scene 名称与实机 Lua 变量兜底；读实时变量须优先走 `VeinsLuaHelper.GetVariable`（`VeinsRuntimeManager._variables` 仅作回退）。

## 变更与排错记录
- **2026-12-27 (`v1.1.1`)**：智能数值感知升级为 3 档实时切换（默认 `SmartStatLevel=2` 全部加减点，连 `+1 莫妮卡好感` 这类最优单项也会标出 `[利好·莫妮卡+1]`），并扩充双战役 52 项极性核心指标（`Core/SmartStatAdvisor.cs`、`Mod/PrefixOverlayTracker.cs`、`Mod/StoryGuidePlugin.cs`、`Mod/GuideOverlayWindow.cs`）。
- **2026-12-27 (`v1.1.0`)**：新增「智能数值与腐败感知层」（`Core/SmartStatAdvisor.cs`）与 `F6` 实时开关：自动补全科龙蒂媒体交易/图斯克受贿/行贿议员/内幕分股等清廉防弹劾提示，并对未人工收录的中大额数值增减输出极简不剧透 `[利好]`/`[权衡]`/`[扣分]` 前缀，同时支持 `PrefixOverlayTracker` 按 `IsStatHint` 即时显隐。
- **2026-12-27 (`v1.0.3`)**：实机进入第 1 回合后 `F6` 面板仍显示「未进入战役（主菜单）」→ 原因是 `LiveState.GetActiveCampaign` 依赖字符串比对且未读 `StoryPackDetails.IsSordland`/`IsRizia` 与 `GetIncludedVariableSetNames`；已升级为 4 层战役判定并改为优先从 `VeinsLuaHelper.GetVariable` 实时读取数值与里程碑（`Core/LiveState.cs`）。
- **2026-12-27 (`v1.0.2`)**：第 1 回合「竞选承诺」分页决策面板未显示提示 → 因该面板仅写布尔承诺标志位且不在 `choice_effects.json` 规则表内，已在 `RouteGuideEngine` 放开空指令早退并补齐全部索德兰竞选承诺/修宪条款/任期预算/国有化与里齐亚 MITZ/聚焦面板规则（`Core/RouteGuideEngine.cs`、`Core/RouteRules.Sordland.cs`、`Core/RouteRules.Rizia.cs`）。
- **2026-12-27 (`v1.0.1`)**：实机截图中 `[✦推荐·...]` 因汉化 TMP 字库缺字显示为 `□` → 将全部游戏内徽章与 `F6` 面板特殊符号替换为纯中文/ASCII 样式（`[完美线推荐]`/`[推荐]`/`[谨慎]`/`[避坑]`），并消除序章“推荐·轻松读小说推荐”叠词（`Core/RouteGuideEngine.cs`、`Mod/GuideOverlayWindow.cs`、`Mod/StoryGuidePlugin.cs`）。
- **2026-12-27 (`v1.0.0`)**：首版构建、部署并实机验证通过。编译期因 Unity 6 IL2CPP 裁剪 `GUIStyle(GUIStyle)` 报 CS1503 → 改用无参 `new GUIStyle()` + `DrawPillButton` 解决（`Mod/GuideOverlayWindow.cs`）；部署后通过 Steam 启动验证 4 插件与 18 处 Harmony 补丁零报错加载，且 `ChoiceEffects.cfg` 已设为静默（`Enabled = false`）。
