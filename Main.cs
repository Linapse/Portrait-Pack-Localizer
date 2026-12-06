using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityModManagerNet;

namespace PortraitPackLocalizer
{
    public static class Main
    {
        public static UnityModManager.ModEntry.ModLogger Logger;
        private static string _status;
        private static string _report = "";
        private static Vector2 _scroll;
        private static int _lang;
        private static string[] _langs = { "auto" };
        private static bool _overwrite;
        private static string _gameLocale;

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            Logger = modEntry.Logger;
            modEntry.OnGUI = OnGUI;
            try
            {
                var list = new List<string> { "auto" };
                foreach (var f in Directory.GetFiles(LocDir(), "*.json"))
                {
                    var n = Path.GetFileNameWithoutExtension(f);
                    if (Regex.IsMatch(n, "^[a-z]{2}[A-Z]{2}$")) list.Add(n);
                }
                _langs = list.ToArray();
            }
            catch (Exception e) { Log("Init error: " + e); }
            return true;
        }

        private static string LocDir()
        {
            return Path.Combine(Application.dataPath, "StreamingAssets", "Localization");
        }

        public static void Log(string s)
        {
            try { if (Logger != null) Logger.Log(s); } catch { }
            try
            {
                File.AppendAllText(Path.Combine(Application.persistentDataPath, "PortraitPackLocalizer_log.txt"),
                    DateTime.Now.ToString("HH:mm:ss ") + s + Environment.NewLine);
            }
            catch { }
        }

