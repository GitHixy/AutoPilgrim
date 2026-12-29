<p align="center">
  <img src="icon.png" alt="AutoPilgrim" width="128" height="128">
</p>

# AutoPilgrim

**Press Start. Walk Pilgrim's Traverse alone, floor 1 to 100.**

A [Dalamud](https://github.com/goatcorp/Dalamud) plugin for Final Fantasy XIV that plays Pilgrim's Traverse solo, start to finish: it travels to Il Mheg, works through Vanthau's menus and save slots, explores every floor, fights every boss, uses pomanders and incense and comes back for the next set, up to the last boss on floor 99 and the way out on 100.

It shares its core with [AutoPalace](https://github.com/GitHixy/AutoPalace) (Palace of the Dead), [AutoOrthos](https://github.com/GitHixy/AutoOrthos) (Eureka Orthos) and [AutoHeaven](https://github.com/GitHixy/AutoHeaven) (Heaven-on-High) through [DeepDungeonCore](https://github.com/GitHixy/DeepDungeonCore): walking, traps, fights, learning and maps improve for all of them. This repository holds what is Pilgrim's Traverse's own: its places and objects, its pomander and incense rules, its bosses and its release notes.

[![Website](https://img.shields.io/badge/Website-githixypluginffxiv.vercel.app-D6B068?logo=googlechrome&logoColor=white)](https://githixypluginffxiv.vercel.app)
[![Patreon](https://img.shields.io/badge/Patreon-Support%20me-FF424D?logo=patreon&logoColor=white)](https://www.patreon.com/GitHixy)
[![Discord](https://img.shields.io/badge/Discord-Join-5865F2?logo=discord&logoColor=white)](https://discord.gg/9kjUjWDBkJ)

[![License](https://img.shields.io/badge/license-GPL--3.0-blue)](LICENSE)
![Dalamud API](https://img.shields.io/badge/Dalamud%20API-15-6FB8E0)

> [!IMPORTANT]
> **AutoPilgrim plays the game for you.** That's against the game's terms of service, which is why it lives only in a custom repository and will never be on the official one. Use it at your own risk.

---

## What it needs

| Plugin | Why |
| --- | --- |
| **BossMod (VBM)** | Fights, dodges and explores each floor, with its Deep Dungeon AI and a module for each of the ten bosses. |
| **Mapping the Realm** (2.0 or later) | Walks to Vanthau, Tyr Marn and Ose Wyd in Il Mheg, around boss arenas, and every route AutoPilgrim plans on the floors. It takes the place of vnavmesh: turn that one off. If you only have vnavmesh, that still works. Repository: `https://love.puni.sh/ment.json` |
| **Palantir** | Known trap locations, so VBM and the bot's own walks steer around them. A map made by the players themselves fills in what it doesn't have. |

Pilgrim's Traverse needs the quests that start with *Pilgrimage of Light* in the Crystarium (level 91).

**Pilgrim's Potions** are bought automatically from Ose Wyd next to Vanthau, twenty for one Illumed Aetherpool Glass, when they run low.

## Pomanders and incense

- **Witching** for every new pack of three or more, and as an emergency.
- **Steel**, **Strength** and **Haste** before every boss; from floor 71 a spare Steel and Strength for the fights, and Haste with two or more monsters on you, or for the kills when the set runs late.
- **Purification** when a trap has taken your skills away, and before the boss of floor 80, whose bleed it blocks.
- **Devotion** turns the next floor into one-hit kills: from floor 91, with three in the bag, or when the set runs late. Never where its votive can't come (the ninth floor of a set, or past 97).
- **Raising**: a spare one kept armed, the last one from floor 61, any of them when a fight is being lost. They stop dropping after 79.
- **Sight** and **Safety** from floor 31, every floor from 61.
- **Serenity** against bad enchantments and no-items floors; **Purity** against pox; **Flight** from floor 31; **Affluence**, **Fortune** and **Intuition** on ordinary floors.
- **Incense**: *Barkbalm* for the bosses from 30; on a title run the last one is kept for floor 99 from floor 61 on. *Poisonfruit* and *Mazeroot* for the boss of floor 10 when there is no Barkbalm, a fight being lost, floors 95-98, and, with all three slots full, when a silver coffer holds another one.
- **Votive candelabras** are lit on the way, and the mudball and the bomb they turn you into are played for you.

## Cinematic camera

Pick a key in Settings, *BossMod and feedback*, and press it during a run to watch the bot as a film: the camera cuts from shot to shot, the interface goes away, and what stays is the numbers of the fight, your HP and the target's, and a panel with what the bot is doing. Press it again to go back; it also ends with the run. With the same key in more than one of the plugins, only the one playing answers. Only the picture changes; the bot plays on as it would. [HitSpark](https://github.com/GitHixy/HitSpark)'s numbers stay visible too, from its version 0.10.1.

## Anonymous stats

By default the plugin sends each floor it plays to the plugin site (job, floor, time, lowest HP, kills, deaths and their cause, pomanders, aetherpool, how many trap spots Palantir knows, and which of a fixed list of plugins that could get in the way are loaded, no others), and says when a run is going. With each floor goes a recording of its fights, about 6 KB: where you and the monsters stood, what was cast, HP, the effects on you, the hits you took, the skills and items you used, what you held and what the plugin chose to do. The recordings also train EchoAI, the plugin's own model: it runs on your PC and watches every fight for danger. When it warns, a tank's short defensive and a spare instant potion go in sooner. It also follows the monsters that walk about, and moves a fight off the path of one that is coming; it'll be trusted with more once it has learned enough. No other player is ever in it. A random id tells installations apart. Your character name, world and chat are never sent. Turn it all off in Settings with "Share anonymous stats", or only the recordings with "Share fight recordings". "Report a bug" sends what you write there, with the plugin's log if you leave it on, only when you press Send.

## Building

```
git clone --recursive https://github.com/GitHixy/AutoPilgrim
dotnet build -c Release
```

The core comes from the `core/` submodule; with a `DeepDungeonCore` folder next to this one, that copy is used instead.

## License

GPL-3.0. Monster data from [NecroLens](https://github.com/Jukkales/NecroLens) (MIT, see `data/NECROLENS-LICENSE.txt`). [EchoAI](https://github.com/GitHixy/EchoAI), the trained model shipped inside the releases, is GPL-3.0 too.
