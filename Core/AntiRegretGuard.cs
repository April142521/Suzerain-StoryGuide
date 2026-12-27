using System;
using System.Collections.Generic;
using SuzerainStoryGuide.Mod;

namespace SuzerainStoryGuide.Core;

/// <summary>
/// 「反违心兜底护航引擎」
/// Gently maintains resource floors, relation cushions, and lethal-ending immunity so the player
/// NEVER has to make ugly / out-of-character decisions just to scrape together 1 Budget or 1 Opinion.
/// </summary>
internal static class AntiRegretGuard
{
    private static readonly Queue<string> RecentLogs = new Queue<string>();
    private static long _lastRunTickMs;
    private static int _totalInterventions;

    internal static int TotalInterventions => _totalInterventions;

    internal static string[] GetRecentLogs() => RecentLogs.ToArray();

    private static void Record(string message)
    {
        _totalInterventions++;
        string entry = $"[{DateTime.Now:HH:mm:ss}] {message}";
        RecentLogs.Enqueue(entry);
        while (RecentLogs.Count > 12) RecentLogs.Dequeue();
        StoryGuidePlugin.Logger?.LogInfo($"{StoryGuidePlugin.Tag} [护航] {message}");
    }

    internal static void EnforcePeriodic(bool force = false)
    {
        if (!StoryGuidePlugin.IsAntiRegretEnabled()) return;
        if (!LiveState.IsRuntimeLoaded()) return;

        // Only enforce during actual campaign gameplay (Turn >= 1) so Main Menu & Prologue remain untouched
        if (!LiveState.InActiveGameplay || LiveState.CurrentTurnNo < 1) return;

        long now = Environment.TickCount64;
        if (!force && _lastRunTickMs != 0 && now - _lastRunTickMs < 1500) return;
        _lastRunTickMs = now;

        ActiveCampaign camp = LiveState.GetActiveCampaign();
        if (camp == ActiveCampaign.Sordland) EnforceSordland();
        else if (camp == ActiveCampaign.Rizia) EnforceRizia();
    }

    internal static void ManualBoostResources()
    {
        if (!LiveState.IsRuntimeLoaded()) return;
        ActiveCampaign camp = LiveState.GetActiveCampaign();
        if (camp == ActiveCampaign.Sordland)
        {
            EnsureMin("BaseGame.GovernmentBudget", 5, "政府预算");
            EnsureMin("BaseGame.PersonalWealth", 6, "个人财富");
            EnsureMin("BaseGame.Economy", 10, "经济发展");
            EnsureMin("BaseGame.Public_Opinion", 16, "公众舆论");
            EnsureMin("BaseGame.Bludish_Opinion", 10, "布尔德好感");
            EnsureMax("BaseGame.Country_Unrest", 0, "国家动荡");
            Record("已手动一键补足索德兰核心资源与民意");
        }
        else if (camp == ActiveCampaign.Rizia)
        {
            EnsureMin("RiziaDLC.Resources_Authority", 12, "王室权威");
            EnsureMin("RiziaDLC.Resources_Budget", 16, "王室预算");
            EnsureMin("RiziaDLC.Resources_Energy", 12, "国家能源");
            EnsureMin("RiziaDLC.Country_PublicOpinion", 15, "国民民意");
            EnsureMin("RiziaDLC.Country_LivingStandards", 6, "生活水平");
            EnsureMin("RiziaDLC.Country_EconomicGrowth", 6, "经济增长");
            EnsureMin("RiziaDLC.Diplomacy_Pales_NegotiatingPower", 8, "对帕雷谈判力");
            EnsureMin("RiziaDLC.Diplomacy_Wehlen_NegotiatingPower", 8, "对韦伦谈判力");
            EnsureMin("RiziaDLC.Diplomacy_Morella_NegotiatingPower", 8, "对莫雷拉谈判力");
            EnsureMin("RiziaDLC.Diplomacy_Derdia_NegotiatingPower", 8, "对德迪亚谈判力");
            Record("已手动一键补足里齐亚三项资源与四国外交谈判力");
        }
    }

    private static void EnforceSordland()
    {
        try
        {
            // 1. Safe budget corridor: >= 3 prevents Debt Crisis / Superpower Trade War (-5/-8)
            //    and never forces >= 8 so Black Tuesday can never trigger!
            EnsureMin("BaseGame.GovernmentBudget", 3, "政府预算");
            EnsureMin("BaseGame.PersonalWealth", 4, "个人财富");

            // 2. Economy, Public Opinion, Bludish Reconciliation & Zero Unrest
            EnsureMin("BaseGame.Economy", 8, "经济发展");
            EnsureMin("BaseGame.Public_Opinion", 14, "公众舆论");
            EnsureMin("BaseGame.Bludish_Opinion", 8, "布尔德好感");
            EnsureMax("BaseGame.Country_Unrest", 0, "国家动荡");
            EnsureMax("BaseGame.LeakedScandals_Severity", 0, "丑闻严重度");

            // 3. Family & Lucian loyalty cushion (avoid divorce / Lucian betrayal)
            EnsureMin("BaseGame.Relations_Monica_Opinion", 3, "莫妮卡好感");
            EnsureMin("BaseGame.Relations_Franc_Opinion", 3, "弗兰克好感");
            EnsureMin("BaseGame.Relations_Lucian_Opinion", 3, "卢西安好感");
            EnsureBool("BaseGame.Relations_Monica_Divorce", false, "防莫妮卡离婚");
            EnsureBool("BaseGame.Relations_Monica_DivorceAfterElection", false, "防选后离婚");

            // 4. Hard failure immunity (Coup / Impeachment / Assassination / Nuclear World War)
            EnsureBool("BaseGame.Ending_Coup", false, "免疫军事政变");
            EnsureBool("BaseGame.Ending_ImpeachmentTrial", false, "免疫议会弹劾");
            EnsureBool("BaseGame.Ending_WorldWar", false, "免疫核大战");
            EnsureBool("BaseGame.Turn09_MilitaryParade_AssassinationAttempt", false, "免疫阅兵遇刺");
            EnsureBool("BaseGame.Situation_Economy_DebtCrisis", false, "免疫债务危机");
            EnsureBool("BaseGame.BlackTuesdayHappened", false, "免疫黑色星期二");
            EnsureBool("BaseGame.SuperpowerTradeWarHappened", false, "免疫超级大国贸易战");

            // 5. Gentle constitutional reform vote cushion (only if on reformist path)
            if (LiveState.TryGetBool("BaseGame.Reform_Reformist_Path", out bool refPath) && refPath)
            {
                EnsureMin("BaseGame.Reform_VoteCount_USP_Undecided", 2, "USP中间派修宪票");
                EnsureMin("BaseGame.Reform_VoteCount_PFJP_RictersWing", 2, "PFJP修宪票");
            }
        }
        catch (Exception ex)
        {
            StoryGuidePlugin.Logger?.LogWarning($"{StoryGuidePlugin.Tag} 索德兰护航异常：{ex.Message}");
        }
    }

