using System;
using System.Collections.Generic;
using SuzerainStoryGuide.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SuzerainStoryGuide.Mod;

public sealed class GuideRuntimeBehaviour : MonoBehaviour
{
    private static bool _panelOpen;
    private static bool _legacyInputFailed;
    private static string _toastMessage = "";
    private static long _toastUntilMs;

    private static Rect _panelRect = new Rect(28f, 64f, 456f, 600f);
    private static bool _panelPosInitialized;
    private static bool _dragging;
    private static Vector2 _dragOffset;
    private static Vector2 _scrollPos = Vector2.zero;

    private static Font _cjkFont;
    private static bool _fontAttempted;
    private static GUIStyle _titleStyle;
    private static GUIStyle _sectionStyle;
    private static GUIStyle _bodyStyle;
    private static GUIStyle _mutedStyle;
    private static GUIStyle _toastStyle;
    private static GUIStyle _btnStyle;
    private static GUIStyle _btnOnStyle;
    private static GUIStyle _btnOffStyle;
    private static GUIStyle _btnActionStyle;
    private static bool _stylesBuilt;

    public GuideRuntimeBehaviour(IntPtr ptr) : base(ptr) { }

    internal static void ShowToast(string msg, int durationMs = 2600)
    {
        _toastMessage = msg ?? "";
        _toastUntilMs = Environment.TickCount64 + durationMs;
    }

    internal static void TogglePanel()
    {
        _panelOpen = !_panelOpen;
        StoryGuidePlugin.Logger?.LogInfo($"{StoryGuidePlugin.Tag} 控制面板已{(_panelOpen ? "打开" : "关闭")}");
    }

    private void Update()
    {
        try
        {
            if (!LiveState.IsRuntimeLoaded())
            {
                LiveState.ResetSessionState();
            }
            else
            {
                AntiRegretGuard.EnforcePeriodic(force: false);
            }

            PollHotkeys();
        }
        catch
        {
            // Never disrupt game loop
        }
    }

    private static void PollHotkeys()
    {
        Key panelKey = StoryGuidePlugin.GetPanelKey();
        Key guideKey = StoryGuidePlugin.GetToggleGuideKey();

        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (panelKey != Key.None)
            {
                var ctrl = kb[panelKey];
                if (ctrl != null && ctrl.wasPressedThisFrame) TogglePanel();
            }
            if (guideKey != Key.None)
            {
                var ctrl = kb[guideKey];
                if (ctrl != null && ctrl.wasPressedThisFrame) StoryGuidePlugin.ToggleGuideLive();
            }
            return;
        }

