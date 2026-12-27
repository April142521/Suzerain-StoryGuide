using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime;
using TMPro;

namespace SuzerainStoryGuide.Mod;

/// <summary>
/// Manages clean PREFIX badges on TextMeshProUGUI widgets.
/// Because ChoiceEffects operates strictly on suffixes (EndsWith), prefix bookkeeping is
/// 100% orthogonal and never collides with ChoiceEffects even when both are toggled live!
/// </summary>
internal static class PrefixOverlayTracker
{
    private sealed class Entry
    {
        public TextMeshProUGUI Tmp;
        public string FullPrefix;
        public string IconOnlyPrefix;
        public string LastWrittenPrefix;
        public byte StatHintLevel;

        public string ActivePrefix(bool showReason)
        {
            if (showReason) return !string.IsNullOrEmpty(FullPrefix) ? FullPrefix : IconOnlyPrefix;
            return !string.IsNullOrEmpty(IconOnlyPrefix) ? IconOnlyPrefix : FullPrefix;
        }
    }

    private static readonly Dictionary<IntPtr, Entry> Tracked = new Dictionary<IntPtr, Entry>();

    internal static string StripKnownPrefix(string raw, string knownA, string knownB = null, string knownC = null)
    {
        if (string.IsNullOrEmpty(raw)) return "";
        if (!string.IsNullOrEmpty(knownA) && raw.StartsWith(knownA, StringComparison.Ordinal))
            return raw.Substring(knownA.Length);
        if (!string.IsNullOrEmpty(knownB) && raw.StartsWith(knownB, StringComparison.Ordinal))
            return raw.Substring(knownB.Length);
        if (!string.IsNullOrEmpty(knownC) && raw.StartsWith(knownC, StringComparison.Ordinal))
            return raw.Substring(knownC.Length);
        return raw;
    }

    internal static void Clear(TextMeshProUGUI tmp)
    {
        if (tmp == null) return;
        IntPtr key = IL2CPP.Il2CppObjectBaseToPtrNotNull(tmp);
        if (key == IntPtr.Zero) return;
        if (Tracked.TryGetValue(key, out Entry prev))
        {
            try
            {
                string current = tmp.text ?? "";
                string stripped = StripKnownPrefix(current, prev.LastWrittenPrefix, prev.FullPrefix, prev.IconOnlyPrefix);
                if (!string.Equals(current, stripped, StringComparison.Ordinal))
                {
                    tmp.text = stripped;
                }
            }
            catch { }
            Tracked.Remove(key);
        }
    }

    internal static bool Apply(TextMeshProUGUI tmp, string fullPrefix, string iconOnlyPrefix, byte statHintLevel = 0)
    {
        if (tmp == null) return false;
        if (string.IsNullOrEmpty(fullPrefix) && string.IsNullOrEmpty(iconOnlyPrefix))
        {
            Clear(tmp);
            return false;
        }

        IntPtr key = IL2CPP.Il2CppObjectBaseToPtrNotNull(tmp);
        if (key == IntPtr.Zero) return false;

        PruneIfLarge();

        Tracked.TryGetValue(key, out Entry prev);
        string current = tmp.text ?? "";
        string baseText = StripKnownPrefix(current, prev?.LastWrittenPrefix, prev?.FullPrefix, prev?.IconOnlyPrefix);
        baseText = StripKnownPrefix(baseText, fullPrefix, iconOnlyPrefix);

        var entry = new Entry
        {
            Tmp = tmp,
            FullPrefix = fullPrefix,
            IconOnlyPrefix = string.IsNullOrEmpty(iconOnlyPrefix) ? fullPrefix : iconOnlyPrefix,
            LastWrittenPrefix = null,
            StatHintLevel = statHintLevel
        };
        Tracked[key] = entry;

        bool shouldShow = StoryGuidePlugin.IsGuideEnabled() && (statHintLevel <= StoryGuidePlugin.GetSmartStatLevel());
        if (!shouldShow)
        {
            if (!string.Equals(current, baseText, StringComparison.Ordinal))
                tmp.text = baseText;
            return false;
        }

        string active = entry.ActivePrefix(StoryGuidePlugin.ShowReason());
        if (string.IsNullOrEmpty(active))
        {
            if (!string.Equals(current, baseText, StringComparison.Ordinal))
                tmp.text = baseText;
            return false;
        }

        string desired = active + baseText;
        entry.LastWrittenPrefix = active;
        if (string.Equals(current, desired, StringComparison.Ordinal)) return false;

        tmp.richText = true;
        tmp.text = desired;
        return true;
    }

    internal static void RefreshAll(bool enabled, bool showReason, int smartStatLevel = 2)
    {
        if (Tracked.Count == 0) return;
        List<IntPtr> dead = null;
        foreach (var kv in Tracked)
        {
            try
            {
                var entry = kv.Value;
                if (entry.Tmp == null || entry.Tmp.WasCollected || entry.Tmp.Pointer == IntPtr.Zero)
                {
                    (dead ??= new List<IntPtr>()).Add(kv.Key);
                    continue;
                }

                string current = entry.Tmp.text ?? "";
                string baseText = StripKnownPrefix(current, entry.LastWrittenPrefix, entry.FullPrefix, entry.IconOnlyPrefix);
                bool showEntry = enabled && (entry.StatHintLevel <= smartStatLevel);
                if (showEntry)
                {
                    string active = entry.ActivePrefix(showReason);
                    entry.Tmp.richText = true;
                    string desired = string.IsNullOrEmpty(active) ? baseText : (active + baseText);
                    entry.LastWrittenPrefix = active;
                    if (!string.Equals(current, desired, StringComparison.Ordinal))
                        entry.Tmp.text = desired;
                }
                else
                {
                    entry.LastWrittenPrefix = null;
                    if (!string.Equals(current, baseText, StringComparison.Ordinal))
                        entry.Tmp.text = baseText;
                }
            }
            catch
            {
                (dead ??= new List<IntPtr>()).Add(kv.Key);
            }
        }
        if (dead != null)
        {
            foreach (IntPtr k in dead) Tracked.Remove(k);
        }
    }

    private static void PruneIfLarge()
    {
        if (Tracked.Count < 320) return;
        var dead = new List<IntPtr>();
        foreach (var kv in Tracked)
        {
            try
            {
                if (kv.Value.Tmp == null || kv.Value.Tmp.WasCollected || kv.Value.Tmp.Pointer == IntPtr.Zero)
                    dead.Add(kv.Key);
            }
            catch { dead.Add(kv.Key); }
        }
        foreach (IntPtr k in dead) Tracked.Remove(k);
        if (Tracked.Count > 512) Tracked.Clear();
    }
}
