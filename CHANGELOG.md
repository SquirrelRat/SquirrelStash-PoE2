# Changelog

## 1.0

First PoE2 release, ported from the PoE1 SquirrelStash 1.0 code.

- Everything from the PoE1 version: drop rules and profiles, the filter
  editor and test workbench, currency refills, hover details, ignored
  inventory cells.
- Drop, refill and tab-name routines rewritten on SyncTask, since
  ExileCore2 has no ParallelRunner coroutines.
- PoE2 default filter profile: waystones and tablets, runes and soul
  cores, cut and uncut skill/support/spirit gems, charms and flasks,
  Sanctum, talismans, incubators, pinnacle and vault keys, and the
  Conquerors of Wraeclast Forgemark materials and Bloodvials.
- Waystone tier read from the base name, since PoE2 has no MapKey
  component. `LargestLinkSize` reads 0 (PoE2 items cannot link sockets).
- This repo is kept separate from the PoE1 SquirrelStash repo. The
  plugin installs under the same SquirrelStash name on ExileCore2.
