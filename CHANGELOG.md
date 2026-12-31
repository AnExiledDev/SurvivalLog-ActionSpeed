# Changelog

## 0.10.8

- Now in Spanish too. This is a machine translation. For Spanish you need Exiled's Toolkit 0.53.1 or later.

## 0.10.7

- Made for Survival Log 1.2.24806.
- The Korean, Japanese, Russian and French translations now come with this mod. Before, they came with Exiled's Toolkit. Get Exiled's Toolkit 0.47.0 or later with this version.

## 0.10.6

- Made for Survival Log 1.2.24330.
- If you raised the Repairs speed in an older version, defensive devices keep that speed when you update. `Defenses` in `[Defense]` is set to match it once.

## 0.10.5

- Made for Survival Log 1.2.24330.
- Pull-ups, monkey bars, foosball and the other actions added in 1.2 now follow the right speed setting.
- Resting on the sofa or recliner now follows the Nap speed, since the game made it a short nap.
- A pet's own naps and meals no longer follow your Nap and Meals speeds.
- Defensive devices have their own speed now, `Defenses` in `[Defense]`, for loading ammo, upgrading them and installing or removing mods. These used to follow the Repairs speed.
- Play Army Chess now follows the Games speed instead of the Reading speed.
- Cutting open a gate now follows the BreakingIn speed instead of the Repairs speed.

## 0.10.4

- With the game's new Time Flow setting on Relaxed, your sped-up actions could skip part of what they give at high speeds. They now give all of it.
- Made for Survival Log 1.1.22650.

## 0.10.3

- Mod Manager's Conflicts tab can now see what Action Speed changes in the game, like how long each action takes, so it can show when another mod changes the same things.
- Now needs Exiled's Toolkit 0.25.0 or newer.
- Made for Survival Log 1.1.21271.

## 0.10.2

- Clearer wording in the settings and in the mod description on the Mods screen.
- Made for Survival Log 1.1.20719.

## 0.10.1

- Action Speed now needs Exiled's Toolkit 0.19.0 or newer, because some of its parts moved into the Toolkit.
- Made for Survival Log 1.1.20719.

## 0.10.0

- Each world can keep its own speed settings, except `Overrides`, which stays the same for every world. With Exiled's Toolkit 0.17.0 or newer, pick them for a new world in Customizable Difficulty, or change them for the world you're playing on the Mod Manager's Mods screen.
- Made for Survival Log 1.1.20151.

## 0.9.3

- Removed a harmless warning the mod logged when the game started.
- Made for Survival Log 1.1.20151.

## 0.9.2

- Smoother play after you set a speed back to 1. The mod no longer checks every action, walk or craft while nothing is sped up.
- Smoother play with sped-up actions. The mod spends less time on each running action every frame.
- Fixed: a short stutter when the game first loads its actions, when you change a setting and when you switch the game's language. The mod now reads the game's actions over several frames.
- Made for Survival Log 1.1.19611.

## 0.9.1

- Fixed: a short stutter every 5 seconds. The mod now checks the action table only when the game loads it again or a setting changes.
- Made for Survival Log 1.1.19611.

## 0.9.0

- New `[Work]` settings: `Speed` for you, `RobotSpeed` for robots and `SurvivorSpeed` for other people at your base. Each speeds up every action that character does, on top of the action's own speed, and the action still gives its full effect. All three start at 1, the game's pace.
- New `[Speed]` `Travel` setting: how long trips between home and an expedition place take, going out and coming home. The map shows the new time. It starts at 1, the game's pace.

## 0.8.0

- Action speeds are now set per kind of action instead of per game action type: 38 settings such as `Meals`, `Snacks`, `Drinks`, `Sleep`, `Nap`, `Reading`, `Toilet`, `Cleaning`, `Harvesting`, `Repairs`, `Searching` and `Traps`, in ten sections. Each section has an `All` setting for the whole section, and `Everything` in `[Actions]` sets every action at once. A setting at 0 follows the one above it.
- Your old settings move over by themselves the first time the game starts: every action keeps the speed it had, and the old keys are removed from the config file. The log says what was moved.
- The `Move` and `Free` settings are gone. They did nothing, because walking times those actions or they are not timed at all.
- The old `Brewing` and `Cooking` lines left in `[Speed]` since 0.5 are removed from the config file.
- The action list shows action names in the game's language. Before, names could show as raw text keys when the list was written before the game's language had loaded.
- The action list shows the setting each action follows, such as `Hygiene/Toilet`.

## 0.7.1

- After a game update, Mod Manager can tell you if this mod may need an update.
- Made for Survival Log 1.1.19131.

## 0.7.0

- New `Reading` setting: one speed for reading books, magazines, newspapers, notes and letters. It is 0 (off) by default, so reading follows the other speed settings until you set it. An override for a single action still beats it.
- Every setting now starts at the game's pace, so nothing changes until you raise what you want: furniture use, food, treatment and other speeds go from 2 to 1, all three walking speeds from 1.5 to 1, and `FreeSecondSearch` from on to off. A config file you already have keeps its values. Delete it to get the new defaults.
- Made for Survival Log 1.1.19131.

## 0.6.0

- The Mod Manager's Mods screen links to this changelog.
- Settings changed on the Mod Manager's Mods screen take effect at once. An action, walk or craft already under way keeps the length it started with.
- The Mod Manager's Mods screen shows the mod's name, description, category and links.
- Exiled's Toolkit 0.4.0 or newer is optional. With it, settings you change on the Mods screen take effect right away. Without it, they take effect the next time you start the game.

## 0.5.0

- The `Brewing` and `Cooking` settings moved to the new Machine Speed mod, which reads your values from this mod's config the first time it starts.
- Action Speed now covers what you do, and Machine Speed covers how fast machines work.

## 0.4.2

- The workbench progress bar fills all the way when crafting is sped up. Before, the craft finished while the bar was still at about a fifth.

## 0.4.1

- First release.
- Everyday actions like eating, using furniture and treatment take less game time, and still give their full benefit.
- You, the robot and your survivors can walk faster.
- Crafting, brewing and cooking can be sped up.
