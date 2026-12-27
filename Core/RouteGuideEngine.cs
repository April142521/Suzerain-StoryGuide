using System;
using System.Collections.Generic;

namespace SuzerainStoryGuide.Core;

public enum VerdictTier
{
    None,
    Good,
    Recommended,
    Caution,
    Danger,
    StatPositive,
    StatTradeoff,
    StatNegative
}

public readonly struct GuideVerdict
{
    public readonly VerdictTier Tier;
    public readonly string Reason;
    /// <summary>0 = 核心主线规则, 1 = 大额数值感知, 2 = 全部+1/-1数值感知</summary>
    public readonly byte StatHintLevel;

    public GuideVerdict(VerdictTier tier, string reason, byte statHintLevel = 0)
    {
        Tier = tier;
        Reason = reason ?? "";
        StatHintLevel = statHintLevel;
    }

    public bool HasBadge => Tier != VerdictTier.None;

    public static readonly GuideVerdict None = new GuideVerdict(VerdictTier.None, "");
    public static GuideVerdict Rec(string reason) => new GuideVerdict(VerdictTier.Recommended, reason);
    public static GuideVerdict Good(string reason) => new GuideVerdict(VerdictTier.Good, reason);
    public static GuideVerdict Warn(string reason) => new GuideVerdict(VerdictTier.Caution, reason);
    public static GuideVerdict Danger(string reason) => new GuideVerdict(VerdictTier.Danger, reason);
    public static GuideVerdict StatPos(string reason, byte level = 1) => new GuideVerdict(VerdictTier.StatPositive, reason, statHintLevel: level);
    public static GuideVerdict StatMix(string reason, byte level = 1) => new GuideVerdict(VerdictTier.StatTradeoff, reason, statHintLevel: level);
    public static GuideVerdict StatNeg(string reason, byte level = 1) => new GuideVerdict(VerdictTier.StatNegative, reason, statHintLevel: level);

    public (string fullPrefix, string iconOnlyPrefix) FormatPrefixes()
    {
        if (!HasBadge) return (null, null);

        string color;
        string label;
        switch (Tier)
        {
            case VerdictTier.Recommended:
                color = "#ffd866";
                label = "完美线推荐";
                break;
            case VerdictTier.Good:
                color = "#7ae582";
                label = "推荐";
                break;
            case VerdictTier.Caution:
                color = "#f4a261";
                label = "谨慎";
                break;
            case VerdictTier.Danger:
                color = "#ff6b6b";
                label = "避坑";
                break;
            case VerdictTier.StatPositive:
                color = "#8ce99a";
                label = "利好";
                break;
            case VerdictTier.StatTradeoff:
                color = "#74c0fc";
                label = "权衡";
                break;
            case VerdictTier.StatNegative:
                color = "#ffa94d";
                label = "扣分";
                break;
            default:
                return (null, null);
        }

        string iconOnly = $"<color={color}><b>[{label}]</b></color> ";
        string full = string.IsNullOrEmpty(Reason)
            ? iconOnly
            : $"<color={color}><b>[{label}·{Escape(Reason)}]</b></color> ";
        return (full, iconOnly);
    }

    private static string Escape(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        return s.Replace("<", "＜").Replace(">", "＞");
    }
}

internal static class RouteGuideEngine
{
    internal static GuideVerdict EvaluateDialogueChoice(string rawNodeId, string menuText)
    {
        ActiveCampaign camp = LiveState.GetActiveCampaign();
        string norm = FlowGraphScanner.NormalizeId(rawNodeId);

        // 1. Exact curated NodeId lookup first (checks active campaign, falls back to both for Prologue)
        if (norm != null)
        {
            if (camp != ActiveCampaign.Rizia && SordlandRouteRules.CuratedChoices.TryGetValue(norm, out GuideVerdict sv))
                return sv;
            if (camp != ActiveCampaign.Sordland && RiziaRouteRules.CuratedChoices.TryGetValue(norm, out GuideVerdict rv))
                return rv;
        }

        // 2. Live FlowGraph + choice_effects.json scan
        ChoiceScanResult scan = FlowGraphScanner.ScanChoice(rawNodeId);

        // Detect campaign from mutations if in Prologue / transition
        if (camp == ActiveCampaign.None)
        {
            for (int i = 0; i < scan.Mutations.Count; i++)
            {
                if (scan.Mutations[i].Var.StartsWith("BaseGame.", StringComparison.Ordinal)) { camp = ActiveCampaign.Sordland; break; }
                if (scan.Mutations[i].Var.StartsWith("RiziaDLC.", StringComparison.Ordinal)) { camp = ActiveCampaign.Rizia; break; }
            }
        }

        GuideVerdict dyn = GuideVerdict.None;
        if (camp == ActiveCampaign.Sordland)
            dyn = SordlandRouteRules.ClassifyDynamic(scan, menuText);
        else if (camp == ActiveCampaign.Rizia)
            dyn = RiziaRouteRules.ClassifyDynamic(scan, menuText);

        if (dyn.HasBadge) return dyn;

        // 3. Smart Stat Awareness fallback (non-spoilery [利好]/[权衡]/[扣分] for significant stat swings)
        return SmartStatAdvisor.Evaluate(camp, scan);
    }

