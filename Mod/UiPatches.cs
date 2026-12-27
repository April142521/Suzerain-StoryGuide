using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime;
using SuzerainStoryGuide.Core;
using TMPro;

namespace SuzerainStoryGuide.Mod;

internal static class GuideUiHandlers
{
    private sealed class ResponseRecord
    {
        public string NodeId;
        public string MenuText;
    }

    private static readonly Dictionary<IntPtr, ResponseRecord> ResponseByInstance = new Dictionary<IntPtr, ResponseRecord>();
    private static int _loggedCount;

    internal static void OnResponseSetup(TemplateConversationResponse self, Choice response)
    {
        if (self == null || response == null) return;
        try
        {
            string nodeId = response.NodeId;
            if (string.IsNullOrEmpty(nodeId))
            {
                PrefixOverlayTracker.Clear(self.text);
                return;
            }

            IntPtr ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(self);
            string menuText = response.MenuText ?? "";
            if (ptr != IntPtr.Zero)
            {
                if (ResponseByInstance.Count > 512) ResponseByInstance.Clear();
                ResponseByInstance[ptr] = new ResponseRecord { NodeId = nodeId, MenuText = menuText };
            }

            ApplyToResponse(self, nodeId, menuText);
        }
        catch (Exception ex)
        {
            StoryGuidePlugin.Logger?.LogWarning($"{StoryGuidePlugin.Tag} 对话选项引导处理异常：{ex.Message}");
        }
    }

    internal static void OnResponseLocalize(TemplateConversationResponse self)
    {
        if (self == null) return;
        try
        {
            IntPtr ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(self);
            if (ptr == IntPtr.Zero || !ResponseByInstance.TryGetValue(ptr, out ResponseRecord rec)) return;
            if (!string.IsNullOrEmpty(self.id))
            {
                string normSelf = FlowGraphScanner.NormalizeId(self.id);
                string normRec = FlowGraphScanner.NormalizeId(rec.NodeId);
                if (normSelf != null && normRec != null && !string.Equals(normSelf, normRec, StringComparison.Ordinal))
                    return;
            }
            ApplyToResponse(self, rec.NodeId, rec.MenuText);
        }
        catch (Exception ex)
        {
            StoryGuidePlugin.Logger?.LogWarning($"{StoryGuidePlugin.Tag} 刷新对话引导异常：{ex.Message}");
        }
    }

    private static void ApplyToResponse(TemplateConversationResponse self, string nodeId, string menuText)
    {
        string uiText = self.text?.text ?? "";
        string combinedText = string.IsNullOrEmpty(uiText) ? menuText : (menuText + " " + uiText);
        GuideVerdict verdict = RouteGuideEngine.EvaluateDialogueChoice(nodeId, combinedText);
        if (!verdict.HasBadge)
        {
            PrefixOverlayTracker.Clear(self.text);
            return;
        }

        var (full, iconOnly) = verdict.FormatPrefixes();
        bool applied = PrefixOverlayTracker.Apply(self.text, full, iconOnly, verdict.StatHintLevel);
        if (applied && _loggedCount < 10)
        {
            _loggedCount++;
            StoryGuidePlugin.Logger?.LogInfo($"{StoryGuidePlugin.Tag} 已标注对话选项 [{verdict.Tier}] {verdict.Reason}");
        }
    }

