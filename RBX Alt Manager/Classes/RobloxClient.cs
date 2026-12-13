using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace RBX_Alt_Manager.Classes
{
    /// <summary>
    /// หาไฟล์ RobloxPlayerBeta.exe ที่จะใช้เปิดเกม
    /// เดิมโปรแกรมเปิดเกมผ่านลิงก์ roblox-player: ซึ่งพึ่ง registry ของ Windows ถ้าเปลี่ยน/ลดเวอร์ชัน Roblox เอง (เช่นเพื่อให้ตรงกับตัวฉีด)
    /// registry มักยังชี้ไปโฟลเดอร์เวอร์ชันที่ถูกลบไปแล้ว ทำให้ขึ้น "Application not found"
    /// คลาสนี้เลือกเวอร์ชันตามลำดับ: เวอร์ชันที่ผู้ใช้ล็อกไว้ (RobloxVersion ใน RAMSettings.ini) > ตัวที่ registry ชี้ (ถ้ายังมีอยู่จริง) > โฟลเดอร์ที่ใหม่สุด
    /// </summary>
    public static class RobloxClient
    {
        public const string SettingKey = "RobloxVersion";
        public const string PlayerExe = "RobloxPlayerBeta.exe";

        private static IEnumerable<string> VersionRoots()
        {
            yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Roblox", "Versions");
            yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Roblox", "Versions");
            yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Roblox", "Versions");
        }

        /// <summary>ทุกโฟลเดอร์เวอร์ชันที่มี RobloxPlayerBeta.exe เรียงจากใหม่ไปเก่า</summary>
        public static List<DirectoryInfo> InstalledVersions()
        {
            var found = new List<DirectoryInfo>();

            foreach (string root in VersionRoots().Distinct(StringComparer.OrdinalIgnoreCase))
            {
                try
                {
                    var dir = new DirectoryInfo(root);
                    if (!dir.Exists) continue;

                    found.AddRange(dir.GetDirectories("version-*").Where(folder => File.Exists(Path.Combine(folder.FullName, PlayerExe))));
                }
                catch { }
            }

            return found.GroupBy(folder => folder.FullName, StringComparer.OrdinalIgnoreCase).Select(g => g.First())
                .OrderByDescending(folder => File.GetLastWriteTime(Path.Combine(folder.FullName, PlayerExe))).ToList();
        }

        /// <summary>ชื่อเวอร์ชันที่ผู้ใช้ล็อกไว้ หรือค่าว่างถ้าใช้แบบอัตโนมัติ</summary>
        public static string PinnedVersion
        {
            get => AccountManager.General != null && AccountManager.General.Exists(SettingKey) ? AccountManager.General.Get<string>(SettingKey)?.Trim() ?? string.Empty : string.Empty;
            set
            {
                AccountManager.General.Set(SettingKey, value ?? string.Empty);
                AccountManager.IniSettings.Save("RAMSettings.ini");
            }
        }

        private static string RegistryPlayer()
        {
            foreach (RegistryKey hive in new[] { Registry.CurrentUser, Registry.ClassesRoot })
            {
                try
                {
                    string key = hive == Registry.CurrentUser ? @"Software\Classes\roblox-player\shell\open\command" : @"roblox-player\shell\open\command";

                    if (hive.OpenSubKey(key)?.GetValue("") is string value)
                    {
                        Match exe = Regex.Match(value, "^\"?([^\"]+?\\.exe)", RegexOptions.IgnoreCase);

                        if (exe.Success && File.Exists(exe.Groups[1].Value) && Path.GetFileName(exe.Groups[1].Value).Equals(PlayerExe, StringComparison.OrdinalIgnoreCase))
                            return exe.Groups[1].Value;
                    }
                }
                catch { }
            }

            return null;
        }

        /// <summary>
        /// Path เต็มของ RobloxPlayerBeta.exe ที่จะใช้ หรือ null ถ้าไม่พบเลย
        /// ถ้าล็อกเวอร์ชันไว้แต่โฟลเดอร์นั้นหายไป จะคืน null (ไม่แอบใช้เวอร์ชันอื่น เพราะตัวฉีดอาจใช้ไม่ได้)
        /// </summary>
        public static string FindPlayer(out string Problem)
        {
            Problem = null;
            string pinned = PinnedVersion;

            if (pinned.Length > 0)
            {
                DirectoryInfo match = InstalledVersions().FirstOrDefault(folder => folder.Name.Equals(pinned, StringComparison.OrdinalIgnoreCase));

                if (match != null) return Path.Combine(match.FullName, PlayerExe);

                Problem = $"ไม่พบ Roblox เวอร์ชัน {pinned} ที่ล็อกไว้ (อาจถูก Roblox อัปเดตทับหรือถูกลบ)\nลงเวอร์ชันนั้นใหม่ หรือเปลี่ยนเวอร์ชันได้ที่ ตั้งค่าการทำงาน > เวอร์ชัน Roblox";
                return null;
            }

            string fromRegistry = RegistryPlayer();
            if (fromRegistry != null) return fromRegistry;

            DirectoryInfo newest = InstalledVersions().FirstOrDefault();
            if (newest != null) return Path.Combine(newest.FullName, PlayerExe);

            Problem = "ไม่พบ Roblox ในเครื่อง (หา RobloxPlayerBeta.exe ไม่เจอ) ลองติดตั้ง Roblox ใหม่";
            return null;
        }
    }
}
