using log4net;
using Microsoft.Win32;
using RBX_Alt_Manager.Properties;
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WebSocketSharp;

namespace RBX_Alt_Manager
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>

        public static readonly ILog Logger = LogManager.GetLogger("ShiroNeko Rejoin");
        public static bool Closed = false; // RobloxProcess.cs would cause the program to chill in the background as long roblox was also running
        public static bool Elevated;
        public static float Scale
        {
            get
            {
                float _Scale = (AccountManager.General != null && AccountManager.General.Exists("WindowScale")) ? AccountManager.General.Get<float>("WindowScale") : 0f;

                if (_Scale > 3f) AccountManager.General.RemoveProperty("WindowScale");

                if (_Scale > 0 && _Scale <= 3)
                    return AccountManager.General.Get<float>("WindowScale");

                return 1f;
            }
        }

        public static bool ScaleFonts
        {
            get
            {
                if (AccountManager.General != null && AccountManager.General.Exists("ScaleFonts"))
                    return AccountManager.General.Get<bool>("ScaleFonts");

                return true;
            }
        }

#if !DEBUG
        private static readonly Mutex mutex = new Mutex(true, "{93b3858f-3dac-4dc0-99cb-0476efc5adce}");
#endif

        [STAThread]
        static void Main(params string[] Arguments)
        {
            int Stupid = 1337;

            try
            {
                if (Directory.GetParent(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)).FullName.Contains(Path.GetTempPath().Remove(Path.GetTempPath().Length - 1)))
                {
                    MessageBox.Show("ต้องแตกไฟล์ (Extract) ShiroNeko Rejoin ออกจาก zip ก่อนจึงจะใช้งานได้!", "ShiroNeko Rejoin", MessageBoxButtons.OK);
                    Environment.Exit(Stupid);
                }
            }
            catch { }

            try
            {
                if (new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator))
                    Elevated = true;

                // MessageBox.Show("Some features may not work properly if you ran the account manager as admin!", "Roblox Account Manager", MessageBoxButtons.OK, MessageBoxIcon.Error); // I don't think this is an issue anymore
            }
            catch { }


#if !DEBUG
            if (!File.Exists($"{Application.ExecutablePath}.config"))
            {
                var Parent = Directory.GetParent(Application.ExecutablePath);
                var Files = Parent.GetFiles();

                if (!File.Exists(Path.Combine(Parent.FullName, "AccountData.json")) && Files.Length > 1)
                {
                    if (!Utilities.YesNoPrompt("ShiroNeko Rejoin", "แนะนำให้วาง ShiroNeko Rejoin ไว้ในโฟลเดอร์ของมันเอง", "ข้ามการตรวจนี้ แล้วใช้ที่นี่อยู่ดีไหม?", false))
                        Environment.Exit(4);
                }
            }
