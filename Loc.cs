using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace PortraitPackLocalizer
{
    public static class Loc
    {
        private static readonly Dictionary<string, Dictionary<string, string>> Cache =
            new Dictionary<string, Dictionary<string, string>>();

        public static Dictionary<string, string> Load(string path)
        {
            Dictionary<string, string> cached;
            if (Cache.TryGetValue(path, out cached)) return cached;
            var dict = new Dictionary<string, string>(StringComparer.Ordinal);
            try
            {
                var text = File.ReadAllText(path);
                var root = JToken.Parse(text);
                var node = root;
                var ro = root as JObject;
                if (ro != null)
                    foreach (var p in ro.Properties())
                        if (p.Name.Equals("strings", StringComparison.OrdinalIgnoreCase)) { node = p.Value; break; }
                var arr = node as JArray;
                var mo = node as JObject;
                if (arr != null)
                {
                    foreach (var it in arr)
                    {
                        var o = it as JObject;
                        if (o == null) continue;
                        var k = Str(o, "Key");
                        var v = Str(o, "Value") ?? Str(o, "Text");
                        if (k != null && v != null) dict[k] = v;
                    }
                }
                else if (mo != null)
                {
                    foreach (var p in mo.Properties())
                    {
                        if (p.Name.StartsWith("$")) continue;
                        if (p.Value.Type == JTokenType.String) dict[p.Name] = (string)p.Value;
                        else
                        {
                            var vo = p.Value as JObject;
                            if (vo == null) continue;
                            var v = Str(vo, "Text") ?? Str(vo, "Value");
                            if (v != null) dict[p.Name] = v;
                        }
                    }
                }
                Main.Log("Локализация " + Path.GetFileName(path) + ": " + dict.Count + " строк, формат: " +
                         (arr != null ? "массив" : mo != null ? "словарь" : node.GetType().Name));
                if (dict.Count == 0)
                    Main.Log("Начало файла: " + text.Substring(0, Math.Min(300, text.Length)));
            }
            catch (Exception e) { Main.Log("Ошибка чтения " + path + ": " + e.Message); }
            Cache[path] = dict;
            return dict;
        }

        private static string Str(JObject o, string name)
        {
            foreach (var p in o.Properties())
                if (p.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && p.Value.Type == JTokenType.String)
                    return (string)p.Value;
            return null;
        }

        public static string Norm(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = Regex.Replace(s, @"\{[^}]*\}", "");
            s = Regex.Replace(s, "<[^>]*>", "");
            var sb = new StringBuilder(s.Length);
            foreach (var c in s) if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
            return sb.ToString();
        }

        public static string Clean(string s)
        {
            s = Regex.Replace(s ?? "", @"\{[^}]*\}", "");
            s = Regex.Replace(s, "<[^>]*>", "");
            foreach (var c in Path.GetInvalidFileNameChars()) s = s.Replace(c.ToString(), "");
            return Regex.Replace(s, @"\s+", " ").Trim();
        }

        public static string DetectLocale(string locDir, string data, Dictionary<string, string> en)
        {
            try
            {
                var t = Type.GetType("Kingmaker.Localization.LocalizationManager, Assembly-CSharp");
                if (t != null)
                    foreach (var name in new[] { "CurrentLocale", "CurrentLanguage", "Locale", "Language" })
                    {
                        var flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
                        var p = t.GetProperty(name, flags);
                        var f = p == null ? t.GetField(name, flags) : null;
                        var val = p != null ? p.GetValue(null) : f != null ? f.GetValue(null) : null;
                        if (val == null) continue;
                        var loc = MapName(val.ToString());
                        if (loc != null && File.Exists(Path.Combine(locDir, loc + ".json")))
                        { Main.Log("Язык из игры: " + loc); return loc; }
                    }
            }
            catch (Exception e) { Main.Log("Reflection locale: " + e.Message); }
            var enSet = new HashSet<string>(en.Values.Select(Norm));
            var dirNames = new List<string>();
            foreach (var root in Directory.GetDirectories(data, "Portraits*"))
                foreach (var d in Directory.GetDirectories(root))
                {
                    var n = Norm(Path.GetFileName(d));
                    if (!enSet.Contains(n)) dirNames.Add(n);
                }
            string best = null; var bestScore = 0;
            foreach (var f in Directory.GetFiles(locDir, "*.json"))
            {
                var loc = Path.GetFileNameWithoutExtension(f);
                if (loc == "enGB" || !Regex.IsMatch(loc, "^[a-z]{2}[A-Z]{2}$")) continue;
                var set = new HashSet<string>(Load(f).Values.Select(Norm));
                var score = dirNames.Count(n => set.Contains(n));
                if (score > bestScore) { bestScore = score; best = loc; }
            }
            if (best != null && bestScore >= 3) { Main.Log("Язык по папкам: " + best + " (совпадений " + bestScore + ")"); return best; }
            return "enGB";
        }

        private static string MapName(string s)
        {
            if (Regex.IsMatch(s, "^[a-z]{2}[A-Z]{2}$")) return s;
            switch (s.ToLowerInvariant())
            {
                case "russian": return "ruRU";
                case "german": return "deDE";
                case "french": return "frFR";
                case "english": return "enGB";
                case "simplifiedchinese": case "chinese": return "zhCN";
                case "traditionalchinese": return "zhTW";
                default: return null;
            }
        }
    }
}