    internal static void OnDecisionPanelSetup(DecisionPanel panel)
    {
        if (panel == null) return;
        try
        {
            var list = panel.instantiatedDecisionOptionButtons;
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    ApplyDecisionButton(list[i], panel, i);
                }
            }
            var children = panel.GetComponentsInChildren<TemplateDecisionOptionButton>(true);
            if (children != null)
            {
                for (int i = 0; i < children.Length; i++)
                {
                    ApplyDecisionButton(children[i], panel, -1);
                }
            }
        }
        catch (Exception ex)
        {
            StoryGuidePlugin.Logger?.LogWarning($"{StoryGuidePlugin.Tag} 决策面板引导处理异常：{ex.Message}");
        }
    }

    private static void ApplyDecisionButton(TemplateDecisionOptionButton b, DecisionPanel panel, int position)
    {
        if (b == null) return;
        try
        {
            if (b.currentDecisionData == null || b.currentDecisionOption == null)
            {
                var props = panel?.currentDecisionData?.DecisionProperties;
                if (props?.Options == null || position < 0 || position >= props.Options.Count) return;
                b.currentDecisionData = panel.currentDecisionData;
                b.currentDecisionOption = props.Options[position];
                b.index = position;
            }
            OnDecisionOptionButton(b);
        }
        catch { }
    }

    internal static void OnDecisionOptionButton(TemplateDecisionOptionButton self)
    {
        if (self == null) return;
        try
        {
            var data = self.currentDecisionData;
            var opt = self.currentDecisionOption;
            if (data == null || opt == null) return;

            string key = (data.NameInDatabase ?? "") + "#" + self.index;
            GuideVerdict verdict = RouteGuideEngine.EvaluatePanelOption(key, opt.Instruction, self.decisionOptionText?.text);
            ApplyVerdictToTmp(self.decisionOptionText, verdict);
        }
        catch (Exception ex)
        {
            StoryGuidePlugin.Logger?.LogWarning($"{StoryGuidePlugin.Tag} 决策按钮引导处理异常：{ex.Message}");
        }
    }

    internal static void OnMultipleChoice(TemplateMultipleChoiceOption self)
    {
        if (self == null) return;
        try
        {
            var data = self.currentChoiceData;
            if (data?.MultipleChoiceOptionProperties == null) return;
            string rawTitle = data.MultipleChoiceOptionProperties.Title ?? "";
            string uiTitle = self.title?.text ?? "";
            string combined = string.IsNullOrEmpty(rawTitle) ? uiTitle : (rawTitle + " " + uiTitle);
            GuideVerdict verdict = RouteGuideEngine.EvaluatePanelOption(
                data.NameInDatabase,
                data.MultipleChoiceOptionProperties.Instruction,
                combined);
            ApplyVerdictToTmp(self.title, verdict);
        }
        catch (Exception ex)
        {
            StoryGuidePlugin.Logger?.LogWarning($"{StoryGuidePlugin.Tag} 多选面板引导处理异常：{ex.Message}");
        }
    }

    internal static void OnCarouselChoice(TemplateCarouselChoiceOption self)
    {
        if (self == null) return;
        try
        {
            var data = self.selectedChoiceData;
            if (data?.CarouselChoiceOptionProperties == null) return;
            TextMeshProUGUI target = self.carouselText ?? self.description;
            GuideVerdict verdict = RouteGuideEngine.EvaluatePanelOption(
                data.NameInDatabase,
                data.CarouselChoiceOptionProperties.Instruction,
                target?.text);
            ApplyVerdictToTmp(target, verdict);
        }
        catch (Exception ex)
        {
            StoryGuidePlugin.Logger?.LogWarning($"{StoryGuidePlugin.Tag} 轮播选项引导处理异常：{ex.Message}");
        }
    }

    internal static void OnBillPanel(BillPanel self, BillData billData)
    {
        if (self == null) return;
        try
        {
            BillData data = billData ?? self.currentBillData;
            if (data == null || string.IsNullOrEmpty(data.NameInDatabase))
            {
                PrefixOverlayTracker.Clear(self.billDescriptionText);
                return;
            }
            var (fullBanner, shortBanner) = RouteGuideEngine.EvaluateBill(data.NameInDatabase);
            PrefixOverlayTracker.Apply(self.billDescriptionText, fullBanner, shortBanner);
        }
        catch (Exception ex)
        {
            StoryGuidePlugin.Logger?.LogWarning($"{StoryGuidePlugin.Tag} 法案面板引导处理异常：{ex.Message}");
        }
    }

    internal static void OnDecreeRow(TemplateDecree self, DecreeData decreeData)
    {
        if (self == null) return;
        try
        {
            DecreeData data = decreeData ?? self.currentDecreeData;
            if (data == null || string.IsNullOrEmpty(data.NameInDatabase))
            {
                PrefixOverlayTracker.Clear(self.decreeTitle);
                return;
            }
            GuideVerdict verdict = RouteGuideEngine.EvaluateDecree(data.NameInDatabase);
            ApplyVerdictToTmp(self.decreeTitle, verdict);
        }
        catch (Exception ex)
        {
            StoryGuidePlugin.Logger?.LogWarning($"{StoryGuidePlugin.Tag} 法令列表引导处理异常：{ex.Message}");
        }
    }

    internal static void OnDecreeDetails(DecreeDetailsPage self, DecreeData decreeData)
    {
        if (self == null) return;
        try
        {
            DecreeData data = decreeData ?? self.currentDecreeData;
            if (data == null || string.IsNullOrEmpty(data.NameInDatabase))
            {
                PrefixOverlayTracker.Clear(self.decreeDetailsDescription);
                return;
            }
            GuideVerdict verdict = RouteGuideEngine.EvaluateDecree(data.NameInDatabase);
            if (!verdict.HasBadge)
            {
                PrefixOverlayTracker.Clear(self.decreeDetailsDescription);
                return;
            }
            var (full, iconOnly) = verdict.FormatPrefixes();
            PrefixOverlayTracker.Apply(
                self.decreeDetailsDescription,
                string.IsNullOrEmpty(full) ? null : (full.TrimEnd() + "\n\n"),
                string.IsNullOrEmpty(iconOnly) ? null : (iconOnly.TrimEnd() + "\n"));
        }
        catch (Exception ex)
        {
            StoryGuidePlugin.Logger?.LogWarning($"{StoryGuidePlugin.Tag} 法令详情引导处理异常：{ex.Message}");
        }
    }

    internal static void OnGameFlowProgress(GameFlowManager mgr, bool enforceGuard)
    {
        if (mgr == null) return;
        try
        {
            LiveState.CurrentTurnNo = mgr.CurrentTurnNo;
            LiveState.InActiveGameplay = true;
            if (enforceGuard && mgr.CurrentTurnNo >= 1)
            {
                AntiRegretGuard.EnforcePeriodic(force: true);
            }
        }
        catch { }
    }

    private static void ApplyVerdictToTmp(TextMeshProUGUI tmp, GuideVerdict verdict)
    {
        if (tmp == null) return;
        if (!verdict.HasBadge)
        {
            PrefixOverlayTracker.Clear(tmp);
            return;
        }
        var (full, iconOnly) = verdict.FormatPrefixes();
        PrefixOverlayTracker.Apply(tmp, full, iconOnly, verdict.StatHintLevel);
    }
}

