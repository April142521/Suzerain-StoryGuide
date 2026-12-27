using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using SuzerainStoryGuide.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SuzerainStoryGuide.Mod;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
[BepInDependency("qinxiao.hakimi.ChoiceEffects", BepInDependency.DependencyFlags.SoftDependency)]
public sealed class StoryGuidePlugin : BasePlugin
{
    public const string PluginGuid = "miyaz.suzerain.StoryGuide";
    public const string PluginName = "宗主国·小说沉浸完美线引导与护航 Mod";
    public const string PluginVersion = "1.1.1";
    internal const string Tag = "[StoryGuide]";

    private static StoryGuidePlugin _instance;
    private Harmony _harmony;
    private ConfigFile _cfgFile;

    internal static ManualLogSource Logger;
    private static ConfigEntry<bool> _cfgGuideEnabled;
    private static ConfigEntry<bool> _cfgShowReason;
    private static ConfigEntry<int> _cfgSmartStatLevel;
    private static ConfigEntry<bool> _cfgAntiRegretEnabled;
    private static ConfigEntry<string> _cfgPanelKey;
    private static ConfigEntry<string> _cfgToggleGuideKey;

    private static string _pluginDir = "";
    [ThreadStatic]
    private static bool _resolving;

    public override void Load()
    {
        _instance = this;
        Logger = Log;

        try
        {
            RegisterLocalAssemblyResolver();
            InitConfig();

            string ceJsonPath = FindChoiceEffectsJson();
            if (ceJsonPath != null)
            {
                LoadSupplementNoInline(ceJsonPath);
            }
            else
            {
                Logger.LogInfo($"{Tag} 未找到 choice_effects.json，将完全使用实时剧情图扫描引擎。");
            }

            _harmony = new Harmony(PluginGuid);
            _harmony.PatchAll(Assembly.GetExecutingAssembly());

            if (!ClassInjector.IsTypeRegisteredInIl2Cpp<GuideRuntimeBehaviour>())
            {
                ClassInjector.RegisterTypeInIl2Cpp<GuideRuntimeBehaviour>();
            }
            AddComponent<GuideRuntimeBehaviour>();

            Logger.LogInfo(
                $"{Tag} v{PluginVersion} 初始化成功！按 [{GetPanelKey()}] 打开控制面板与里程碑进度，" +
                $"按 [{GetToggleGuideKey()}] 显隐选项星标引导，反违心兜底护航：{(IsAntiRegretEnabled() ? "开启" : "关闭")}。");
        }
        catch (Exception ex)
        {
            Logger.LogError($"{Tag} 初始化失败（不影响游戏本体运行）：{ex}");
        }
    }

    public override bool Unload()
    {
        try
        {
            PrefixOverlayTracker.RefreshAll(false, false, 0);
            _harmony?.UnpatchSelf();
        }
        catch (Exception ex)
        {
            Logger?.LogWarning($"{Tag} 卸载异常：{ex.Message}");
        }
        return base.Unload();
    }