    internal static GuideVerdict EvaluatePanelOption(string key, string instruction, string optionText)
    {
        if (!string.IsNullOrEmpty(key))
        {
            if (SordlandRouteRules.CuratedPanels.TryGetValue(key, out GuideVerdict sv)) return sv;
            if (RiziaRouteRules.CuratedPanels.TryGetValue(key, out GuideVerdict rv)) return rv;
        }

        var scan = new ChoiceScanResult { NodeId = key ?? "" };
        if (!string.IsNullOrWhiteSpace(instruction))
        {
            scan.Mutations.AddRange(FlowGraphScanner.ParseInstruction(instruction));
        }

        ActiveCampaign camp = LiveState.GetActiveCampaign();
        if (camp == ActiveCampaign.None && scan.Mutations.Count > 0)
        {
            if (scan.Mutations[0].Var.StartsWith("BaseGame.", StringComparison.Ordinal)) camp = ActiveCampaign.Sordland;
            else if (scan.Mutations[0].Var.StartsWith("RiziaDLC.", StringComparison.Ordinal)) camp = ActiveCampaign.Rizia;
        }

        GuideVerdict dyn = GuideVerdict.None;
        if (camp == ActiveCampaign.Sordland) dyn = SordlandRouteRules.ClassifyDynamic(scan, optionText);
        else if (camp == ActiveCampaign.Rizia) dyn = RiziaRouteRules.ClassifyDynamic(scan, optionText);

        if (dyn.HasBadge) return dyn;
        return SmartStatAdvisor.Evaluate(camp, scan);
    }

    internal static (string fullBanner, string iconOnlyBanner) EvaluateBill(string billKey)
    {
        if (string.IsNullOrEmpty(billKey)) return (null, null);
        bool sign;
        string reason;
        if (SordlandRouteRules.CuratedBills.TryGetValue(billKey, out var sb))
        {
            sign = sb.sign;
            reason = sb.reason;
        }
        else if (RiziaRouteRules.CuratedBills.TryGetValue(billKey, out var rb))
        {
            sign = rb.sign;
            reason = rb.reason;
        }
        else
        {
            return (null, null);
        }

        string action = sign ? "签署此法案" : "否决此法案";
        string color = sign ? "#ffd866" : "#ff8585";
        string shortB = $"<color={color}><b>[完美线推荐：{action}]</b></color>\n";
        string fullB = $"<color={color}><b>[完美线推荐：{action}]</b> {reason}</color>\n\n";
        return (fullB, shortB);
    }

    internal static GuideVerdict EvaluateDecree(string decreeKey)
    {
        if (string.IsNullOrEmpty(decreeKey)) return GuideVerdict.None;
        if (SordlandRouteRules.CuratedDecrees.TryGetValue(decreeKey, out GuideVerdict sv)) return sv;
        if (RiziaRouteRules.CuratedDecrees.TryGetValue(decreeKey, out GuideVerdict rv)) return rv;
        return GuideVerdict.None;
    }

    internal static string GetActiveRouteTitle()
    {
        return LiveState.GetActiveCampaign() switch
        {
            ActiveCampaign.Sordland => SordlandRouteRules.RouteTitle,
            ActiveCampaign.Rizia => RiziaRouteRules.RouteTitle,
            ActiveCampaign.NeutralLens => "中立视角（当前未配置路线）",
            _ => "未进入战役（主菜单）"
        };
    }

    internal static List<(string label, bool done)> GetActiveMilestones()
    {
        return LiveState.GetActiveCampaign() switch
        {
            ActiveCampaign.Sordland => SordlandRouteRules.GetMilestones(),
            ActiveCampaign.Rizia => RiziaRouteRules.GetMilestones(),
            _ => new List<(string, bool)>()
        };
    }
}