// ============================================================================
// Harmony Patches — Prefix overlay (orthogonal to ChoiceEffects suffix overlay)
// ============================================================================

[HarmonyPatch(typeof(TemplateConversationResponse), "Setup")]
internal static class GuideResponseSetupPatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(TemplateConversationResponse __instance, Choice response)
        => GuideUiHandlers.OnResponseSetup(__instance, response);
}

[HarmonyPatch(typeof(TemplateConversationResponse), "SetLocalizableTexts")]
internal static class GuideResponseLocalizePatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(TemplateConversationResponse __instance)
        => GuideUiHandlers.OnResponseLocalize(__instance);
}

[HarmonyPatch(typeof(DecisionPanel), "Setup")]
internal static class GuideDecisionPanelPatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(DecisionPanel __instance)
        => GuideUiHandlers.OnDecisionPanelSetup(__instance);
}

[HarmonyPatch(typeof(TemplateDecisionOptionButton), "SetLocalizableTexts")]
internal static class GuideDecisionButtonLocalizePatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(TemplateDecisionOptionButton __instance)
        => GuideUiHandlers.OnDecisionOptionButton(__instance);
}

[HarmonyPatch(typeof(TemplateMultipleChoiceOption), "Setup")]
internal static class GuideMultipleChoicePatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(TemplateMultipleChoiceOption __instance)
        => GuideUiHandlers.OnMultipleChoice(__instance);
}

