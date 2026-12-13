using Microsoft.Win32;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace RBX_Alt_Manager.Classes
{
    public static class ClientSettingsPatcher
    {
        private const string FpsFlag = "DFIntTaskSchedulerTargetFps";

        /// <summary>
        /// The folder of the Roblox client that will actually be started. The old code trusted HKCR\roblox\DefaultIcon and required
        /// RobloxPlayerLauncher.exe, but current installs have no launcher and that key can point at a version that was already removed.
        /// </summary>
        private static DirectoryInfo FindVersionFolder()
        {
            // ใช้เวอร์ชันเดียวกับที่ใช้เปิดเกม (รวมเวอร์ชันที่ล็อกไว้) ค่าในไฟล์ตั้งค่าจะได้ไปลงตัวที่เปิดจริง
            string player = RobloxClient.FindPlayer(out _);
            if (player != null) return Directory.GetParent(player);

            foreach (string key in new[] { @"roblox-player\shell\open\command", @"roblox\DefaultIcon" })
            {
                try
                {
                    if (Registry.ClassesRoot.OpenSubKey(key)?.GetValue("") is string value)
                    {
                        Match exe = Regex.Match(value, "^\"?([^\"]+?\\.exe)", RegexOptions.IgnoreCase);

                        if (exe.Success && File.Exists(exe.Groups[1].Value))
                            return Directory.GetParent(exe.Groups[1].Value);
                    }
                }
                catch { }
            }

            DirectoryInfo versions = new DirectoryInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Roblox", "Versions"));

            if (!versions.Exists) return null;

            return versions.GetDirectories("version-*")
                .Where(folder => File.Exists(Path.Combine(folder.FullName, "RobloxPlayerBeta.exe")))
                .OrderByDescending(folder => folder.LastWriteTime)
                .FirstOrDefault();
        }

        public static void PatchSettings()
        {
            DirectoryInfo VersionFolder = FindVersionFolder();

            if (VersionFolder == null || !VersionFolder.Exists) { Program.Logger.Error("Can't patch ClientAppSettings, Roblox version folder not found"); return; }
            if (!File.Exists(Path.Combine(VersionFolder.FullName, "RobloxPlayerBeta.exe"))) { Program.Logger.Error("Can't patch ClientAppSettings, RobloxPlayerBeta.exe not found"); return; }

            DirectoryInfo SettingsFolder = new DirectoryInfo(Path.Combine(VersionFolder.FullName, "ClientSettings"));
            string SettingsFN = Path.Combine(SettingsFolder.FullName, "ClientAppSettings.json");

            string CustomFN = AccountManager.General.Exists("CustomClientSettings") ? AccountManager.General.Get<string>("CustomClientSettings") : string.Empty;

            if (!string.IsNullOrEmpty(CustomFN) && File.Exists(CustomFN))
            {
                if (!SettingsFolder.Exists) SettingsFolder.Create();

                File.Copy(CustomFN, SettingsFN, true);
                return;
            }

            bool Saver = AccountManager.General.Exists("ResourceSaver") && AccountManager.General.Get<bool>("ResourceSaver");
            bool Unlock = AccountManager.General.Exists("UnlockFPS") && AccountManager.General.Get<bool>("UnlockFPS");
            bool Ours = AccountManager.General.Exists("FpsFlagSetByRam") && AccountManager.General.Get<bool>("FpsFlagSetByRam");

            JObject Settings = File.Exists(SettingsFN) && File.ReadAllText(SettingsFN).TryParseJson(out JObject Existing) ? Existing : new JObject();
            string Before = Settings.ToString(Newtonsoft.Json.Formatting.None);

            if (Saver)
                Settings[FpsFlag] = AccountManager.General.Exists("ResourceSaverFps") ? Math.Max(5, AccountManager.General.Get<int>("ResourceSaverFps")) : 15;
            else if (Unlock)
                Settings[FpsFlag] = AccountManager.General.Exists("MaxFPSValue") ? AccountManager.General.Get<int>("MaxFPSValue") : 240;
            else if (Ours)
                Settings.Remove(FpsFlag); // only remove a cap this app put there

            if (Settings.ToString(Newtonsoft.Json.Formatting.None) == Before) return;

            if (!SettingsFolder.Exists) SettingsFolder.Create();

            File.WriteAllText(SettingsFN, Settings.ToString(Newtonsoft.Json.Formatting.None));

            AccountManager.General.Set("FpsFlagSetByRam", Saver || Unlock ? "true" : "false");
            AccountManager.IniSettings.Save("RAMSettings.ini");
        }
    }
}
