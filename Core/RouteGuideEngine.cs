using System;
using System.Collections.Generic;

namespace SuzerainStoryGuide.Core;

public enum VerdictTier
{
    None,
    Good,
    Recommended,
    Caution,
    Danger
}

public readonly struct GuideVerdict
{
    public readonly VerdictTier Tier;
    public readonly string Reason;

    public GuideVerdict(VerdictTier tier, string reason)
    {
        Tier = tier;
        Reason = reason ?? "";
    }

    public bool HasBadge => Tier != VerdictTier.None;

    public static readonly GuideVerdict None = new GuideVerdict(VerdictTier.None, "");
    public static GuideVerdict Rec(string reason) => new GuideVerdict(VerdictTier.Recommended, reason);
    public static GuideVerdict Good(string reason) => new GuideVerdict(VerdictTier.Good, reason);
    public static GuideVerdict Warn(string reason) => new GuideVerdict(VerdictTier.Caution, reason);
    public static GuideVerdict Danger(string reason) => new GuideVerdict(VerdictTier.Danger, reason);

    public (string fullPrefix, string iconOnlyPrefix) FormatPrefixes()
    {
        if (!HasBadge) return (null, null);

        string color;
        string icon;
        string label;
        switch (Tier)
        {
            case VerdictTier.Recommended:
                color = "#ffd866";
                icon = "★";
                label = "完美线推荐";
                break;
            case VerdictTier.Good:
                color = "#7ae582";
                icon = "✦";
                label = "推荐";
                break;
            case VerdictTier.Caution:
                color = "#f4a261";
                icon = "⚠";
                label = "谨慎";
                break;
            case VerdictTier.Danger:
                color = "#ff6b6b";
                icon = "☠";
                label = "避坑";
                break;
            default:
                return (null, null);
        }

        string iconOnly = $"<color={color}><b>[{icon}{label}]</b></color> ";
        string full = string.IsNullOrEmpty(Reason)
            ? iconOnly
            : $"<color={color}><b>[{icon}{label}·{Escape(Reason)}]</b></color> ";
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

        if (camp == ActiveCampaign.Sordland)
            return SordlandRouteRules.ClassifyDynamic(scan, menuText);
        if (camp == ActiveCampaign.Rizia)
            return RiziaRouteRules.ClassifyDynamic(scan, menuText);

        return GuideVerdict.None;
    }

    internal static GuideVerdict EvaluatePanelOption(string key, string instruction, string optionText)
    {
        if (!string.IsNullOrEmpty(key))
        {
            if (SordlandRouteRules.CuratedPanels.TryGetValue(key, out GuideVerdict sv)) return sv;
            if (RiziaRouteRules.CuratedPanels.TryGetValue(key, out GuideVerdict rv)) return rv;
        }

        if (string.IsNullOrWhiteSpace(instruction)) return GuideVerdict.None;

        var scan = new ChoiceScanResult { NodeId = key ?? "" };
        scan.Mutations.AddRange(FlowGraphScanner.ParseInstruction(instruction));
        if (scan.Mutations.Count == 0) return GuideVerdict.None;

        ActiveCampaign camp = LiveState.GetActiveCampaign();
        if (camp == ActiveCampaign.None)
        {
            if (scan.Mutations[0].Var.StartsWith("BaseGame.", StringComparison.Ordinal)) camp = ActiveCampaign.Sordland;
            else if (scan.Mutations[0].Var.StartsWith("RiziaDLC.", StringComparison.Ordinal)) camp = ActiveCampaign.Rizia;
        }

        if (camp == ActiveCampaign.Sordland) return SordlandRouteRules.ClassifyDynamic(scan, optionText);
        if (camp == ActiveCampaign.Rizia) return RiziaRouteRules.ClassifyDynamic(scan, optionText);
        return GuideVerdict.None;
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
        string icon = sign ? "★" : "✕";
        string shortB = $"<color={color}><b>【{icon} 完美线推荐：{action}】</b></color>\n";
        string fullB = $"<color={color}><b>【{icon} 完美线推荐：{action}】</b>{reason}</color>\n\n";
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
