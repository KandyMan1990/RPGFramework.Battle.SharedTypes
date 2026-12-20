# RPGFramework.Battle.SharedTypes

What other modules need to start a battle and learn how it ended, without depending on the Battle package itself.

Requires Unity 6000.7 or newer and RPGFramework.Core.SharedTypes.

- **`IBattleModule`**: the battle module, as Core resolves it.
- **`BattleConstants.MODULE_ID`**: its module id, 2.
- **`BattleOutcomes.FINISHED`**: what the battle reports as it ends, for the game's module router to route.
- **`BattleArgs`**: the battle to fight: its encounter, by the hash of its name — the Battle package's encounter database
  says what is fought and at what level — where it is fought, by the hash of the arena's name, the **`BattleFlags`** of
  this call, which the encounter's own join, and the transition that covers the screen as it starts, by its name's
  hash, or `0` for the module router's. It is a struct, so `SetFlag` changes only the copy it is called on: set the flags when you make
  it.
- **`BattleFlags`** change how a battle runs, combined as a mask: no escape, no victory fanfare (the battle's music
  plays on), the field's countdown carried in, no items or experience won, the music playing kept as the battle music,
  and a forced first strike for either side or neither. Two more, `DISABLE_GAME_OVER_ON_DEFEAT` and
  `DISABLE_GAME_OVER_ON_TIME_OUT`, belong to the battle mode alone.
- **`IBattleArgsStore`**: where `BattleArgs` are kept. Whatever starts a battle, such as a field script, sets it, and
  the battle module reads it as it enters. Your global installer binds it to the Battle package's `BattleArgsStore`.
- **`IBattleModeStore`**: the battle mode, a saved `BattleFlags` mask a script sets: the flags random battles will be
  fought with, and whether losing a battle or a countdown running out ends the game, which the game's module router
  reads after every battle. Your global installer binds it to the Battle package's `BattleModeStore`, which keeps
  it in the variable map's `BattleMode`.
- **`BattleCompleteState`** and **`IBattleCompleteStateStore`**: how the last battle ended (still going, defeat, escape,
  out of time or victory), for the router and the module the player returns to. Your global installer binds it to the
  Battle package's `BattleCompleteStateStore`.
- **`IBattleArenaNames`** and **`IBattleEncounterNames`**, in the editor only: every arena's and every encounter's name,
  for another module's editor to offer and check — Field's block editor and its Encounters tab find the Battle
  package's through `TypeCache`.
- **`IDebugBattleEncounterDatabase`** and **`IDebugBattleArenaDatabase`**, only where `ENABLE_RPG_FRAMEWORK_DEBUG` is
  defined: every encounter and arena by name, for the debug room to start a battle with.

```csharp
battleArgsStore.Set(new BattleArgs(encounter: Fnv1a64.Hash("Wolves"), arena: Fnv1a64.Hash("Forest"), BattleFlags.DISABLE_ESCAPE, transition: 0));
```

The Battle package's module is a shell. It plays the victory fanfare and moves on to the spoils as the flags say, and
carries the countdown in, and loads the arena, but it fights nothing: the enemy group, the level, escape and
the first-strike flags aren't read, and its result is a placeholder — won after three seconds, lost if Cancel is
pressed, or out of time if a countdown it carries runs out first.

## Installation

Add these lines to the `dependencies` in your project's `Packages/manifest.json`: the package's own line, and one for
every framework package it uses, each at its release. Unity's Package Manager fetches a git package's dependencies only
from a registry, never from their repositories, so they must be listed too. If another package's list has already added
a line, it is the same line.

```json
"com.rpgframework.battle.sharedtypes": "https://github.com/KandyMan1990/RPGFramework.Battle.SharedTypes.git#v0.3.1",
"com.rpgframework.core.sharedtypes": "https://github.com/KandyMan1990/RPGFramework.Core.SharedTypes.git#v0.4.0"
```
