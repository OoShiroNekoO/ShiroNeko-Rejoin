using BrightIdeasSoftware;
using RBX_Alt_Manager.Classes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;

namespace RBX_Alt_Manager
{
    // Monitor: CPU, RAM and IO (disk + network) of each account's Roblox client, shown in its own column of the accounts list.
    public partial class AccountManager
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct IoCounters
        {
            public ulong ReadOperationCount, WriteOperationCount, OtherOperationCount;
            public ulong ReadTransferCount, WriteTransferCount, OtherTransferCount;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetProcessIoCounters(IntPtr hProcess, out IoCounters counters);

        private class UsageSample
        {
            public TimeSpan Cpu;
            public ulong Io;
            public DateTime At;
        }

        private OLVColumn UsageColumn;
        private readonly Dictionary<int, UsageSample> UsageByPid = new Dictionary<int, UsageSample>();
        private readonly Dictionary<long, string> UsageText = new Dictionary<long, string>();
        private DateTime UsageLast = DateTime.MinValue;

        private void BuildUsageColumn()
        {
            UsageColumn = new OLVColumn("CPU • แรม • IO", string.Empty)
            {
                Width = S(200),
                IsEditable = false,
                Sortable = false,
                AspectGetter = model => model is Account account && UsageText.TryGetValue(account.UserID, out string text) ? text : string.Empty
            };

            AccountsView.AllColumns.Insert(Math.Min(4, AccountsView.AllColumns.Count), UsageColumn);
        }

        /// <summary>Called from the stats timer. Samples every 2 seconds; CPU and IO are rates since the previous sample of the same process.</summary>
        private void UpdateUsage()
        {
            if (UsageColumn == null || (DateTime.Now - UsageLast).TotalSeconds < 2) return;

            UsageLast = DateTime.Now;

            List<Process> processes = new List<Process>();
            HashSet<long> changed = new HashSet<long>(UsageText.Keys);

            try
            {
                Dictionary<string, Process> byTracker = MapRobloxProcesses(processes);
                Dictionary<long, string> fresh = new Dictionary<long, string>();

                foreach (Account account in AccountsList)
                {
                    if (string.IsNullOrEmpty(account.BrowserTrackerID) || !byTracker.TryGetValue(account.BrowserTrackerID, out Process process)) continue;

                    try
                    {
                        process.Refresh();

                        DateTime now = DateTime.Now;
                        TimeSpan cpu = process.TotalProcessorTime;
                        ulong io = GetProcessIoCounters(process.Handle, out IoCounters counters) ? counters.ReadTransferCount + counters.WriteTransferCount + counters.OtherTransferCount : 0;

                        string cpuText = "…", ioText = "…";

                        if (UsageByPid.TryGetValue(process.Id, out UsageSample last))
                        {
                            double seconds = (now - last.At).TotalSeconds;

                            if (seconds > 0)
                            {
                                cpuText = $"{(cpu - last.Cpu).TotalSeconds / seconds / Environment.ProcessorCount * 100:0}%";
                                ioText = $"{(io >= last.Io ? io - last.Io : 0) / seconds / 1048576.0:0.0} MB/s";
                            }
                        }

                        UsageByPid[process.Id] = new UsageSample { Cpu = cpu, Io = io, At = now };
                        fresh[account.UserID] = $"{cpuText} • {process.WorkingSet64 / 1073741824.0:0.0} GB • {ioText}";
                    }
                    catch { } // process exited or access denied between the lookup and the read
                }

                foreach (int gone in UsageByPid.Keys.Where(pid => processes.All(p => p.Id != pid)).ToList())
                    UsageByPid.Remove(gone);

                foreach (KeyValuePair<long, string> pair in fresh)
                    if (!UsageText.TryGetValue(pair.Key, out string old) || old != pair.Value) changed.Add(pair.Key);
                    else changed.Remove(pair.Key);

                UsageText.Clear();

                foreach (KeyValuePair<long, string> pair in fresh)
                    UsageText[pair.Key] = pair.Value;

                if (changed.Count > 0)
                    AccountsView.RefreshObjects(AccountsList.Where(a => changed.Contains(a.UserID)).ToList());
            }
            catch (Exception x) { Program.Logger.Error($"Monitor: update failed: {x.Message}"); }
            finally
            {
                foreach (Process process in processes)
                    process.Dispose();
            }
        }
    }
}
