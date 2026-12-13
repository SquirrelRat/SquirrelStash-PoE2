# SquirrelStash

Stash sorting for ExileCore2 (PoE2). Write rules like `ClassName=StackableCurrency` or `ilvl>=80`, give each rule a destination tab, open your stash and press F3. SquirrelStash clicks through your inventory and puts everything where the rules say.

![Filters tab](screenshots/filters.png)

> This is the PoE2 version and it only runs on ExileCore2. The source lives in the separate SquirrelStash-PoE2 repository. The PoE1 plugin with the same name is a different download and the two do not share config.

## Features

- Drop rules with several profiles. Keep more than one rule set around and switch between them with F4.
- A filter test workbench on F6. Type a query, see what in your inventory and stash matches, then save it as a rule.
- Currency refills. Pick a source tab and a target stack size, and SquirrelStash tops the stack up from that tab when you stash. Each refill can sit in a fixed inventory cell or take the first free one.
- Hover details while the workbench is open, so you can check one item without running a full pass.
- Ignored inventory cells. Mark cells your loot should never come from, for example the flask row.

The default profile covers the usual PoE2 stuff: currency, essences, omens, splinters and fragments, waystones and tablets, runes and soul cores, all three gem types (skill, support and spirit, cut and uncut), charms and flasks, Sanctum items, talismans, incubators, pinnacle and vault keys, and the Conquerors of Wraeclast Forgemark materials (Crimson Iron and Copper, Vermilion Gold, the Bloodvials and the rest). Rare, magic and normal leftovers go to a leftover tab if you assign one.

New filters start as Ignore. Open the Filters tab and pick a destination stash tab for each rule before you rely on it. The third field on a rule line is just a grouping label in the UI.

## Settings

The settings window has four tabs. Filters is where profiles and rules live. Refills holds the currency refill list and its source tab. Ignored cells is the inventory grid. Settings has the hotkeys (F3 to stash, F4 to switch profile, F6 for the workbench), the click delays, and what to do with the stash tab when a run finishes.

## Installation

1. Get the plugin folder into `Plugins/Source/SquirrelStash` (clone this repo there, or copy the folder in).
2. Launch Loader.exe. The HUD compiles the plugin on startup.
3. Turn SquirrelStash on in the HUD settings (F12), open your stash once so the tab names load, and assign destination tabs to the filters you want.

## Notes on this port

ExileCore2 has no coroutine runner, so the drop, tab tracking and refill routines run as SyncTasks instead. That is the main difference under the hood; the settings window, filter syntax and workbench are the same as the PoE1 version.

A couple of PoE2 item differences are worth knowing. There is no MapKey component on PoE2, so a waystone's tier is read from its base name (`Waystone (Tier 7)`), and `MapTier` filters work off that. PoE2 items have no linked sockets, so `LargestLinkSize` always reads 0. The inventory grid is 12 by 5, same as PoE1, verified against the live game. Stash areas are towns and hideouts only.

---
squirrelrat
