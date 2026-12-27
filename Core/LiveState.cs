using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using SuzerainStoryGuide.Mod;
using UnityEngine.SceneManagement;

namespace SuzerainStoryGuide.Core;

public enum ActiveCampaign
{
    None,
    Sordland,
    Rizia,
    NeutralLens
}

internal static class LiveState
{
    private static bool _loggedCampaignDiag;

    internal static int CurrentTurnNo { get; set; }
    internal static bool InActiveGameplay { get; set; }

    internal static ActiveCampaign GetActiveCampaign()
    {
        ActiveCampaign detected = DetectCampaignInternal(out string diagInfo);
        if (InActiveGameplay && !_loggedCampaignDiag)
        {
            _loggedCampaignDiag = true;
            StoryGuidePlugin.Logger?.LogInfo($"{StoryGuidePlugin.Tag} 战役检测结果：{detected}（{diagInfo}）");
        }
        return detected;
    }

    private static ActiveCampaign DetectCampaignInternal(out string diag)
    {
        string sceneName = "";
        try { sceneName = SceneManager.GetActiveScene().name ?? ""; } catch { }

        string dbName = "";
        string packName = "";
        bool? isSord = null;
        bool? isRiz = null;
        bool? isNeu = null;

        // Tier 1: Game's own canonical StoryPackDetails flags & names
        try
        {
            StoryPackDetails details = null;
            try { details = StoryPackManager.CurrentStoryPackDetails; } catch { }
            if (details == null)
            {
                try { details = StoryPackManager.currentStoryPackDetails; } catch { }
            }

            if (details != null)
            {
                try { isSord = details.IsSordland; } catch { }
                try { isRiz = details.IsRizia; } catch { }
                try { isNeu = details.IsNeutralLens; } catch { }
                try { dbName = details.NameInDatabase ?? ""; } catch { }
                try { packName = details.StoryPackName ?? ""; } catch { }

                diag = $"scene={sceneName}, db={dbName}, pack={packName}, isSord={isSord}, isRiz={isRiz}, isNeu={isNeu}";

                if (isSord == true) return ActiveCampaign.Sordland;
                if (isRiz == true) return ActiveCampaign.Rizia;
                if (isNeu == true) return ActiveCampaign.NeutralLens;

                string combined = dbName + " " + packName;
                if (ContainsAny(combined, "Rizia")) return ActiveCampaign.Rizia;
                if (ContainsAny(combined, "Neutral", "Media")) return ActiveCampaign.NeutralLens;
                if (ContainsAny(combined, "Sordland", "BaseGame", "Suzerain", "Main")) return ActiveCampaign.Sordland;
            }
        }
        catch { }

        // Tier 2: Included variable sets for the currently loaded StoryPack
        try
        {
            var varSets = StoryPackManager.GetIncludedVariableSetNames();
            if (varSets != null && varSets.Count > 0)
            {
                bool hasBase = false;
                bool hasRizia = false;
                bool hasMedia = false;
                for (int i = 0; i < varSets.Count; i++)
                {
                    string s = varSets[i] ?? "";
                    if (s.IndexOf("Media", StringComparison.OrdinalIgnoreCase) >= 0) hasMedia = true;
                    else if (s.IndexOf("Rizia", StringComparison.OrdinalIgnoreCase) >= 0) hasRizia = true;
                    else if (s.IndexOf("BaseGame", StringComparison.OrdinalIgnoreCase) >= 0) hasBase = true;
                }
                diag = $"scene={sceneName}, varSets(base={hasBase},rizia={hasRizia},media={hasMedia})";
                if (hasMedia) return ActiveCampaign.NeutralLens;
                if (hasRizia) return ActiveCampaign.Rizia;
                if (hasBase && !IsMainMenuScene(sceneName)) return ActiveCampaign.Sordland;
            }
        }
        catch { }

        // Tier 3: Active Unity scene name
        if (!string.IsNullOrEmpty(sceneName) && !IsMainMenuScene(sceneName))
        {
            diag = $"scene={sceneName}";
            if (ContainsAny(sceneName, "Rizia")) return ActiveCampaign.Rizia;
            if (ContainsAny(sceneName, "Neutral", "Media")) return ActiveCampaign.NeutralLens;
            if (ContainsAny(sceneName, "Sordland", "Game", "Map", "Prologue")) return ActiveCampaign.Sordland;
        }

        // Tier 4: Live Gameplay fallback (when GameFlowManager has already fired Turn >= 1)
        if (InActiveGameplay || CurrentTurnNo >= 1)
        {
            bool hasRiziaAuth = TryGetInt("RiziaDLC.Resources_Authority", out _);
            bool hasSordBudget = TryGetInt("BaseGame.GovernmentBudget", out _);
            diag = $"fallback(turn={CurrentTurnNo}, scene={sceneName}, sordBudget={hasSordBudget}, riziaAuth={hasRiziaAuth})";
            if (hasRiziaAuth && !hasSordBudget) return ActiveCampaign.Rizia;
            if (hasSordBudget) return ActiveCampaign.Sordland;
            if (hasRiziaAuth) return ActiveCampaign.Rizia;
        }

        diag = $"none(scene={sceneName}, db={dbName}, pack={packName})";
        return ActiveCampaign.None;
    }