#endif


            Application.ApplicationExit += (s, e) => Closed = true;

            if (!File.Exists(Path.Combine(Environment.CurrentDirectory, "RAMTheme.ini")))
                File.WriteAllText(Path.Combine(Environment.CurrentDirectory, "RAMTheme.ini"), Resources.DefaultTheme);

            else
                try // replace the untouched pre-3.8 default theme with the new black and gold default; customized themes are kept
                {
                    string ThemeFN = Path.Combine(Environment.CurrentDirectory, "RAMTheme.ini"), OldTheme = File.ReadAllText(ThemeFN);

                    if (OldTheme.Contains("AccountsBG=#1E1F28") && OldTheme.Contains("FormsBG=#292929") && OldTheme.Contains("TextBoxesBG=#3A3A3A") && OldTheme.Contains("ButtonsBG=#292929"))
                        File.WriteAllText(ThemeFN, Resources.DefaultTheme);
                }
                catch { }

            if (!(Arguments.Length == 1 && Arguments[0] == "-restart"))
            {
                string AppConfigPath = $"{Application.ExecutablePath}.config";
                string LogConfigPath = Path.Combine(Environment.CurrentDirectory, "log4.config");
                string AppConfigHash = Utilities.FileSHA256(AppConfigPath);
                string LogConfigHash = Utilities.FileSHA256(LogConfigPath);

                // hashed from the embedded copies so the expected values can never go stale
                string ExpectedAppConfigHash, ExpectedLog4ConfigHash;
                using (var SHA = System.Security.Cryptography.SHA256.Create())
                {
                    ExpectedAppConfigHash = BitConverter.ToString(SHA.ComputeHash(Resources.App)).Replace("-", "");
                    ExpectedLog4ConfigHash = BitConverter.ToString(SHA.ComputeHash(Resources.log4)).Replace("-", "");
                }

                bool AppConfigValid = File.Exists(AppConfigPath) && AppConfigHash == ExpectedAppConfigHash;
                bool Log4ConfigValid = File.Exists(LogConfigPath) && LogConfigHash == ExpectedLog4ConfigHash;

                if (!AppConfigValid || !Log4ConfigValid)
                {
                    Logger.Warn($"Restarting app due to config hash mismatch\n[App.config]\n\tCurrent:  {AppConfigHash}\n\tExpected: {ExpectedAppConfigHash}\n[log4.config]\n\tCurrent:  {LogConfigHash}\n\tExpected: {ExpectedLog4ConfigHash}");

                    File.WriteAllBytes(AppConfigPath, Resources.App);
                    File.WriteAllBytes(LogConfigPath, Resources.log4);

                    Process.Start(Application.ExecutablePath, "-restart");
                    Environment.Exit(0);
                }
            }

            if (!File.Exists(Path.Combine(Environment.CurrentDirectory, "libsodium.dll")))
                File.WriteAllBytes(Path.Combine(Environment.CurrentDirectory, "libsodium.dll"), Resources.libsodium);

            const string subkey = @"SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full\";

            using (var ndpKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)?.OpenSubKey(subkey))
            {
                if (ndpKey == null || ndpKey.GetValue("Release") == null || (int)ndpKey.GetValue("Release") < 461808)
                {
                    if (MessageBox.Show("ไม่พบ .NET Framework 4.7.2 ต้องการติดตั้งตอนนี้ไหม?\n(จำเป็นต้องมีจึงจะใช้ ShiroNeko Rejoin ได้)\nถ้ายังขึ้นข้อความนี้อีก ให้ติดตั้ง ShiroNeko Rejoin ใหม่ทั้งหมด", "ShiroNeko Rejoin", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        Process.Start("https://dotnet.microsoft.com/en-us/download/dotnet-framework");
                }
            }

#if !DEBUG
            if (mutex.WaitOne(TimeSpan.Zero, true))
            {
#endif
                try
                {
                    string CookiesFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Roblox\LocalStorage\RobloxCookies.dat");
                    bool Apply773Fix = !(string.IsNullOrEmpty(CookiesFile) || !File.Exists(CookiesFile) || File.Exists(Path.Combine(Environment.CurrentDirectory, "no773fix.txt")));

                    if (!Apply773Fix) Logger.Error($"Not applying 773 error fix | Cookies File Exists: {File.Exists(CookiesFile)} | User No Fix File Exists: {File.Exists(Path.Combine(Environment.CurrentDirectory, "no773fix.txt"))}");

                    if (Apply773Fix) try { using (new FileStream(CookiesFile, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { } } catch { Apply773Fix = false; } // Check if the file is already locked by another program

                    using (Apply773Fix ? new FileStream(CookiesFile, FileMode.Open, FileAccess.ReadWrite, FileShare.None) : null)
                    {
                        Application.EnableVisualStyles();
                        Application.SetCompatibleTextRenderingDefault(false);
                        Application.Run(new AccountManager());
                    }
                }
#if DEBUG
            finally { }
#else
                finally
                {
                    mutex.ReleaseMutex();
                }
            }
            else
                MessageBox.Show("ShiroNeko Rejoin เปิดอยู่แล้ว!", "ShiroNeko Rejoin", MessageBoxButtons.OK, MessageBoxIcon.Error);
#endif
        }
    }
}