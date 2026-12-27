using System;
using System.Collections.Generic;

namespace SuzerainStoryGuide.Core;

/// <summary>
/// 「智能数值与腐败感知层」 (v1.1.0)
/// Evaluates non-curated choices for meaningful stat swings (Budget, Economy, Public Opinion,
/// Election Votes, Bludish Opinion, Democratic, Unrest, Rizia Authority/Budget/Energy/Houses/Diplomacy)
/// and returns a compact, spoiler-free [利好] / [权衡] / [扣分] badge without spamming trivial +1 RP lines.
/// </summary>
internal static class SmartStatAdvisor
{
    private readonly struct MetricSpec
    {
        public readonly string Var;
        public readonly string Label;
        public readonly float Weight;
        public readonly bool Inverted; // true => lower is better (e.g. Unrest, Suspicion)

        public MetricSpec(string varName, string label, float weight, bool inverted = false)
        {
            Var = varName;
            Label = label;
            Weight = weight;
            Inverted = inverted;
        }
    }

    private readonly struct ImpactItem
    {
        public readonly string Text;
        public readonly float Score; // always positive magnitude
        public readonly bool IsPositive;

        public ImpactItem(string text, float score, bool isPositive)
        {
            Text = text;
            Score = score;
            IsPositive = isPositive;
        }
    }

    private static readonly MetricSpec[] SordlandMetrics =
    {
        new MetricSpec("BaseGame.Economy", "经济", 3.0f),
        new MetricSpec("BaseGame.GovernmentBudget", "预算", 2.5f),
        new MetricSpec("BaseGame.Election_Ending_Vote", "选票", 3.0f),
        new MetricSpec("BaseGame.Country_Unrest", "动荡", 2.5f, inverted: true),
        new MetricSpec("BaseGame.LeakedScandals_Severity", "丑闻", 3.0f, inverted: true),
        new MetricSpec("BaseGame.Public_Opinion", "民意", 1.5f),
        new MetricSpec("BaseGame.Bludish_Opinion", "布尔德", 1.5f),
        new MetricSpec("BaseGame.Democratic", "民主", 1.25f),
        new MetricSpec("BaseGame.PersonalWealth", "财富", 1.5f),
        new MetricSpec("BaseGame.Relations_Monica_Opinion", "莫妮卡", 1.5f),
        new MetricSpec("BaseGame.Relations_Franc_Opinion", "弗兰克", 1.5f),
        new MetricSpec("BaseGame.Relations_Lucian_Opinion", "卢西安", 1.5f),
        new MetricSpec("BaseGame.Faction_PFJP", "改革派", 1.0f),
        new MetricSpec("BaseGame.Faction_Reformists", "党内改革派", 1.0f),
    };

    private static readonly MetricSpec[] RiziaMetrics =
    {
        new MetricSpec("RiziaDLC.Resources_Authority", "权威", 2.5f),
        new MetricSpec("RiziaDLC.Resources_Budget", "预算", 2.0f),
        new MetricSpec("RiziaDLC.Resources_Energy", "能源", 2.0f),
        new MetricSpec("RiziaDLC.Country_LivingStandards", "民生", 2.5f),
        new MetricSpec("RiziaDLC.Country_EconomicGrowth", "经济", 2.5f),
        new MetricSpec("RiziaDLC.Titus_Suspicion", "提图斯疑心", 2.5f, inverted: true),
        new MetricSpec("RiziaDLC.Iza_AntiMonarchism", "反君主情绪", 2.5f, inverted: true),
        new MetricSpec("RiziaDLC.Diplomacy_Pales_NegotiatingPower", "帕雷外交", 2.0f),
        new MetricSpec("RiziaDLC.Diplomacy_Wehlen_NegotiatingPower", "韦伦外交", 2.0f),
        new MetricSpec("RiziaDLC.Diplomacy_Morella_NegotiatingPower", "莫雷拉外交", 2.0f),
        new MetricSpec("RiziaDLC.Diplomacy_Derdia_NegotiatingPower", "德迪亚外交", 2.0f),
        new MetricSpec("RiziaDLC.Zille_ReferendumPower", "齐勒势力", 2.0f),
        new MetricSpec("RiziaDLC.Country_PublicOpinion", "民意", 1.5f),
        new MetricSpec("RiziaDLC.Country_HouseToras", "托拉斯", 1.5f),
        new MetricSpec("RiziaDLC.Country_HouseAzaro", "阿扎罗", 1.5f),
        new MetricSpec("RiziaDLC.Country_HouseSazon", "萨宗", 1.5f),
        new MetricSpec("RiziaDLC.Relations_Vina", "维娜", 1.5f),
        new MetricSpec("RiziaDLC.Relations_Hugo", "雨果", 1.25f),
        new MetricSpec("RiziaDLC.Relations_Titus", "提图斯", 1.5f),
    };