        if (!_legacyInputFailed)
        {
            try
            {
                KeyCode lPanel = StoryGuidePlugin.GetLegacyPanelKey();
                if (lPanel != KeyCode.None && Input.GetKeyDown(lPanel)) TogglePanel();

                KeyCode lGuide = StoryGuidePlugin.GetLegacyToggleGuideKey();
                if (lGuide != KeyCode.None && Input.GetKeyDown(lGuide)) StoryGuidePlugin.ToggleGuideLive();
            }
            catch
            {
                _legacyInputFailed = true;
            }
        }
    }

    private void OnGUI()
    {
        try
        {
            long now = Environment.TickCount64;
            bool hasToast = !string.IsNullOrEmpty(_toastMessage) && now < _toastUntilMs;
            if (!_panelOpen && !hasToast) return;

            EnsureStyles();

            if (hasToast)
            {
                DrawToast(_toastMessage);
            }

            if (_panelOpen)
            {
                DrawDashboard();
            }
        }
        catch
        {
            // Never disrupt UI rendering
        }
    }

    private static void EnsureStyles()
    {
        if (!_fontAttempted)
        {
            _fontAttempted = true;
            string[] candidates = { "Microsoft YaHei UI", "Microsoft YaHei", "SimHei", "DengXian", "SimSun" };
            foreach (string name in candidates)
            {
                try
                {
                    Font f = Font.CreateDynamicFontFromOSFont(name, 15);
                    if (f != null)
                    {
                        _cjkFont = f;
                        break;
                    }
                }
                catch { }
            }
        }

        if (_stylesBuilt) return;
        _stylesBuilt = true;

        Font activeFont = _cjkFont != null ? _cjkFont : GUI.skin.font;

        _titleStyle = MakeLabelStyle(activeFont, 16, FontStyle.Bold, false, TextAnchor.MiddleLeft, new Color(1f, 0.86f, 0.45f, 1f));
        _sectionStyle = MakeLabelStyle(activeFont, 14, FontStyle.Bold, true, TextAnchor.MiddleLeft, new Color(0.95f, 0.84f, 0.56f, 1f));
        _bodyStyle = MakeLabelStyle(activeFont, 13, FontStyle.Normal, true, TextAnchor.UpperLeft, new Color(0.93f, 0.94f, 0.96f, 1f));
        _mutedStyle = MakeLabelStyle(activeFont, 12, FontStyle.Normal, true, TextAnchor.UpperLeft, new Color(0.68f, 0.74f, 0.80f, 1f));
        _toastStyle = MakeLabelStyle(activeFont, 14, FontStyle.Bold, false, TextAnchor.MiddleCenter, new Color(1f, 0.90f, 0.55f, 1f));

        _btnStyle = MakeLabelStyle(activeFont, 13, FontStyle.Bold, false, TextAnchor.MiddleCenter, Color.white);
        _btnOnStyle = MakeLabelStyle(activeFont, 13, FontStyle.Bold, false, TextAnchor.MiddleCenter, new Color(0.62f, 0.96f, 0.68f, 1f));
        _btnOffStyle = MakeLabelStyle(activeFont, 13, FontStyle.Bold, false, TextAnchor.MiddleCenter, new Color(0.96f, 0.62f, 0.58f, 1f));
        _btnActionStyle = MakeLabelStyle(activeFont, 13, FontStyle.Bold, false, TextAnchor.MiddleCenter, new Color(1f, 0.88f, 0.50f, 1f));
    }

    private static GUIStyle MakeLabelStyle(Font font, int size, FontStyle style, bool wrap, TextAnchor align, Color color)
    {
        var s = new GUIStyle
        {
            font = font,
            fontSize = size,
            fontStyle = style,
            richText = true,
            wordWrap = wrap,
            alignment = align
        };
        s.normal.textColor = color;
        s.hover.textColor = color;
        s.active.textColor = color;
        return s;
    }

    private static bool DrawPillButton(Rect rect, string text, GUIStyle textStyle, Color bg, Color hoverBg, Color border)
    {
        bool hover = Event.current != null && rect.Contains(Event.current.mousePosition);
        DrawFilledRect(rect, hover ? hoverBg : bg, 6f);
        DrawBorderRect(rect, border, 1f, 6f);
        return GUI.Button(rect, text, textStyle);
    }

    private static void DrawFilledRect(Rect rect, Color color, float radius = 6f)
    {
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, color, 0f, radius);
    }

    private static void DrawBorderRect(Rect rect, Color borderColor, float width = 1.5f, float radius = 6f)
    {
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, borderColor, width, radius);
    }

    private static void DrawToast(string msg)
    {
        float w = Mathf.Clamp(msg.Length * 15f + 60f, 260f, 620f);
        float h = 38f;
        Rect r = new Rect((Screen.width - w) * 0.5f, 24f, w, h);
        DrawFilledRect(r, new Color(0.08f, 0.11f, 0.16f, 0.92f), 8f);
        DrawBorderRect(r, new Color(0.86f, 0.69f, 0.30f, 0.90f), 1.5f, 8f);
        GUI.Label(r, msg, _toastStyle);
    }

    private static void DrawDashboard()
    {
        if (!_panelPosInitialized)
        {
            _panelPosInitialized = true;
            float px = Mathf.Max(20f, Screen.width - _panelRect.width - 32f);
            float py = 64f;
            _panelRect = new Rect(px, py, 464f, Mathf.Min(640f, Screen.height - 100f));
        }

        // Clamp into screen bounds
        _panelRect.height = Mathf.Min(640f, Mathf.Max(420f, Screen.height - 96f));
        _panelRect.x = Mathf.Clamp(_panelRect.x, 8f, Mathf.Max(8f, Screen.width - _panelRect.width - 8f));
        _panelRect.y = Mathf.Clamp(_panelRect.y, 8f, Mathf.Max(8f, Screen.height - _panelRect.height - 8f));

        // Dragging on title bar
        Rect dragBar = new Rect(_panelRect.x, _panelRect.y, _panelRect.width - 42f, 38f);
        HandleDragging(dragBar);

        // Panel background & antique gold border
        DrawFilledRect(_panelRect, new Color(0.07f, 0.10f, 0.14f, 0.94f), 10f);
        DrawBorderRect(_panelRect, new Color(0.82f, 0.66f, 0.28f, 0.92f), 1.5f, 10f);

        // Title bar
        Rect headerBg = new Rect(_panelRect.x + 2f, _panelRect.y + 2f, _panelRect.width - 4f, 36f);
        DrawFilledRect(headerBg, new Color(0.11f, 0.15f, 0.22f, 0.98f), 8f);
        GUI.Label(new Rect(_panelRect.x + 14f, _panelRect.y + 4f, _panelRect.width - 60f, 32f),
            "宗主国 · 小说沉浸完美线引导 v" + StoryGuidePlugin.PluginVersion, _titleStyle);

        if (DrawPillButton(
            new Rect(_panelRect.x + _panelRect.width - 36f, _panelRect.y + 6f, 28f, 26f),
            "X", _btnStyle,
            new Color(0.22f, 0.14f, 0.16f, 0.95f),
            new Color(0.45f, 0.18f, 0.20f, 1f),
            new Color(0.75f, 0.35f, 0.35f, 0.85f)))
        {
            _panelOpen = false;
            return;
        }

        // Scrollable content area
        Rect scrollOuter = new Rect(_panelRect.x + 12f, _panelRect.y + 46f, _panelRect.width - 24f, _panelRect.height - 58f);
        float innerW = scrollOuter.width - 18f;

        ActiveCampaign camp = LiveState.GetActiveCampaign();
        List<(string label, bool done)> milestones = RouteGuideEngine.GetActiveMilestones();
        string[] logs = AntiRegretGuard.GetRecentLogs();
        int shownLogs = Math.Min(logs.Length, 5);

        float contentHeight = 258f
            + (camp == ActiveCampaign.Sordland || camp == ActiveCampaign.Rizia ? 96f : 36f)
            + (milestones.Count > 0 ? 34f + milestones.Count * 22f : 32f)
            + 52f
            + 34f + Math.Max(1, shownLogs) * 20f + 24f;

        _scrollPos = GUI.BeginScrollView(scrollOuter, _scrollPos, new Rect(0f, 0f, innerW, contentHeight));

        float y = 2f;

        // 1. Active Route Card
        DrawFilledRect(new Rect(0f, y, innerW, 56f), new Color(0.12f, 0.16f, 0.23f, 0.9f), 6f);
        string turnTxt = (LiveState.InActiveGameplay && LiveState.CurrentTurnNo > 0)
            ? $"第 {LiveState.CurrentTurnNo} 回合"
            : (LiveState.IsRuntimeLoaded() ? "序章 / 过场中" : "主菜单待机");
        GUI.Label(new Rect(10f, y + 6f, innerW - 20f, 22f),
            $"<color=#ffd866>当前绑定路线：</color>{RouteGuideEngine.GetActiveRouteTitle()}", _bodyStyle);
        GUI.Label(new Rect(10f, y + 30f, innerW - 20f, 20f),
            $"状态：{turnTxt}   |   累计自动兜底保护：{AntiRegretGuard.TotalInterventions} 次", _mutedStyle);
        y += 66f;

        // 2. Main Toggle Switches
        GUI.Label(new Rect(2f, y, innerW, 22f), "【核心功能开关】", _sectionStyle);
        y += 24f;

        Color onBg = new Color(0.11f, 0.22f, 0.17f, 0.95f);
        Color onHover = new Color(0.16f, 0.32f, 0.23f, 1f);
        Color onBorder = new Color(0.38f, 0.74f, 0.48f, 0.85f);
        Color offBg = new Color(0.22f, 0.13f, 0.14f, 0.95f);
        Color offHover = new Color(0.32f, 0.17f, 0.18f, 1f);
        Color offBorder = new Color(0.76f, 0.38f, 0.36f, 0.85f);

        bool guideOn = StoryGuidePlugin.IsGuideEnabled();
        if (DrawPillButton(new Rect(0f, y, innerW, 30f),
            $"小说路线引导 [{StoryGuidePlugin.GetToggleGuideKey()}]：{(guideOn ? "已开启" : "已关闭")}",
            guideOn ? _btnOnStyle : _btnOffStyle,
            guideOn ? onBg : offBg, guideOn ? onHover : offHover, guideOn ? onBorder : offBorder))
        {
            StoryGuidePlugin.ToggleGuideLive();
        }
        y += 35f;

        bool reasonOn = StoryGuidePlugin.ShowReason();
        if (DrawPillButton(new Rect(0f, y, innerW, 30f),
            $"选项旁显示简短原因：{(reasonOn ? "完整提示（推荐）" : "仅显示简洁标签")}",
            reasonOn ? _btnOnStyle : _btnOffStyle,
            reasonOn ? onBg : offBg, reasonOn ? onHover : offHover, reasonOn ? onBorder : offBorder))
        {
            StoryGuidePlugin.ToggleShowReasonLive();
        }
        y += 35f;

        int statLevel = StoryGuidePlugin.GetSmartStatLevel();
        string statLabel = statLevel == 2 ? "全部加减点（含+1好感）" : (statLevel == 1 ? "仅大额增减" : "已关闭（仅主线）");
        if (DrawPillButton(new Rect(0f, y, innerW, 30f),
            $"智能数值感知：{statLabel}",
            statLevel > 0 ? _btnOnStyle : _btnOffStyle,
            statLevel > 0 ? onBg : offBg, statLevel > 0 ? onHover : offHover, statLevel > 0 ? onBorder : offBorder))
        {
            StoryGuidePlugin.CycleSmartStatLevelLive();
        }
        y += 35f;

        bool guardOn = StoryGuidePlugin.IsAntiRegretEnabled();
        if (DrawPillButton(new Rect(0f, y, innerW, 30f),
            $"反违心兜底护航引擎：{(guardOn ? "已开启（温和兜底防雷）" : "已暂停")}",
            guardOn ? _btnOnStyle : _btnOffStyle,
            guardOn ? onBg : offBg, guardOn ? onHover : offHover, guardOn ? onBorder : offBorder))
        {
            StoryGuidePlugin.ToggleAntiRegretLive();
        }
        y += 36f;

        GUI.Label(new Rect(4f, y, innerW - 8f, 22f),
            "提示：原版「天眼通」详细数值已默认静默，需要核对具体增减时按 <b>[F8]</b> 即可呼出。", _mutedStyle);
        y += 26f;

        // 3. Live Stats Overview
        GUI.Label(new Rect(2f, y, innerW, 22f), "【实时核心数值快照】", _sectionStyle);
        y += 24f;

        if (camp == ActiveCampaign.Sordland && LiveState.IsRuntimeLoaded())
        {
            DrawFilledRect(new Rect(0f, y, innerW, 64f), new Color(0.10f, 0.14f, 0.20f, 0.9f), 6f);
            string line1 = $"政府预算: {FmtInt("BaseGame.GovernmentBudget")}   |   个人财富: {FmtInt("BaseGame.PersonalWealth")}   |   经济发展: {FmtInt("BaseGame.Economy")}";
            string line2 = $"公众舆论: {FmtInt("BaseGame.Public_Opinion")}   |   布尔德好感: {FmtInt("BaseGame.Bludish_Opinion")}   |   国家动荡: {FmtInt("BaseGame.Country_Unrest")}";
            GUI.Label(new Rect(10f, y + 8f, innerW - 20f, 22f), line1, _bodyStyle);
            GUI.Label(new Rect(10f, y + 34f, innerW - 20f, 22f), line2, _bodyStyle);
            y += 72f;
        }
        else if (camp == ActiveCampaign.Rizia && LiveState.IsRuntimeLoaded())
        {
            DrawFilledRect(new Rect(0f, y, innerW, 84f), new Color(0.10f, 0.14f, 0.20f, 0.9f), 6f);
            string line1 = $"王室权威: {FmtInt("RiziaDLC.Resources_Authority")}   |   王室预算: {FmtInt("RiziaDLC.Resources_Budget")}   |   国家能源: {FmtInt("RiziaDLC.Resources_Energy")}";
            string line2 = $"国民民意: {FmtInt("RiziaDLC.Country_PublicOpinion")}   |   托拉斯: {FmtInt("RiziaDLC.Country_HouseToras")}   |   阿扎罗: {FmtInt("RiziaDLC.Country_HouseAzaro")}   |   萨宗: {FmtInt("RiziaDLC.Country_HouseSazon")}";
            string line3 = $"谈判力 帕雷:{FmtInt("RiziaDLC.Diplomacy_Pales_NegotiatingPower")}  韦伦:{FmtInt("RiziaDLC.Diplomacy_Wehlen_NegotiatingPower")}  莫雷拉:{FmtInt("RiziaDLC.Diplomacy_Morella_NegotiatingPower")}  德迪亚:{FmtInt("RiziaDLC.Diplomacy_Derdia_NegotiatingPower")}";
            GUI.Label(new Rect(10f, y + 6f, innerW - 20f, 22f), line1, _bodyStyle);
            GUI.Label(new Rect(10f, y + 31f, innerW - 20f, 22f), line2, _bodyStyle);
            GUI.Label(new Rect(10f, y + 56f, innerW - 20f, 22f), line3, _mutedStyle);
            y += 92f;
        }
        else
        {
            GUI.Label(new Rect(6f, y, innerW - 12f, 22f), "进入索德兰或里齐亚存档后将自动显示实时数值与里程碑。", _mutedStyle);
            y += 28f;
        }

        // 4. Milestones Checklist
        GUI.Label(new Rect(2f, y, innerW, 22f), "【完美线关键里程碑】", _sectionStyle);
        y += 24f;
        if (milestones.Count > 0)
        {
            for (int i = 0; i < milestones.Count; i++)
            {
                var (label, done) = milestones[i];
                string line = done
                    ? $"<color=#7ae582>[已达成] {label}</color>"
                    : $"<color=#a6b3c2>[待推进] {label}</color>";
                GUI.Label(new Rect(8f, y, innerW - 16f, 20f), line, _bodyStyle);
                y += 22f;
            }
            y += 6f;
        }
        else
        {
            GUI.Label(new Rect(6f, y, innerW - 12f, 22f), "（进入战役后显示本路线 7 项核心里程碑进度）", _mutedStyle);
            y += 26f;
        }

        // 5. Manual Quick Actions
        float halfW = (innerW - 8f) * 0.5f;
        Color actBg = new Color(0.20f, 0.17f, 0.10f, 0.96f);
        Color actHover = new Color(0.32f, 0.26f, 0.14f, 1f);
        Color actBorder = new Color(0.84f, 0.67f, 0.28f, 0.90f);
        if (DrawPillButton(new Rect(0f, y, halfW, 32f), "一键补足核心资源", _btnActionStyle, actBg, actHover, actBorder))
        {
            AntiRegretGuard.ManualBoostResources();
            ShowToast("[护航] 已一键补足当前战役核心资源与外交筹码");
        }
        if (DrawPillButton(new Rect(halfW + 8f, y, halfW, 32f), "立即执行一次兜底", _btnActionStyle, actBg, actHover, actBorder))
        {
            AntiRegretGuard.EnforcePeriodic(force: true);
            ShowToast("[护航] 已检查并执行反违心安全兜底");
        }
        y += 42f;

        // 6. Recent Guard Logs
        GUI.Label(new Rect(2f, y, innerW, 22f), "【最近兜底护航记录】", _sectionStyle);
        y += 24f;
        if (shownLogs == 0)
        {
            GUI.Label(new Rect(6f, y, innerW - 12f, 20f), "暂无干预记录（当前各项指标均在安全线内）", _mutedStyle);
        }
        else
        {
            for (int i = logs.Length - 1; i >= logs.Length - shownLogs; i--)
            {
                GUI.Label(new Rect(6f, y, innerW - 12f, 20f), logs[i], _mutedStyle);
                y += 20f;
            }
        }

        GUI.EndScrollView();
    }

    private static string FmtInt(string varName)
    {
        return LiveState.TryGetInt(varName, out int val) ? $"<color=#ffd866><b>{val}</b></color>" : "--";
    }

    private static void HandleDragging(Rect dragBar)
    {
        Event ev = Event.current;
        if (ev == null) return;
        if (ev.type == EventType.MouseDown && ev.button == 0 && dragBar.Contains(ev.mousePosition))
        {
            _dragging = true;
            _dragOffset = ev.mousePosition - new Vector2(_panelRect.x, _panelRect.y);
            ev.Use();
        }
        else if (ev.type == EventType.MouseDrag && _dragging)
        {
            _panelRect.x = ev.mousePosition.x - _dragOffset.x;
            _panelRect.y = ev.mousePosition.y - _dragOffset.y;
            ev.Use();
        }
        else if (ev.type == EventType.MouseUp && _dragging)
        {
            _dragging = false;
            ev.Use();
        }
    }
}