[HarmonyPatch(typeof(TemplateMultipleChoiceOption), "SetLocalizableTexts")]
internal static class GuideMultipleChoiceLocalizePatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(TemplateMultipleChoiceOption __instance)
        => GuideUiHandlers.OnMultipleChoice(__instance);
}

[HarmonyPatch(typeof(TemplateCarouselChoiceOption), "Setup")]
internal static class GuideCarouselPatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(TemplateCarouselChoiceOption __instance)
        => GuideUiHandlers.OnCarouselChoice(__instance);
}

[HarmonyPatch(typeof(TemplateCarouselChoiceOption), "OnCarouselChanged")]
internal static class GuideCarouselChangedPatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(TemplateCarouselChoiceOption __instance)
        => GuideUiHandlers.OnCarouselChoice(__instance);
}

[HarmonyPatch(typeof(BillPanel), "Setup")]
internal static class GuideBillSetupPatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(BillPanel __instance, BillData billData)
        => GuideUiHandlers.OnBillPanel(__instance, billData);
}

[HarmonyPatch(typeof(BillPanel), "SetLocalizableTexts")]
internal static class GuideBillLocalizePatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(BillPanel __instance)
        => GuideUiHandlers.OnBillPanel(__instance, __instance.currentBillData);
}

[HarmonyPatch(typeof(TemplateDecree), "Setup")]
internal static class GuideDecreeRowSetupPatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(TemplateDecree __instance, DecreeData decreeData)
        => GuideUiHandlers.OnDecreeRow(__instance, decreeData);
}

[HarmonyPatch(typeof(TemplateDecree), "SetLocalizableTexts")]
internal static class GuideDecreeRowLocalizePatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(TemplateDecree __instance)
        => GuideUiHandlers.OnDecreeRow(__instance, __instance.currentDecreeData);
}

[HarmonyPatch(typeof(DecreeDetailsPage), "Setup")]
internal static class GuideDecreeDetailsSetupPatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(DecreeDetailsPage __instance, DecreeData decreeData)
        => GuideUiHandlers.OnDecreeDetails(__instance, decreeData);
}

[HarmonyPatch(typeof(DecreeDetailsPage), "SetLocalizableTexts")]
internal static class GuideDecreeDetailsLocalizePatch
{
    [HarmonyPostfix, HarmonyPriority(Priority.Last)]
    private static void Postfix(DecreeDetailsPage __instance)
        => GuideUiHandlers.OnDecreeDetails(__instance, __instance.currentDecreeData);
}

[HarmonyPatch(typeof(GameFlowManager), "InitializeTurnData")]
internal static class GuideTurnInitPatch
{
    [HarmonyPostfix]
    private static void Postfix(GameFlowManager __instance)
        => GuideUiHandlers.OnGameFlowProgress(__instance, enforceGuard: true);
}

[HarmonyPatch(typeof(GameFlowManager), "EvaluateCurrentStep")]
internal static class GuideEvalStepPatch
{
    [HarmonyPostfix]
    private static void Postfix(GameFlowManager __instance)
        => GuideUiHandlers.OnGameFlowProgress(__instance, enforceGuard: true);
}

[HarmonyPatch(typeof(GameFlowManager), "OnStepEndInGameFlow")]
internal static class GuideStepEndPatch
{
    [HarmonyPostfix]
    private static void Postfix(GameFlowManager __instance)
        => GuideUiHandlers.OnGameFlowProgress(__instance, enforceGuard: true);
}

[HarmonyPatch(typeof(GameFlowManager), "OnTurnEndReached")]
internal static class GuideTurnEndPatch
{
    [HarmonyPostfix]
    private static void Postfix(GameFlowManager __instance)
        => GuideUiHandlers.OnGameFlowProgress(__instance, enforceGuard: true);
}
