using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json.Linq;

namespace PortraitPackLocalizer
{
    public static class Localizer
    {
        private static readonly string[] FileNames = { "Small.png", "Medium.png", "Fulllength.png" };
        private static readonly string[] Prefixes = { "CompanionCustomPortrait - ", "CustomCompanionPortrait - " };

        private static string StripPrefix(string name, out string prefix)
        {
            foreach (var p in Prefixes)
                if (name.StartsWith(p, StringComparison.OrdinalIgnoreCase))
                {
                    prefix = name.Substring(0, p.Length);
                    return name.Substring(p.Length);
                }
            prefix = null;
            return name;
        }

        private static bool HasImages(string dir)
        {
            foreach (var f in FileNames) if (File.Exists(Path.Combine(dir, f))) return true;
            return false;
        }

        private static Dictionary<string, string> LoadOverrides(string data)
        {
            var res = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var path = Path.Combine(data, "PortraitPackLocalizer_overrides.json");
            if (!File.Exists(path)) return res;
            try
            {
                var o = JObject.Parse(File.ReadAllText(path));
                foreach (var p in o.Properties())
                    if (p.Value.Type == JTokenType.String) res[p.Name] = (string)p.Value;
            }
            catch (Exception e) { Main.Log("Overrides: " + e.Message); }
            return res;
        }

        public static string Run(string data, Dictionary<string, string> en,
            Dictionary<string, string> cur, string locale, bool overwrite)
        {
            var map = new Dictionary<string, HashSet<string>>();
            foreach (var kv in en)
            {
                string t;
                if (!cur.TryGetValue(kv.Key, out t) || string.IsNullOrWhiteSpace(t)) continue;
                var k = Loc.Norm(kv.Value);
                if (k.Length == 0) continue;
                HashSet<string> set;
                if (!map.TryGetValue(k, out set)) map[k] = set = new HashSet<string>();
                set.Add(t.Trim());
            }
            var targetNorms = new HashSet<string>();
            foreach (var v in cur.Values) { var n = Loc.Norm(v); if (n.Length > 0) targetNorms.Add(n); }
            var overrides = LoadOverrides(data);

            var sb = new StringBuilder();
            sb.AppendLine(string.Format(Ui.Get(locale, "rLang"), locale));
            int totalFiles = 0, totalFolders = 0, totalSkipped = 0, totalCreated = 0;
            foreach (var root in Directory.GetDirectories(data, "Portraits*"))
            {
                var dirs = Directory.GetDirectories(root);
                var byNorm = new Dictionary<string, string>();
                foreach (var d in dirs)
                {
                    var n = Loc.Norm(Path.GetFileName(d));
                    if (!byNorm.ContainsKey(n)) byNorm[n] = d;
                }
                int files = 0, folders = 0, skipped = 0;
                var created = new List<string>();
                var unmatched = new List<string>();
                foreach (var src in dirs)
                {
                    var name = Path.GetFileName(src);
                    if (!HasImages(src)) continue;
                    string prefix;
                    var bare = StripPrefix(name, out prefix);
                    var key = Loc.Norm(bare);
                    IEnumerable<string> targets;
                    string ov;
                    if (overrides.TryGetValue(name, out ov)) { targets = new[] { ov }; prefix = null; }
                    else
                    {
                        HashSet<string> set;
                        if (map.TryGetValue(key, out set)) targets = set;
                        else { if (!targetNorms.Contains(key)) unmatched.Add(name); continue; }
                    }
                    var touched = false;
                    foreach (var t in targets)
                    {
                        var targetName = prefix != null ? prefix + t : t;
                        var tn = Loc.Norm(targetName);
                        if (tn.Length == 0) continue;
                        string dest;
                        if (!byNorm.TryGetValue(tn, out dest))
                        {
                            dest = Path.Combine(root, Loc.Clean(targetName));
                            try { Directory.CreateDirectory(dest); byNorm[tn] = dest; created.Add(Path.GetFileName(dest)); }
                            catch (Exception e) { Main.Log("Create dir " + dest + ": " + e.Message); continue; }
                        }
                        if (string.Equals(Path.GetFullPath(dest).TrimEnd('\\'),
                                Path.GetFullPath(src).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) continue;
                        foreach (var f in FileNames)
                        {
                            var s = Path.Combine(src, f);
                            if (!File.Exists(s)) continue;
                            var dst = Path.Combine(dest, f);
                            if (File.Exists(dst) && !overwrite) { skipped++; continue; }
                            try { File.Copy(s, dst, true); files++; touched = true; }
                            catch (Exception e) { Main.Log("Copy " + s + " -> " + dst + ": " + e.Message); }
                        }
                    }
                    if (touched) folders++;
                }
                sb.AppendLine();
                sb.AppendLine(root);
                sb.AppendLine(string.Format(Ui.Get(locale, "rCopied"), files, folders, skipped));
                if (created.Count > 0) sb.AppendLine(Ui.Get(locale, "rCreated") + string.Join(", ", created.ToArray()));
                if (unmatched.Count > 0) sb.AppendLine(Ui.Get(locale, "rUnmatched") + string.Join(", ", unmatched.ToArray()));
                totalFiles += files; totalFolders += folders; totalSkipped += skipped; totalCreated += created.Count;
            }
            sb.AppendLine();
            sb.AppendLine(string.Format(Ui.Get(locale, "rTotal"), totalFiles, totalFolders, totalSkipped, totalCreated));
            if (totalCreated > 0) sb.AppendLine(Ui.Get(locale, "rHint"));
            sb.AppendLine(Ui.Get(locale, "rOverrides"));
            return sb.ToString();
        }
    }
}