using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using SuzerainStoryGuide.Mod;

namespace SuzerainStoryGuide.Core;

public readonly struct VarMutation
{
    public readonly string Var;
    public readonly string Op;   // "=", "+=", "-="
    public readonly string Val;  // "true", "false", integer

    public VarMutation(string varName, string op, string val)
    {
        Var = varName;
        Op = op;
        Val = val;
    }

    public bool IsBoolSet(out bool b)
    {
        if (Op == "=" && string.Equals(Val, "true", StringComparison.OrdinalIgnoreCase)) { b = true; return true; }
        if (Op == "=" && string.Equals(Val, "false", StringComparison.OrdinalIgnoreCase)) { b = false; return true; }
        b = false;
        return false;
    }

    public bool TryGetSignedDelta(out int delta)
    {
        delta = 0;
        if (!double.TryParse(Val, NumberStyles.Float, CultureInfo.InvariantCulture, out double num)) return false;
        int n = (int)Math.Round(num);
        if (Op == "+=") { delta = n; return true; }
        if (Op == "-=") { delta = -n; return true; }
        return false;
    }
}

public sealed class ChoiceScanResult
{
    public string NodeId;
    public string SceneName = "";
    public readonly List<VarMutation> Mutations = new List<VarMutation>();
    public readonly List<string> EndingHints = new List<string>();
    public readonly List<string> VoteLaws = new List<string>();

    public bool SetsBool(string varName, bool expected)
    {
        for (int i = 0; i < Mutations.Count; i++)
        {
            if (string.Equals(Mutations[i].Var, varName, StringComparison.Ordinal)
                && Mutations[i].IsBoolSet(out bool b) && b == expected)
            {
                return true;
            }
        }
        return false;
    }

    public bool SetsBoolContaining(string substring, bool expected)
    {
        if (string.IsNullOrEmpty(substring)) return false;
        for (int i = 0; i < Mutations.Count; i++)
        {
            if (Mutations[i].Var.IndexOf(substring, StringComparison.OrdinalIgnoreCase) >= 0
                && Mutations[i].IsBoolSet(out bool b) && b == expected)
            {
                return true;
            }
        }
        return false;
    }

    public int SumDelta(string varName)
    {
        int sum = 0;
        for (int i = 0; i < Mutations.Count; i++)
        {
            if (string.Equals(Mutations[i].Var, varName, StringComparison.Ordinal)
                && Mutations[i].TryGetSignedDelta(out int d))
            {
                sum += d;
            }
        }
        return sum;
    }
}

