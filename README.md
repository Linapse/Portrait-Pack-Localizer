# Portrait Pack Localizer

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Game: Pathfinder Kingmaker](https://img.shields.io/badge/Game-Pathfinder%20Kingmaker-informational)](https://www.nexusmods.com/pathfinderkingmaker)
[![Mod Manager: Unity Mod Manager](https://img.shields.io/badge/Mod%20Manager-Unity%20Mod%20Manager-orange)](https://www.nexusmods.com/site/mods/21)
[![Version: 1.0.0](https://img.shields.io/badge/Version-1.0.0-blue)](../../releases)

> Use **ANY English portrait pack** made for
> [Custom Companion and NPC Portraits](https://www.nexusmods.com/pathfinderkingmaker/mods/100)
> on **ANY game language** — with one button.
> An add-on for Unity Mod Manager for **Pathfinder: Kingmaker** (Definitive Edition).

📦 **Nexus Mods:** [Portrait Pack Localizer](https://www.nexusmods.com/pathfinderkingmaker/mods/473)

## 🐛 The Problem
Portrait packs use **English folder names**, but Custom Companion and NPC Portraits
creates folders named **in your game language** — so on a Russian, French, German,
Japanese or Chinese game the portraits never show up. Without this mod, you'd rename
hundreds of folders by hand.

## ✅ The Solution
**One button** copies every portrait from the English folders into the folders your
language uses, creating them if needed. Folder names come from the game's own
translation, so they always match — no manual renaming. **Nothing is deleted.**

The mod UI follows your game language (9 languages). Tested on Russian and French.

## 📋 Requirements
- [Unity Mod Manager](https://www.nexusmods.com/site/mods/21)
- [Custom Companion and NPC Portraits](https://www.nexusmods.com/pathfinderkingmaker/mods/100)
  (mod 100, with the Additions file)
- Any English portrait pack made for its folder structure — folder names must match
  the characters' English in-game names

⚠️ Portraits are **not included** and not distributed. This is not a universal
localizer — the mod 100 structure is required.

## 📥 Installation
1. Download the zip from **[Releases](../../releases)** — it contains the
   `PortraitPackLocalizer` folder (`Info.json` + `PortraitPackLocalizer.dll`).
2. Drag the zip into **Unity Mod Manager**, or extract it into the game's `Mods`
   folder. Default Steam location:
```text
C:\Program Files (x86)\Steam\steamapps\common\Pathfinder Kingmaker\Mods
```
   Game elsewhere? Steam → right-click the game → **Manage** → **Browse local files**.
   Vortex works too.

## 🎮 Usage
1. Extract your pack so the character folders lie **directly** in:
```text
%userprofile%\AppData\LocalLow\Owlcat Games\Pathfinder Kingmaker\Portraits - All Additions (NPC)
%userprofile%\AppData\LocalLow\Owlcat Games\Pathfinder Kingmaker\Portraits (companions)
```
   💡 Paste the path into the Explorer address bar — `%userprofile%` opens the right
   folder on any PC.
2. Launch the game, press `Ctrl+F10`.
3. *(Recommended)* Base mod → **Create all NPC portrait dirs**.
4. In Portrait Pack Localizer tick **overwrite** → press the **localize** button.
5. Base mod → **Reload Portraits**. Done — portraits are in your language.

🔧 Missing portrait? Run **Create all NPC portrait dirs** and press the button again.
Folders shown as "no match" (custom or variant folders) are skipped — that's normal.

## 🔨 Build from source
Run `build.bat` — it finds the game automatically and compiles against the game's
own DLLs. No NuGet, no extra downloads.

## 📄 License
This mod is distributed under the **[GNU GPL-3.0 License](https://www.gnu.org/licenses/gpl-3.0.en.html)**.

🤖 **AI disclosure:** this mod was developed with the help of an AI assistant (Qwen4-Max).
