# SuzerainStoryGuide 开发与排错日志

## 已知坑与约束
- `VeinsLuaHelper` 位于 `Suzerain.Data.dll`（不在 `VeinsRuntime.dll`），运行时修改变量须走 `VeinsLuaHelper.RunInstant("Var = val", null)` 规避 IL2CPP 装箱问题。
- Unity 6000.3 IL2CPP 裁剪了 `GUIStyle(GUIStyle)` 拷贝构造与 `GUILayout.BeginArea`/`Toggle`，IMGUI 面板必须使用无参 `new GUIStyle()` 搭配 `GUI.DrawTexture`/`GUI.Label`/`GUI.Button`/`GUI.BeginScrollView` 显式布局。
- 生成 `BepInEx\interop` 必须经由 `steam://rungameid/1207650` 正常拉起游戏，直接运行 `Suzerain.exe -batchmode` 会因 Steam DRM 提前退出。
- 与 `ChoiceEffects`（哈基米天眼通，仅操作文本后缀）共存时，本 Mod 严格只操作富文本前缀（`PrefixOverlayTracker`），且两插件共享 `ChoiceEffects\Newtonsoft.Json.dll`。
- 反违心护航仅在 `CurrentTurnNo >= 1` 的局内生效（不干扰序章出身设定）；索德兰 `GovernmentBudget` 兜底下限固定为 `3`（切勿拉至 `>= 8`，防止误触黑色星期二事件）。
- `BepInEx\LogOutput.log` 为无 BOM UTF-8，在 Windows PowerShell 5.1 中排查需显式加 `-Encoding UTF8`。

## 变更与排错记录
- **2026-12-27**：首版 `v1.0.0` 构建、部署并实机验证通过。编译期因 Unity 6 IL2CPP 裁剪 `GUIStyle(GUIStyle)` 报 CS1503 → 改用无参 `new GUIStyle()` + `DrawPillButton` 解决（`Mod/GuideOverlayWindow.cs`）；部署后通过 Steam 启动验证 4 插件与 18 处 Harmony 补丁零报错加载，且 `ChoiceEffects.cfg` 已设为静默（`Enabled = false`）。