internal static class FlowGraphScanner
{
    private static readonly Regex AssignRe = new Regex(
        @"^\s*([A-Za-z_]\w*(?:\.[A-Za-z_]\w*)+)\s*(\+=|-=|=(?!=))\s*([+-]?\d+(?:\.\d+)?|true|false)\b",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Dictionary<string, ChoiceScanResult> DatasetCache = new Dictionary<string, ChoiceScanResult>(StringComparer.Ordinal);
    private static readonly Dictionary<string, string> DatasetBillTitles = new Dictionary<string, string>(StringComparer.Ordinal);
    private static readonly Dictionary<string, string> DatasetDecreeTitles = new Dictionary<string, string>(StringComparer.Ordinal);
    private static bool _datasetLoaded;

    internal static string NormalizeId(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        string t = id.Trim();
        if (t.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
        {
            string hex = t.Substring(2).ToUpperInvariant();
            if (hex.Length > 16) hex = hex.TrimStart('0');
            if (hex.Length < 16) hex = hex.PadLeft(16, '0');
            return "0x" + hex;
        }
        if (ulong.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out ulong u))
        {
            return "0x" + u.ToString("X16");
        }
        return t.ToUpperInvariant();
    }

    internal static void LoadChoiceEffectsSupplement(string path)
    {
        if (_datasetLoaded || string.IsNullOrEmpty(path) || !File.Exists(path)) return;
        try
        {
            JObject root = JObject.Parse(File.ReadAllText(path));
            if (root["choices"] is JObject choices)
            {
                foreach (JProperty prop in choices.Properties())
                {
                    string cid = NormalizeId(prop.Name);
                    if (cid == null || !(prop.Value is JObject obj)) continue;
                    var scan = new ChoiceScanResult
                    {
                        NodeId = cid,
                        SceneName = (string)obj["scene"] ?? ""
                    };
                    if (obj["flags"] is JObject flags)
                    {
                        foreach (JProperty fp in flags.Properties())
                        {
                            bool bv = (bool)fp.Value;
                            scan.Mutations.Add(new VarMutation(fp.Name, "=", bv ? "true" : "false"));
                        }
                    }
                    ReadImmediateArray(obj["immediate"] as JArray, scan.Mutations);
                    ReadImmediateArray(obj["hidden"] as JArray, scan.Mutations);
                    ReadImmediateArray(obj["chain"] as JArray, scan.Mutations);
                    if (obj["vote"] is JArray votes)
                    {
                        foreach (JToken vt in votes)
                        {
                            string law = (string)vt["law"];
                            if (!string.IsNullOrEmpty(law)) scan.VoteLaws.Add(law);
                        }
                    }
                    if (obj["unlock"] is JArray unlocks)
                    {
                        foreach (JToken ut in unlocks)
                        {
                            if (((int?)ut["end"]).GetValueOrDefault() != 0)
                            {
                                string sc = (string)ut["scene"] ?? "";
                                string txt = (string)ut["text"] ?? "";
                                scan.EndingHints.Add(sc + ":" + txt);
                            }
                        }
                    }
                    DatasetCache[cid] = scan;
                }
            }
            if (root["rules"] is JObject rules)
            {
                if (rules["bills"] is JObject bills)
                {
                    foreach (JProperty bp in bills.Properties())
                    {
                        DatasetBillTitles[bp.Name] = (string)bp.Value["title"] ?? bp.Name;
                    }
                }
                if (rules["decrees"] is JObject decrees)
                {
                    foreach (JProperty dp in decrees.Properties())
                    {
                        DatasetDecreeTitles[dp.Name] = (string)dp.Value["title"] ?? dp.Name;
                    }
                }
            }
            _datasetLoaded = true;
            StoryGuidePlugin.Logger?.LogInfo($"{StoryGuidePlugin.Tag} 已加载辅助索引 choice_effects.json：{DatasetCache.Count} 个对话节点，{DatasetBillTitles.Count} 项法案，{DatasetDecreeTitles.Count} 项法令。");
        }
        catch (Exception ex)
        {
            StoryGuidePlugin.Logger?.LogWarning($"{StoryGuidePlugin.Tag} 加载辅助索引失败（将完全依赖实时剧情图）：{ex.Message}");
        }
    }

    private static void ReadImmediateArray(JArray arr, List<VarMutation> target)
    {
        if (arr == null) return;
        for (int i = 0; i < arr.Count; i++)
        {
            if (!(arr[i] is JObject o)) continue;
            string v = (string)o["var"];
            string op = (string)o["op"];
            string val = (string)o["val"];
            if (!string.IsNullOrEmpty(v) && !string.IsNullOrEmpty(op) && val != null)
            {
                target.Add(new VarMutation(v, op, val));
            }
        }
    }

    internal static List<VarMutation> ParseInstruction(string code)
    {
        var list = new List<VarMutation>();
        if (string.IsNullOrWhiteSpace(code)) return list;
        string[] lines = code.Split(new[] { ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < lines.Length; i++)
        {
            string s = lines[i].Trim();
            if (s.Length == 0 || s.StartsWith("--")) continue;
            int commentIdx = s.IndexOf("--", StringComparison.Ordinal);
            if (commentIdx >= 0) s = s.Substring(0, commentIdx).Trim();
            Match m = AssignRe.Match(s);
            if (m.Success)
            {
                list.Add(new VarMutation(m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value.ToLowerInvariant()));
            }
        }
        return list;
    }

    /// <summary>
    /// Combines dataset lookup with live VeinsRuntimeManager._allNodes forward BFS so even choices
    /// omitted from choice_effects.json (such as Constitutional Drafting, War Phase 2, and Pales Marriage)
    /// expose every Lua variable mutation they trigger!
    /// </summary>
    internal static ChoiceScanResult ScanChoice(string rawNodeId)
    {
        string norm = NormalizeId(rawNodeId);
        var result = new ChoiceScanResult { NodeId = norm ?? rawNodeId ?? "" };
        var dedup = new HashSet<string>(StringComparer.Ordinal);

        void AddMut(VarMutation m)
        {
            string k = m.Var + "|" + m.Op + "|" + m.Val;
            if (dedup.Add(k)) result.Mutations.Add(m);
        }

        if (norm != null && DatasetCache.TryGetValue(norm, out ChoiceScanResult cached))
        {
            result.SceneName = cached.SceneName;
            for (int i = 0; i < cached.Mutations.Count; i++) AddMut(cached.Mutations[i]);
            result.EndingHints.AddRange(cached.EndingHints);
            result.VoteLaws.AddRange(cached.VoteLaws);
        }

        // Live BFS over VeinsRuntimeManager._allNodes from the choice node
        try
        {
            var allNodes = VeinsRuntimeManager._allNodes;
            if (allNodes != null && !string.IsNullOrEmpty(rawNodeId))
            {
                string startKey = allNodes.ContainsKey(rawNodeId) ? rawNodeId : (norm != null && allNodes.ContainsKey(norm) ? norm : null);
                if (startKey != null)
                {
                    var visited = new HashSet<string>(StringComparer.Ordinal);
                    var queue = new Queue<(string id, int depth)>();
                    queue.Enqueue((startKey, 0));
                    visited.Add(startKey);

                    int steps = 0;
                    while (queue.Count > 0 && steps < 36)
                    {
                        var (curId, depth) = queue.Dequeue();
                        steps++;
                        if (depth > 8) continue;
                        if (!allNodes.ContainsKey(curId)) continue;
                        FlowNodeData node = allNodes[curId];
                        if (node == null) continue;

                        if (depth == 0 && string.IsNullOrEmpty(result.SceneName) && !string.IsNullOrEmpty(node.Parent))
                        {
                            result.SceneName = TryResolveDialogueName(allNodes, node.Parent);
                        }

                        // Stop traversing if we hit another player-selectable dialogue fragment (not the start node)
                        if (depth > 0)
                        {
                            var frag = node.TryCast<FlowDialogueFragmentData>();
                            if (frag != null && !string.IsNullOrEmpty(frag.MenuText))
                            {
                                continue;
                            }
                        }

                        var instr = node.TryCast<FlowInstructionData>();
                        if (instr != null && !string.IsNullOrEmpty(instr.Expression))
                        {
                            var parsed = ParseInstruction(instr.Expression);
                            for (int i = 0; i < parsed.Count; i++) AddMut(parsed[i]);
                        }

                        var cond = node.TryCast<FlowConditionData>();
                        if (cond != null)
                        {
                            bool ok = LiveState.EvalCondition(cond.Expression);
                            var pins = node.OutputPins;
                            if (pins != null && pins.Count > 0)
                            {
                                int pinIdx = ok ? 0 : (pins.Count > 1 ? 1 : -1);
                                if (pinIdx >= 0 && pinIdx < pins.Count && pins[pinIdx]?.NextNodeIds != null)
                                {
                                    var nexts = pins[pinIdx].NextNodeIds;
                                    for (int j = 0; j < nexts.Count; j++)
                                    {
                                        string nid = nexts[j];
                                        if (!string.IsNullOrEmpty(nid) && visited.Add(nid))
                                            queue.Enqueue((nid, depth + 1));
                                    }
                                }
                            }
                            continue;
                        }

                        var jmp = node.TryCast<FlowJumpData>();
                        if (jmp != null && !string.IsNullOrEmpty(jmp.Target) && visited.Add(jmp.Target))
                        {
                            queue.Enqueue((jmp.Target, depth + 1));
                            continue;
                        }

                        var outPins = node.OutputPins;
                        if (outPins != null)
                        {
                            for (int p = 0; p < outPins.Count; p++)
                            {
                                var nexts = outPins[p]?.NextNodeIds;
                                if (nexts == null) continue;
                                for (int j = 0; j < nexts.Count; j++)
                                {
                                    string nid = nexts[j];
                                    if (!string.IsNullOrEmpty(nid) && visited.Add(nid))
                                        queue.Enqueue((nid, depth + 1));
                                }
                            }
                        }
                    }
                }
            }
        }
        catch { }

        return result;
    }

    private static string TryResolveDialogueName(Il2CppSystem.Collections.Generic.Dictionary<string, FlowNodeData> allNodes, string parentId)
    {
        try
        {
            string cur = parentId;
            for (int i = 0; i < 6 && !string.IsNullOrEmpty(cur); i++)
            {
                if (!allNodes.ContainsKey(cur)) break;
                var n = allNodes[cur];
                if (n == null) break;
                var dlg = n.TryCast<FlowDialogueData>();
                if (dlg != null && !string.IsNullOrEmpty(dlg.DisplayName)) return dlg.DisplayName;
                cur = n.Parent;
            }
        }
        catch { }
        return "";
    }
}