    internal static GuideVerdict Evaluate(ActiveCampaign camp, ChoiceScanResult scan)
    {
        if (scan == null || scan.Mutations.Count == 0) return GuideVerdict.None;
        if (camp != ActiveCampaign.Sordland && camp != ActiveCampaign.Rizia) return GuideVerdict.None;

        var impacts = new List<ImpactItem>();
        float posWeight = 0f;
        float negWeight = 0f;

        MetricSpec[] specs = camp == ActiveCampaign.Sordland ? SordlandMetrics : RiziaMetrics;
        for (int i = 0; i < specs.Length; i++)
        {
            MetricSpec m = specs[i];
            int delta = scan.SumDelta(m.Var);
            if (delta == 0) continue;

            bool isGood = m.Inverted ? (delta < 0) : (delta > 0);
            float mag = Math.Abs(delta) * m.Weight;
            string tag = FormatTag(m.Label, delta, m.Inverted);

            impacts.Add(new ImpactItem(tag, mag, isGood));
            if (isGood) posWeight += mag;
            else negWeight += mag;
        }

        // Grouped prefix metrics (Reform vote counts in Sordland, per-turn modifiers in Rizia)
        if (camp == ActiveCampaign.Sordland)
        {
            int voteSum = SumPrefixDelta(scan, "BaseGame.Reform_VoteCount_");
            if (voteSum != 0)
            {
                bool isGood = voteSum > 0;
                float mag = Math.Abs(voteSum) * 2.0f;
                impacts.Add(new ImpactItem(FormatTag("修宪票", voteSum, false), mag, isGood));
                if (isGood) posWeight += mag;
                else negWeight += mag;
            }
        }
        else if (camp == ActiveCampaign.Rizia)
        {
            AddGroupedModifier(scan, "RiziaDLC.Authority_Modifier_", "回合权威", 3.0f, impacts, ref posWeight, ref negWeight);
            AddGroupedModifier(scan, "RiziaDLC.Budget_Modifier_", "回合预算", 3.0f, impacts, ref posWeight, ref negWeight);
            AddGroupedModifier(scan, "RiziaDLC.Energy_Modifier_", "回合能源", 3.0f, impacts, ref posWeight, ref negWeight);
        }

        if (impacts.Count == 0) return GuideVerdict.None;

        // Clean anti-spam threshold: ignore minor single +-1 RP mood tweaks
        bool strongPos = posWeight >= 2.5f;
        bool strongNeg = negWeight >= 2.5f;
        bool tradeoff = posWeight >= 2.0f && negWeight >= 2.0f;

        if (!strongPos && !strongNeg && !tradeoff) return GuideVerdict.None;

        // Sort impacts by magnitude descending so the most important 2-3 stats appear first
        impacts.Sort((a, b) => b.Score.CompareTo(a.Score));

        var tags = new List<string>(3);
        int limit = Math.Min(impacts.Count, 3);
        for (int i = 0; i < limit; i++)
        {
            tags.Add(impacts[i].Text);
        }
        string summary = string.Join(" / ", tags);

        if (tradeoff && posWeight < negWeight * 2.2f && negWeight < posWeight * 2.2f)
            return GuideVerdict.StatMix(summary);
        if (posWeight >= negWeight)
            return GuideVerdict.StatPos(summary);
        return GuideVerdict.StatNeg(summary);
    }

    private static void AddGroupedModifier(
        ChoiceScanResult scan,
        string prefix,
        string label,
        float weight,
        List<ImpactItem> impacts,
        ref float posWeight,
        ref float negWeight)
    {
        int sum = SumPrefixDelta(scan, prefix);
        if (sum == 0) return;
        bool isGood = sum > 0;
        float mag = Math.Abs(sum) * weight;
        impacts.Add(new ImpactItem(FormatTag(label, sum, false), mag, isGood));
        if (isGood) posWeight += mag;
        else negWeight += mag;
    }

    private static int SumPrefixDelta(ChoiceScanResult scan, string prefix)
    {
        int sum = 0;
        for (int i = 0; i < scan.Mutations.Count; i++)
        {
            if (scan.Mutations[i].Var.StartsWith(prefix, StringComparison.Ordinal)
                && scan.Mutations[i].TryGetSignedDelta(out int d))
            {
                sum += d;
            }
        }
        return sum;
    }

    private static string FormatTag(string label, int delta, bool inverted)
    {
        if (inverted)
        {
            return delta < 0 ? $"降{label}" : $"{label}+{delta}";
        }
        return delta > 0 ? $"{label}+{delta}" : $"{label}{delta}";
    }
}
