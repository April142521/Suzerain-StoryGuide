using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using SuzerainStoryGuide.Mod;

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
    internal static int CurrentTurnNo { get; set; }
    internal static bool InActiveGameplay { get; set; }

    internal static ActiveCampaign GetActiveCampaign()
    {
        try
        {
            var details = StoryPackManager.CurrentStoryPackDetails;
            if (details == null) return ActiveCampaign.None;
            string name = details.NameInDatabase ?? details.StoryPackName ?? "";
            if (string.IsNullOrEmpty(name)) return ActiveCampaign.None;

            string sordName = StoryPackConsts.Sordland.STORY_PACK_NAME_IN_DATABASE ?? "Sordland";
            string riziaName = StoryPackConsts.Rizia.STORY_PACK_NAME_IN_DATABASE ?? "Rizia";

            if (string.Equals(name, sordName, StringComparison.OrdinalIgnoreCase)
                || name.IndexOf("Sordland", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("BaseGame", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return ActiveCampaign.Sordland;
            }
            if (string.Equals(name, riziaName, StringComparison.OrdinalIgnoreCase)
                || name.IndexOf("Rizia", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return ActiveCampaign.Rizia;
            }
            if (name.IndexOf("Neutral", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Media", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return ActiveCampaign.NeutralLens;
            }
        }
        catch { }
        return ActiveCampaign.None;
    }

    internal static bool IsRuntimeLoaded()
    {
        try
        {
            return VeinsRuntimeManager._IsLoaded_k__BackingField && VeinsRuntimeManager._variables != null;
        }
        catch
        {
            return false;
        }
    }

    internal static bool TryGetInt(string varName, out int value)
    {
        value = 0;
        if (string.IsNullOrEmpty(varName)) return false;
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

        try
        {
            LuaResult res = VeinsLuaHelper.GetVariable(varName);
            if (res.IsNil || res.value == null) return false;
            IntPtr objPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(res.value);
            if (objPtr == IntPtr.Zero) return false;
            IntPtr klass = IL2CPP.il2cpp_object_get_class(objPtr);
            if (klass == IntPtr.Zero) return false;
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
                default:
                    return false;
            }
        }
        catch
        {
            return false;
        }
    }

    internal static bool TryGetBool(string varName, out bool value)
    {
        value = false;
        if (string.IsNullOrEmpty(varName)) return false;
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

        try
        {
            LuaResult res = VeinsLuaHelper.GetVariable(varName);
            if (res.IsNil || res.value == null) return false;
            IntPtr objPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(res.value);
            if (objPtr == IntPtr.Zero) return false;
            IntPtr klass = IL2CPP.il2cpp_object_get_class(objPtr);
            if (klass == IntPtr.Zero) return false;
            string typeName = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_class_get_name(klass));
            if (typeName == "Boolean")
            {
                value = Marshal.ReadByte(IL2CPP.il2cpp_object_unbox(objPtr)) != 0;
                return true;
            }
            return false;
        }
        catch
        {
            return false;
        }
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