    private static bool IsMainMenuScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return false;
        return ContainsAny(sceneName, "MainMenu", "Menu", "Splash", "Title", "Boot");
    }

    private static bool ContainsAny(string haystack, params string[] needles)
    {
        if (string.IsNullOrEmpty(haystack)) return false;
        for (int i = 0; i < needles.Length; i++)
        {
            if (haystack.IndexOf(needles[i], StringComparison.OrdinalIgnoreCase) >= 0) return true;
        }
        return false;
    }

    internal static bool IsRuntimeLoaded()
    {
        try
        {
            if (IsMainMenuScene(SceneManager.GetActiveScene().name ?? ""))
                return false;
        }
        catch { }

        try
        {
            if (VeinsRuntimeManager._IsLoaded_k__BackingField && VeinsRuntimeManager._variables != null)
                return true;
        }
        catch { }

        return InActiveGameplay;
    }

    internal static void ResetSessionState()
    {
        InActiveGameplay = false;
        CurrentTurnNo = 0;
        _loggedCampaignDiag = false;
    }

    internal static bool TryGetInt(string varName, out int value)
    {
        value = 0;
        if (string.IsNullOrEmpty(varName)) return false;

        // 1. Live Lua VM first (matches ChoiceEffects LiveVariables, guaranteed real-time values!)
        try
        {
            LuaResult res = VeinsLuaHelper.GetVariable(varName);
            if (!res.IsNil && res.value != null)
            {
                IntPtr objPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(res.value);
                if (objPtr != IntPtr.Zero)
                {
                    IntPtr klass = IL2CPP.il2cpp_object_get_class(objPtr);
                    if (klass != IntPtr.Zero)
                    {
                        string typeName = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_class_get_name(klass));
                        switch (typeName)
                        {
                            case "Int32":
                                value = Marshal.ReadInt32(IL2CPP.il2cpp_object_unbox(objPtr));
                                return true;
                            case "Int64":
                                value = (int)Marshal.ReadInt64(IL2CPP.il2cpp_object_unbox(objPtr));
                                return true;
                            case "Single":
                                value = (int)Math.Round(Marshal.PtrToStructure<float>(IL2CPP.il2cpp_object_unbox(objPtr)));
                                return true;
                            case "Double":
                                value = (int)Math.Round(Marshal.PtrToStructure<double>(IL2CPP.il2cpp_object_unbox(objPtr)));
                                return true;
                        }
                    }
                }
            }
        }
        catch { }

        // 2. Fallback to VeinsRuntimeManager._variables
        try
        {
            var dict = VeinsRuntimeManager._variables;
            if (dict != null && dict.ContainsKey(varName))
            {
                var vv = dict[varName];
                if (vv != null)
                {
                    value = vv.IntValue;
                    return true;
                }
            }
        }
        catch { }

        return false;
    }

    internal static bool TryGetBool(string varName, out bool value)
    {
        value = false;
        if (string.IsNullOrEmpty(varName)) return false;

        // 1. Live Lua VM first (guaranteed real-time state!)
        try
        {
            LuaResult res = VeinsLuaHelper.GetVariable(varName);
            if (!res.IsNil && res.value != null)
            {
                IntPtr objPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(res.value);
                if (objPtr != IntPtr.Zero)
                {
                    IntPtr klass = IL2CPP.il2cpp_object_get_class(objPtr);
                    if (klass != IntPtr.Zero)
                    {
                        string typeName = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_class_get_name(klass));
                        if (typeName == "Boolean")
                        {
                            value = Marshal.ReadByte(IL2CPP.il2cpp_object_unbox(objPtr)) != 0;
                            return true;
                        }
                    }
                }
            }
        }
        catch { }

        // 2. Fallback to VeinsRuntimeManager._variables
        try
        {
            var dict = VeinsRuntimeManager._variables;
            if (dict != null && dict.ContainsKey(varName))
            {
                var vv = dict[varName];
                if (vv != null)
                {
                    value = vv.BoolValue;
                    return true;
                }
            }
        }
        catch { }

        return false;
    }

    internal static bool SetInt(string varName, int newValue)
    {
        if (string.IsNullOrEmpty(varName)) return false;
        try
        {
            string stmt = varName + " = " + newValue.ToString(CultureInfo.InvariantCulture);
            VeinsLuaHelper.RunInstant(stmt, null);
            return true;
        }
        catch (Exception ex)
        {
            StoryGuidePlugin.Logger?.LogWarning($"{StoryGuidePlugin.Tag} SetInt({varName}={newValue}) 失败：{ex.Message}");
            return false;
        }
    }

    internal static bool SetBool(string varName, bool newValue)
    {
        if (string.IsNullOrEmpty(varName)) return false;
        try
        {
            string stmt = varName + " = " + (newValue ? "true" : "false");
            VeinsLuaHelper.RunInstant(stmt, null);
            return true;
        }
        catch (Exception ex)
        {
            StoryGuidePlugin.Logger?.LogWarning($"{StoryGuidePlugin.Tag} SetBool({varName}={newValue}) 失败：{ex.Message}");
            return false;
        }
    }

    internal static bool EvalCondition(string expr)
    {
        if (string.IsNullOrWhiteSpace(expr)) return true;
        try
        {
            return VeinsLuaHelper.IsTrue(expr);
        }
        catch
        {
            return false;
        }
    }
}