    private void InitConfig()
    {
        const string sec = "StoryGuide";
        string cfgPath = Path.Combine(Paths.ConfigPath, "SuzerainStoryGuide.cfg");
        _cfgFile = new ConfigFile(cfgPath, true);
        _cfgGuideEnabled = _cfgFile.Bind(sec, "GuideEnabled", true, "是否显示关键剧情分叉点的完美线星标与避坑提示（局内按 F9 即时显隐）。");
        _cfgShowReason = _cfgFile.Bind(sec, "ShowReason", true, "是否在星标旁显示一句简短不剧透的推荐/避坑原因。");
        _cfgSmartStatLevel = _cfgFile.Bind(sec, "SmartStatLevel", 2, "智能数值感知灵敏度：2 = 全部加减点（推荐，含 +1 好感/民意）；1 = 仅中大额增减；0 = 关闭（仅显示核心主线与腐败提示）。");
        _cfgAntiRegretEnabled = _cfgFile.Bind(sec, "AntiRegretEnabled", true, "开启「反违心兜底护航」：温和托底预算/民意/好感与外交筹码，免疫政变/弹劾/暗杀/核战。");
        _cfgPanelKey = _cfgFile.Bind(sec, "PanelKey", "F6", "打开/关闭中文浮动控制面板的热键（默认 F6）。");
        _cfgToggleGuideKey = _cfgFile.Bind(sec, "ToggleGuideKey", "F9", "局内一键显隐星标引导的热键（默认 F9）。");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void LoadSupplementNoInline(string path)
    {
        FlowGraphScanner.LoadChoiceEffectsSupplement(path);
    }

    internal static bool IsGuideEnabled() => _cfgGuideEnabled?.Value ?? true;
    internal static bool ShowReason() => _cfgShowReason?.Value ?? true;
    internal static int GetSmartStatLevel() => Math.Clamp(_cfgSmartStatLevel?.Value ?? 2, 0, 2);
    internal static bool IsAntiRegretEnabled() => _cfgAntiRegretEnabled?.Value ?? true;

    internal static Key GetPanelKey() => ParseKey(_cfgPanelKey?.Value, Key.F6);
    internal static KeyCode GetLegacyPanelKey() => ParseLegacyKey(_cfgPanelKey?.Value, KeyCode.F6);
    internal static Key GetToggleGuideKey() => ParseKey(_cfgToggleGuideKey?.Value, Key.F9);
    internal static KeyCode GetLegacyToggleGuideKey() => ParseLegacyKey(_cfgToggleGuideKey?.Value, KeyCode.F9);

    internal static void ToggleGuideLive()
    {
        if (_cfgGuideEnabled == null) return;
        bool next = !_cfgGuideEnabled.Value;
        _cfgGuideEnabled.Value = next;
        SaveConfigSafe();
        PrefixOverlayTracker.RefreshAll(next, ShowReason(), GetSmartStatLevel());
        GuideRuntimeBehaviour.ShowToast(next ? "[引导] 小说完美线引导：已开启" : "[引导] 小说完美线引导：已隐藏");
        Logger?.LogInfo($"{Tag} 选项星标引导已{(next ? "开启" : "隐藏")}");
    }

    internal static void ToggleShowReasonLive()
    {
        if (_cfgShowReason == null) return;
        bool next = !_cfgShowReason.Value;
        _cfgShowReason.Value = next;
        SaveConfigSafe();
        PrefixOverlayTracker.RefreshAll(IsGuideEnabled(), next, GetSmartStatLevel());
        GuideRuntimeBehaviour.ShowToast(next ? "[引导] 已开启：标签 + 简短原因" : "[引导] 已切换：仅显示简洁标签");
    }

    internal static void CycleSmartStatLevelLive()
    {
        if (_cfgSmartStatLevel == null) return;
        // Cycle: 2 (全部加减点) -> 1 (仅大额增减) -> 0 (关闭) -> 2
        int cur = GetSmartStatLevel();
        int next = cur == 2 ? 1 : (cur == 1 ? 0 : 2);
        _cfgSmartStatLevel.Value = next;
        SaveConfigSafe();
        PrefixOverlayTracker.RefreshAll(IsGuideEnabled(), ShowReason(), next);
        string label = next == 2 ? "全部加减点（含+1好感）" : (next == 1 ? "仅大额增减" : "关闭（仅核心主线）");
        GuideRuntimeBehaviour.ShowToast("[引导] 智能数值感知：" + label);
        Logger?.LogInfo($"{Tag} 智能数值感知切换为：{label}");
    }

    internal static void ToggleAntiRegretLive()
    {
        if (_cfgAntiRegretEnabled == null) return;
        bool next = !_cfgAntiRegretEnabled.Value;
        _cfgAntiRegretEnabled.Value = next;
        SaveConfigSafe();
        if (next) AntiRegretGuard.EnforcePeriodic(force: true);
        GuideRuntimeBehaviour.ShowToast(next ? "[护航] 反违心兜底护航：已开启" : "[护航] 反违心兜底护航：已暂停");
        Logger?.LogInfo($"{Tag} 反违心兜底护航已{(next ? "开启" : "暂停")}");
    }

    private static void SaveConfigSafe()
    {
        try { _instance?._cfgFile?.Save(); } catch { }
    }

    private static Key ParseKey(string raw, Key fallback)
    {
        if (string.IsNullOrWhiteSpace(raw)) return Key.None;
        return Enum.TryParse<Key>(raw.Trim(), true, out Key parsed) ? parsed : fallback;
    }

    private static KeyCode ParseLegacyKey(string raw, KeyCode fallback)
    {
        if (string.IsNullOrWhiteSpace(raw)) return KeyCode.None;
        string trimmed = raw.Trim();
        if (string.Equals(trimmed, "Backquote", StringComparison.OrdinalIgnoreCase)) return KeyCode.BackQuote;
        return Enum.TryParse<KeyCode>(trimmed, true, out KeyCode parsed) ? parsed : fallback;
    }

    private static void RegisterLocalAssemblyResolver()
    {
        _pluginDir = Path.GetDirectoryName(typeof(StoryGuidePlugin).Assembly.Location) ?? "";
        AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;
        AssemblyLoadContext.Default.Resolving += OnAlcResolving;
    }

    private static Assembly TryLoadDependency(string simpleName)
    {
        if (_resolving || string.IsNullOrEmpty(simpleName)) return null;
        string[] searchDirs =
        {
            _pluginDir,
            Path.Combine(Paths.PluginPath, "ChoiceEffects"),
            Paths.PluginPath
        };
        foreach (string dir in searchDirs)
        {
            if (string.IsNullOrEmpty(dir)) continue;
            string candidate = Path.Combine(dir, simpleName + ".dll");
            if (!File.Exists(candidate)) continue;
            try
            {
                _resolving = true;
                return AssemblyLoadContext.Default.LoadFromAssemblyPath(candidate);
            }
            catch
            {
                return null;
            }
            finally
            {
                _resolving = false;
            }
        }
        return null;
    }

    private static Assembly OnAlcResolving(AssemblyLoadContext ctx, AssemblyName name) => TryLoadDependency(name?.Name);

    private static Assembly OnAssemblyResolve(object sender, ResolveEventArgs args)
    {
        try { return TryLoadDependency(new AssemblyName(args.Name).Name); }
        catch { return null; }
    }

    private static string FindChoiceEffectsJson()
    {
        const string fileName = "choice_effects.json";
        string[] candidates =
        {
            Path.Combine(_pluginDir, fileName),
            Path.Combine(Paths.PluginPath, "ChoiceEffects", fileName),
            Path.Combine(Paths.ConfigPath, "ChoiceEffects", fileName),
            Path.Combine(Paths.GameRootPath, "UserData", "ChoiceEffects", fileName),
        };
        foreach (string path in candidates)
        {
            if (File.Exists(path)) return path;
        }
        return null;
    }
}
