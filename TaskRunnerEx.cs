using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ExileCore2.Shared;

namespace SquirrelStash
{
    /// <summary>
    /// PoE2 replacement for the PoE1 Core.ParallelRunner coroutine runner (ExileCore2 has no
    /// Coroutine/ParallelRunner). Adapted from PoE2 Stashie's TaskRunner: drives a
    /// SyncTask<bool> to completion frame by frame, keyed by name so callers can
    /// stop/check/start routines the same way the PoE1 code used FindByName/Done/Run.
    /// </summary>
    internal static class TaskRunnerEx
    {
        private static readonly ConcurrentDictionary<string, CancellationTokenSource> Tasks =
            new ConcurrentDictionary<string, CancellationTokenSource>();

        internal static void Run(Func<SyncTask<bool>> task, string name)
        {
            var cts = new CancellationTokenSource();
            Tasks[name] = cts;
            _ = Task.Run(async () =>
            {
                try
                {
                    var sTask = task();
                    while (sTask != null && !cts.Token.IsCancellationRequested)
                    {
                        _ = TaskUtils.RunOrRestart(ref sTask, () => null);
                        await TaskUtils.NextFrame();
                    }
                }
                finally
                {
                    Tasks.TryRemove(new KeyValuePair<string, CancellationTokenSource>(name, cts));
                }
            });
        }

        internal static void Stop(string name)
        {
            if (Tasks.TryRemove(name, out var cts))
                cts.Cancel();
        }

        internal static bool Has(string name) => Tasks.ContainsKey(name);
    }
}