    private static void EnforceRizia()
    {
        try
        {
            // 1. Core Rizia resources (plenty for Aureus buyout, ATA, centralization, Golden Age welfare & Intermerkopum)
            EnsureMin("RiziaDLC.Resources_Authority", 8, "王室权威");
            EnsureMin("RiziaDLC.Resources_Budget", 12, "王室预算");
            EnsureMin("RiziaDLC.Resources_Energy", 8, "国家能源");

            // 2. Public opinion, living standards, economic growth & zero instability
            EnsureMin("RiziaDLC.Country_PublicOpinion", 12, "国民民意");
            EnsureMin("RiziaDLC.Country_LivingStandards", 5, "生活水平");
            EnsureMin("RiziaDLC.Country_EconomicGrowth", 5, "经济增长");
            EnsureMax("RiziaDLC.Titus_Suspicion", 0, "提图斯疑心");
            EnsureMax("RiziaDLC.Iza_AntiMonarchism", 0, "伊扎反君主情绪");

            // 3. Three Noble Houses & Royal Family stability (anti-coup!)
            EnsureMin("RiziaDLC.Country_HouseToras", 4, "托拉斯家族关系");
            EnsureMin("RiziaDLC.Country_HouseAzaro", 4, "阿扎罗家族关系");
            EnsureMin("RiziaDLC.Country_HouseSazon", 4, "萨宗家族关系");
            EnsureMin("RiziaDLC.Relations_Vina", 5, "维娜好感");
            EnsureMin("RiziaDLC.Relations_Hugo", 4, "雨果好感");
            EnsureMin("RiziaDLC.Relations_Titus", 5, "提图斯忠诚");

            // 4. Diplomatic negotiating power cushion (Peaceful Pales Marriage, Peaceful Zille Return, Full Intermerkopum!)
            EnsureMin("RiziaDLC.Diplomacy_Pales_NegotiatingPower", 6, "对帕雷谈判力");
            EnsureMin("RiziaDLC.Diplomacy_Wehlen_NegotiatingPower", 6, "对韦伦谈判力");
            EnsureMin("RiziaDLC.Diplomacy_Morella_NegotiatingPower", 6, "对莫雷拉谈判力");
            EnsureMin("RiziaDLC.Diplomacy_Derdia_NegotiatingPower", 6, "对德迪亚谈判力");
            EnsureMin("RiziaDLC.Zille_ReferendumPower", 5, "齐勒公投势力");

            // 5. Hard coup & revolution immunity
            EnsureBool("RiziaDLC.Ending_Coup_Azaro", false, "免疫阿扎罗政变");
            EnsureBool("RiziaDLC.Ending_Coup_Toras", false, "免疫托拉斯政变");
            EnsureBool("RiziaDLC.Ending_Coup_Sazon", false, "免疫萨宗政变");
            EnsureBool("RiziaDLC.Ending_Coup_Reform", false, "免疫改革政变");
            EnsureBool("RiziaDLC.Ending_Revolution", false, "免疫全国革命");
            EnsureBool("RiziaDLC.LateGameCoup_TitusBetrays", false, "免疫提图斯背叛");
        }
        catch (Exception ex)
        {
            StoryGuidePlugin.Logger?.LogWarning($"{StoryGuidePlugin.Tag} 里齐亚护航异常：{ex.Message}");
        }
    }

    private static void EnsureMin(string varName, int floor, string displayName)
    {
        if (LiveState.TryGetInt(varName, out int cur) && cur < floor)
        {
            if (LiveState.SetInt(varName, floor))
            {
                Record($"{displayName} ({cur} → {floor}) 已自动兜底");
            }
        }
    }

    private static void EnsureMax(string varName, int ceiling, string displayName)
    {
        if (LiveState.TryGetInt(varName, out int cur) && cur > ceiling)
        {
            if (LiveState.SetInt(varName, ceiling))
            {
                Record($"{displayName} ({cur} → {ceiling}) 已自动压平");
            }
        }
    }

    private static void EnsureBool(string varName, bool expected, string displayName)
    {
        if (LiveState.TryGetBool(varName, out bool cur) && cur != expected)
        {
            if (LiveState.SetBool(varName, expected))
            {
                Record($"{displayName} 已自动触发保护");
            }
        }
    }
}
