using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExileCore2;
using ExileCore2.Shared;

namespace SquirrelStash
{
    /// <summary>
    /// Owns the stash-tab-name tracking loop (a SyncTask on PoE2, where the PoE1
    /// ParallelRunner coroutines do not exist) and the canonical renamed tab-name list and
    /// index-by-name lookup. Behavior moved verbatim from SquirrelStashCore.
    /// </summary>
    internal class StashTabNameTracker
    {
        internal const string CoroutineName = "Stash Tabs Name Checker";
        // PoE1 assumed >= 4 tabs. On PoE2 the stash lists stay empty until the stash is first
        // opened, and accounts may have fewer tabs - so only an empty list means "not loaded yet".
        private const int MinStashTabCount = 1;

        private readonly SquirrelStashCore _core;
        private volatile bool _paused;
        private volatile bool _stopped;

        // Eager-initialised so reads before the first successful UpdateStashNames (e.g. an early
        // switch_to_tab event or a refill lookup) don't NullReferenceException.
        internal List<string> RenamedAllStashNames = new List<string> { "Ignore" };
        internal List<string> LastRealNames;
        internal string[] StashTabNamesByIndex;

        public StashTabNameTracker(SquirrelStashCore core)
        {
            _core = core;
        }

        internal bool TabsLoopRunning => TaskRunnerEx.Has(CoroutineName);

        internal void InitStashTabNameCoRoutine()
        {
            TaskRunnerEx.Stop(CoroutineName);
            _stopped = false;
            _paused = false;
            TaskRunnerEx.Run(StashTabNamesUpdater_Thread, CoroutineName);
        }

        internal void PauseTabs() => _paused = true;

        internal void ResumeTabs() => _paused = false;

        internal void StopTabs()
        {
            _stopped = true;
            TaskRunnerEx.Stop(CoroutineName);
        }

        internal int GetInventIndexByStashName(string name)
        {
            if (RenamedAllStashNames == null) return -1;
            var index = RenamedAllStashNames.IndexOf(name);
            if (index != -1) index--;

            return index;
        }

        internal List<string> GetStashNames()
        {
            try
            {
                return _core.GameController.Game.IngameState.IngameUi.StashElement.Inventories
                    .Where(i => i != null)
                    .Select(i => i.TabName)
                    .Where(n => n != null)
                    .ToList();
            }
            catch (Exception e)
            {
                _core.LogError($"SquirrelStash: Could not read stash tab names: {e}");
                return new List<string>();
            }
        }

        internal void UpdateStashNames(ICollection<string> newNames)
        {
            if (newNames.Count < MinStashTabCount)
            {
                // Empty = stash not loaded yet (normal at startup): wait silently, no error spam.
                return;
            }

            RenamedAllStashNames = new List<string> {"Ignore"};

            var nameCounts = new Dictionary<string, int>();
            foreach (var name in newNames)
            {
                var realStashName = name;

                if (RenamedAllStashNames.Contains(realStashName))
                {
                    var count = nameCounts.TryGetValue(name, out var c) ? c : 1;
                    string candidate;
                    do
                    {
                        candidate = $"{realStashName} ({count++})";
                    } while (RenamedAllStashNames.Contains(candidate));
                    realStashName = candidate;
                    nameCounts[name] = count;
#if DebugMode
                    _core.LogMessage("SquirrelStash: Renamed a duplicate stash tab to: " + realStashName, 3);
#endif
                }

                RenamedAllStashNames.Add(realStashName);
            }

            foreach (var lOption in _core.Settings.CustomFilterOptions.Values.ToList())
                try
                {
                    lOption.SetListValues(RenamedAllStashNames);
                    var inventoryIndex = GetInventIndexByStashName(lOption.Value);

                    if (inventoryIndex == -1) //If the value doesn't exist in list (renamed)
                    {
                        if (lOption.Index != -1) //If the value doesn't exist in list and the value was not Ignore
                        {
#if DebugMode
                        _core.LogMessage("Tab renamed: " + lOption.Value + " to " + RenamedAllStashNames[lOption.Index + 1],
                            5);
#endif
                            if (lOption.Index + 1 >= RenamedAllStashNames.Count)
                            {
                                lOption.Index = -1;
                                lOption.Value = RenamedAllStashNames[0];
                            }
                            else
                            {
                                lOption.Value = RenamedAllStashNames[lOption.Index + 1]; //    Just update it's name
                            }
                        }
                        else
                        {
                            lOption.Value =
                                RenamedAllStashNames[0]; //Actually it was "Ignore", we just update it (can be removed)
                        }
                    }
                    else //tab just change it's index
                    {
#if DebugMode
                    if (lOption.Index != inventoryIndex)
                    {
                        _core.LogMessage("Tab moved: " + lOption.Index + " to " + inventoryIndex, 5);
                    }
#endif
                        lOption.Index = inventoryIndex;
                        lOption.Value = RenamedAllStashNames[inventoryIndex + 1];
                    }
                }
                catch (Exception e)
                {
                    DebugWindow.LogError($"UpdateStashNames CustomFilterOptions {e}");
                }

            LastRealNames = newNames.ToList();
            _core.Store.GenerateMenu();
        }

        public async SyncTask<bool> StashTabNamesUpdater_Thread()
        {
            while (!_stopped)
            {
                if (_paused)
                {
                    await Task.Delay(500);
                    continue;
                }

                while (!_stopped && !(_core.GameController.Game?.IngameState?.InGame ?? false))
                    await Task.Delay(2000);

                var stashPanel = _core.GameController.Game.IngameState?.IngameUi?.StashElement;

                while (!_stopped && (stashPanel == null || !stashPanel.IsVisibleLocal))
                {
                    await Task.Delay(1000);
                    stashPanel = _core.GameController.Game.IngameState?.IngameUi?.StashElement;
                }

                if (_stopped || _paused) continue;

                var realNames = GetStashNames();

                if (realNames.Count < MinStashTabCount)
                {
                    await Task.Delay(1000);
                    continue;
                }

                if (LastRealNames == null || realNames.Count != LastRealNames.Count ||
                    !realNames.SequenceEqual(LastRealNames))
                {
                    UpdateStashNames(realNames);
                    continue;
                }

                await Task.Delay(1000);
            }

            return true;
        }
    }
}
