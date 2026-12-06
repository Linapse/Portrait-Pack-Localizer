# Portrait Pack Localizer

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Game: Pathfinder Kingmaker](https://img.shields.io/badge/Game-Pathfinder%20Kingmaker-informational)](https://www.nexusmods.com/pathfinderkingmaker)
[![Mod Manager: Unity Mod Manager](https://img.shields.io/badge/Mod%20Manager-Unity%20Mod%20Manager-orange)](https://www.nexusmods.com/site/mods/21)
[![Version: 1.0.0](https://img.shields.io/badge/Version-1.0.0-blue)](../../releases)

> Use **ANY English portrait pack** made for
> [Custom Companion and NPC Portraits](https://www.nexusmods.com/pathfinderkingmaker/mods/100)
> on **ANY game language** — with one button.
> An add-on mod for Unity Mod Manager for **Pathfinder: Kingmaker**
> (Owlcat Games, Definitive Edition).

📦 Nexus Mods page: `[Portrait Pack Localizer](https://www.nexusmods.com/pathfinderkingmaker/mods/473)`

## 🐛 The Problem
Portrait packs use **English folder names**, but Custom Companion and NPC Portraits
creates folders named **in your game language** — so on a Russian, French, German
or Chinese game the portraits never show up. You would have to rename hundreds of
folders by hand.

## ✅ The Solution
This add-on fixes it with **one button**: it copies every portrait from the English
folders into the folders your language uses, creating them if needed. The folder
names come from the game's own translation, so they always match — no manual renaming.

Works with any pack or single portrait mod made for Custom Companion and NPC Portraits,
on any game language. **Nothing is deleted** — the English folders stay in place.

## ⭐ Features
- One button in the UMM window (`Ctrl+F10`).
- Game language detected automatically; manual selection available.
- Mod UI in the game language: EN, RU, FR, DE, zhCN, zhTW.
- Handles both folders: `Portraits` (companions) and `Portraits - All Additions` (NPCs).
- Creates missing folders; optional overwrite of existing images.
- Report + log files; manual overrides for rare unmatched folders.
- Tested on Russian and French — works.

## 🧩 Which Packs Work
Any pack or single portrait mod built for the **mod 100 folder structure**:
```text
%userprofile%\AppData\LocalLow\Owlcat Games\Pathfinder Kingmaker\Portraits - All Additions
→ NPCs; folders named after the characters in English

%userprofile%\AppData\LocalLow\Owlcat Games\Pathfinder Kingmaker\Portraits
→ companions; folders named "CompanionCustomPortrait - Name"
```
**Criterion:** the folder name must match the character's in-game name (in English).
Folders with arbitrary names (your own custom portraits) are not touched — they land
in the "no match" report, and that is normal.

⚠️ This is **not** a universal localizer for any portraits — the mod 100 structure
is required.

## 📋 Requirements
- [Unity Mod Manager](https://www.nexusmods.com/site/mods/21)
- [Custom Companion and NPC Portraits](https://www.nexusmods.com/pathfinderkingmaker/mods/100)
  (mod 100)
- Any portrait pack with English folder names built for this structure

⚠️ **Portraits are NOT included in this mod and are NOT distributed with it.**

## 📥 Installation
1. Download the latest zip from the **[Releases](../../releases)** page.
   It contains the `PortraitPackLocalizer` folder with two files:
   `Info.json` + `PortraitPackLocalizer.dll`.
2. Drag the zip into **Unity Mod Manager** — or extract it into the game's `Mods`
   folder. Default Steam location:
```text
C:\Program Files (x86)\Steam\steamapps\common\Pathfinder Kingmaker\Mods
```
   Game installed elsewhere? Right-click it in Steam → **Manage** →
   **Browse local files** — the `Mods` folder is inside the game folder that opens.
   Works via **Vortex** as well.

## 🎮 Usage
1. Extract your portrait pack so the character folders lie **directly** in:
```text
%userprofile%\AppData\LocalLow\Owlcat Games\Pathfinder Kingmaker\Portraits - All Additions   (NPCs)
%userprofile%\AppData\LocalLow\Owlcat Games\Pathfinder Kingmaker\Portraits                   (companions)
```
   💡 Copy the path, paste it into the Windows Explorer address bar and hit `Enter` —
   `%userprofile%` opens the correct folder on any computer.
2. Launch the game and press `Ctrl+F10`.
3. *(Recommended)* In the base mod, click **Create all NPC portrait dirs** —
   a safety net for a 100% name match.
4. In **Portrait Pack Localizer**, tick the **overwrite** checkbox → press the
   **localize** button.
5. In the base mod, click **Reload Portraits**. Talk to an NPC — the portraits are
   now in your game language.

🔧 Missing portrait? Click **Create all NPC portrait dirs** in the base mod and
press the localize button again. Folders listed as "no match" (special variants,
custom folders) are skipped — that's normal.

## 📄 Reports & Manual Overrides
After a run, the mod shows a report in its window and writes
`PortraitPackLocalizer_report.txt`; details go into `PortraitPackLocalizer_log.txt`.

For rare folders that did not match automatically, use
`PortraitPackLocalizer_overrides.json` with manual mappings:
```json
{
  "English Name": "Folder name"
}
```

## 🙏 Credits
- **[Custom Companion and NPC Portraits](https://www.nexusmods.com/pathfinderkingmaker/mods/100)**
  by **edvin76** and **Akintos47** — the base mod this add-on works with.
- **The authors of the portrait packs** — for the packs this mod localizes.
- **Александр (Alexandr)** — Portrait Pack Localizer.

Independent add-on, not a fork: no code or assets from the base mod are used
(the base mod has been inactive since July 2026).

🤖 **AI disclosure:** the code of this mod was written by an AI assistant
(`AI_MODEL_NAME`). No AI-generated images are included — the mod ships no portraits.

## 📄 License
Released under the **[MIT License](https://opensource.org/licenses/MIT)**.