        private static string GameLocale()
        {
            if (_gameLocale != null) return _gameLocale;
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
                        var s = val.ToString();
                        if (Regex.IsMatch(s, "^[a-z]{2}[A-Z]{2}$")) { _gameLocale = s; return s; }
                        switch (s.ToLowerInvariant())
                        {
                            case "russian": _gameLocale = "ruRU"; return _gameLocale;
                            case "german": _gameLocale = "deDE"; return _gameLocale;
                            case "french": _gameLocale = "frFR"; return _gameLocale;
                            case "english": _gameLocale = "enGB"; return _gameLocale;
                            case "simplifiedchinese": case "chinese": _gameLocale = "zhCN"; return _gameLocale;
                            case "traditionalchinese": _gameLocale = "zhTW"; return _gameLocale;
                        }
                    }
            }
            catch { }
            return "enGB";
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            var ui = GameLocale();
            if (_status == null) _status = Ui.Get(ui, "init");
            GUILayout.Label(Ui.Get(ui, "title"));
            GUILayout.BeginHorizontal();
            GUILayout.Label(Ui.Get(ui, "lang"), GUILayout.Width(70));
            var display = (string[])_langs.Clone();
            display[0] = Ui.Get(ui, "auto");
            _lang = GUILayout.Toolbar(_lang, display);
            GUILayout.EndHorizontal();
            _overwrite = GUILayout.Toggle(_overwrite, Ui.Get(ui, "overwrite"));
            if (GUILayout.Button(Ui.Get(ui, "button"), GUILayout.Width(260)))
            {
                try { Run(ui); }
                catch (Exception e) { _status = Ui.Get(ui, "error") + e.Message; Log(e.ToString()); }
            }
            GUILayout.Label(_status);
            _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.Height(220));
            GUILayout.Label(_report);
            GUILayout.EndScrollView();
        }

        private static void Run(string ui)
        {
            var data = Application.persistentDataPath;
            var locDir = LocDir();
            var en = Loc.Load(Path.Combine(locDir, "enGB.json"));
            if (en.Count == 0) { _status = Ui.Get(ui, "errEn"); return; }
            var locale = _lang > 0 ? _langs[_lang] : Loc.DetectLocale(locDir, data, en);
            if (locale == "enGB") { _status = Ui.Get(ui, "errPick"); return; }
            var cur = Loc.Load(Path.Combine(locDir, locale + ".json"));
            if (cur.Count == 0) { _status = string.Format(Ui.Get(ui, "errLocale"), locale); return; }
            _report = Localizer.Run(data, en, cur, locale, _overwrite);
            try { File.WriteAllText(Path.Combine(data, "PortraitPackLocalizer_report.txt"), _report); } catch { }
            _status = string.Format(Ui.Get(ui, "done"), locale);
        }
    }

    public static class Ui
    {
        private static readonly string[] Locales = { "enGB", "ruRU", "frFR", "deDE", "zhCN", "zhTW" };
        private static readonly Dictionary<string, string[]> T = new Dictionary<string, string[]>();
        private static void Add(string key, params string[] vals) { T[key] = vals; }

        static Ui()
        {
            Add("title",
                "Copy English portrait folders into your game language",
                "Перенос английских папок портретов на язык игры",
                "Copier les dossiers de portraits anglais vers la langue du jeu",
                "Englische Porträt-Ordner in die Spielsprache übertragen",
                "将英文肖像文件夹转换为游戏语言",
                "將英文肖像資料夾轉換為遊戲語言");
            Add("lang", "Language:", "Язык:", "Langue :", "Sprache:", "语言：", "語言：");
            Add("auto", "auto", "авто", "auto", "auto", "自动", "自動");
            Add("overwrite",
                " Overwrite existing images",
                " Перезаписывать уже существующие картинки",
                " Écraser les images existantes",
                " Vorhandene Bilder überschreiben",
                " 覆盖已有图片",
                " 覆寫現有圖片");
            Add("button",
                "Localize portrait packs",
                "Локализовать паки портретов",
                "Localiser les packs de portraits",
                "Porträt-Packs lokalisieren",
                "本地化肖像包",
                "本地化肖像包");
            Add("init",
                "Recommended: press 'Create all NPC portrait dirs' in the base mod first, then press the button below.",
                "Рекомендуется: сначала нажми «Create all NPC portrait dirs» в оригинальном моде, потом кнопку ниже.",
                "Recommandé : appuyez d'abord sur « Create all NPC portrait dirs » dans le mod d'origine, puis sur le bouton ci-dessous.",
                "Empfohlen: Drücke zuerst 'Create all NPC portrait dirs' im Original-Mod, dann den Button unten.",
                "建议：先在原模组中点击「Create all NPC portrait dirs」，再点击下方按钮。",
                "建議：先在原模組中點擊「Create all NPC portrait dirs」，再點擊下方按鈕。");
            Add("errEn",
                "Failed to read enGB.json. See PortraitPackLocalizer_log.txt.",
                "Не прочитан enGB.json. Смотри PortraitPackLocalizer_log.txt.",
                "Impossible de lire enGB.json. Voir PortraitPackLocalizer_log.txt.",
                "enGB.json konnte nicht gelesen werden. Siehe PortraitPackLocalizer_log.txt.",
                "无法读取 enGB.json。请查看 PortraitPackLocalizer_log.txt。",
                "無法讀取 enGB.json。請查看 PortraitPackLocalizer_log.txt。");
            Add("errPick",
                "Language not detected or English. Pick a language above.",
                "Язык не определён или английский. Выбери язык кнопками выше.",
                "Langue non détectée ou anglais. Choisissez une langue ci-dessus.",
                "Sprache nicht erkannt oder Englisch. Wähle oben eine Sprache.",
                "未检测到语言或为英语。请在上方选择语言。",
                "未偵測到語言或為英語。請在上方選擇語言。");
            Add("errLocale",
                "Failed to read {0}.json. See PortraitPackLocalizer_log.txt.",
                "Не прочитан {0}.json. Смотри PortraitPackLocalizer_log.txt.",
                "Impossible de lire {0}.json. Voir PortraitPackLocalizer_log.txt.",
                "{0}.json konnte nicht gelesen werden. Siehe PortraitPackLocalizer_log.txt.",
                "无法读取 {0}.json。请查看 PortraitPackLocalizer_log.txt。",
                "無法讀取 {0}.json。請查看 PortraitPackLocalizer_log.txt。");
            Add("done",
                "Done. Language: {0}. Report below and in PortraitPackLocalizer_report.txt",
                "Готово. Язык: {0}. Отчёт ниже и в PortraitPackLocalizer_report.txt",
                "Terminé. Langue : {0}. Rapport ci-dessous et dans PortraitPackLocalizer_report.txt",
                "Fertig. Sprache: {0}. Bericht unten und in PortraitPackLocalizer_report.txt",
                "完成。语言：{0}。报告见下方及 PortraitPackLocalizer_report.txt",
                "完成。語言：{0}。報告見下方及 PortraitPackLocalizer_report.txt");
            Add("error", "Error: ", "Ошибка: ", "Erreur : ", "Fehler: ", "错误：", "錯誤：");
            Add("rLang", "Language: {0}", "Язык: {0}", "Langue : {0}", "Sprache: {0}", "语言：{0}", "語言：{0}");
            Add("rCopied",
                "  files copied: {0} (folders: {1}), skipped existing: {2}",
                "  скопировано файлов: {0} (папок: {1}), пропущено существующих: {2}",
                "  fichiers copiés : {0} (dossiers : {1}), existants ignorés : {2}",
                "  Dateien kopiert: {0} (Ordner: {1}), vorhandene übersprungen: {2}",
                "  已复制文件：{0}（文件夹：{1}），跳过已有：{2}",
                "  已複製檔案：{0}（資料夾：{1}），跳過現有：{2}");
            Add("rCreated",
                "  folders created: ", "  создано папок: ", "  dossiers créés : ",
                "  Ordner erstellt: ", "  新建文件夹：", "  新建資料夾：");
            Add("rUnmatched",
                "  no match (custom/non-game names): ",
                "  без соответствия (кастомные/неигровые имена): ",
                "  sans correspondance (noms personnalisés/hors jeu) : ",
                "  keine Zuordnung (eigene/Nicht-Spiel-Namen): ",
                "  无匹配（自定义/非游戏名称）：",
                "  無相符（自訂/非遊戲名稱）：");
            Add("rTotal",
                "TOTAL: files {0}, folders {1}, skipped {2}, created {3}",
                "ИТОГО: файлов {0}, папок {1}, пропущено {2}, создано {3}",
                "TOTAL : fichiers {0}, dossiers {1}, ignorés {2}, créés {3}",
                "GESAMT: Dateien {0}, Ordner {1}, übersprungen {2}, erstellt {3}",
                "总计：文件 {0}，文件夹 {1}，跳过 {2}，新建 {3}",
                "總計：檔案 {0}，資料夾 {1}，跳過 {2}，新建 {3}");
            Add("rHint",
                "If new folders are not picked up: press 'Create all NPC portrait dirs' in the base mod and run again.",
                "Если новые папки не подхватились: нажми «Create all NPC portrait dirs» в оригинальном моде и повтори.",
                "Si les nouveaux dossiers ne sont pas reconnus : appuyez sur « Create all NPC portrait dirs » dans le mod d'origine et relancez.",
                "Falls neue Ordner nicht erkannt werden: 'Create all NPC portrait dirs' im Original-Mod drücken und erneut ausführen.",
                "若新文件夹未生效：请在原模组中点击「Create all NPC portrait dirs」后重试。",
                "若新資料夾未生效：請在原模組中點擊「Create all NPC portrait dirs」後重試。");
            Add("rOverrides",
                "Manual mapping: PortraitPackLocalizer_overrides.json, format \"English Name\": \"Folder name\".",
                "Ручные соответствия: PortraitPackLocalizer_overrides.json, формат \"English Name\": \"Имя папки\".",
                "Correspondances manuelles : PortraitPackLocalizer_overrides.json, format \"English Name\": \"Nom du dossier\".",
                "Manuelle Zuordnung: PortraitPackLocalizer_overrides.json, Format \"English Name\": \"Ordnername\".",
                "手动映射：PortraitPackLocalizer_overrides.json，格式 \"English Name\": \"文件夹名\"。",
                "手動對應：PortraitPackLocalizer_overrides.json，格式 \"English Name\": \"資料夾名\"。");
        }

        public static string Get(string locale, string key)
        {
            string[] vals;
            if (!T.TryGetValue(key, out vals)) return key;
            var i = Array.IndexOf(Locales, locale);
            if (i < 0 || i >= vals.Length || string.IsNullOrEmpty(vals[i])) i = 0;
            return vals[i];
        }
    }
}