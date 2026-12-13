using BrightIdeasSoftware;
using RBX_Alt_Manager.Classes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RBX_Alt_Manager
{
    // Front-page tools: hide the game windows, resource saver, cookie check and the account search box.
    public partial class AccountManager
    {
        private Button HideWindowsButton, SaverButton, CheckButton;
        private BorderedTextBox SearchBox;

        private readonly Dictionary<int, IntPtr> HiddenWindows = new Dictionary<int, IntPtr>(); // pid -> window, because a hidden window is no longer the process's "main window"
        private bool HideWindows, CheckingAccounts;
        private DateTime LastSaverPass = DateTime.MinValue;

        [DllImport("psapi.dll")] private static extern bool EmptyWorkingSet(IntPtr hProcess);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private bool ResourceSaver => General.Exists("ResourceSaver") && General.Get<bool>("ResourceSaver");

        private void BuildTools()
        {
            HideWindowsButton = new Button { Name = "HideWindowsButton", Parent = GameCard };
            HideWindowsButton.Click += (s, e) => SetHideWindows(!HideWindows);

            SaverButton = new Button { Name = "SaverButton", Parent = GameCard };
            SaverButton.Click += (s, e) => SetResourceSaver(!ResourceSaver);

            CheckButton = new Button { Name = "CheckButton", Parent = AccountsCard };
            CheckButton.Click += CheckAccounts_Click;
            ButtonSkin.Apply(CheckButton, ButtonLook.Ghost, "ตรวจสอบ");

            SearchBox = new BorderedTextBox { Name = "SearchBox", Parent = AccountsCard, Font = Palette.F(9.5f), BackColor = Palette.Input, ForeColor = Palette.Text, BorderColor = Forms.ThemeEditor.TextBoxesBorder };
            SearchBox.HandleCreated += (s, e) => SendMessage(SearchBox.Handle, 0x1501 /* EM_SETCUEBANNER */, (IntPtr)1, "ค้นหาชื่อหรือสถานะ...");
            if (SearchBox.IsHandleCreated) SendMessage(SearchBox.Handle, 0x1501, (IntPtr)1, "ค้นหาชื่อหรือสถานะ...");
            SearchBox.TextChanged += (s, e) => ApplySearch();

            SaveTooltip.SetToolTip(HideWindowsButton, "ซ่อนหน้าต่าง Roblox ทั้งหมด เกมยังทำงานอยู่ กดอีกครั้งเพื่อแสดงกลับ");
            SaveTooltip.SetToolTip(SaverButton, "ลดการใช้เครื่อง: ลดลำดับความสำคัญของ Roblox คืนแรมที่ไม่ได้ใช้ และจำกัด FPS ของเกมที่เปิดครั้งถัดไป");
            SaveTooltip.SetToolTip(CheckButton, "ตรวจว่า cookie ของบัญชีที่ติ๊กยังใช้ได้ไหม (ไม่ได้ติ๊ก = ตรวจทุกบัญชี)");

            RefreshToolButtons();
        }

        private void RefreshToolButtons()
        {
            ButtonSkin.Apply(HideWindowsButton, HideWindows ? ButtonLook.Gold : ButtonLook.Ghost, HideWindows ? "ซ่อนหน้าต่าง: เปิด" : "ซ่อนหน้าต่าง: ปิด");
            ButtonSkin.Apply(SaverButton, ResourceSaver ? ButtonLook.Gold : ButtonLook.Ghost, ResourceSaver ? "ประหยัดทรัพยากร: เปิด" : "ประหยัดทรัพยากร: ปิด");
        }

        private void SetHideWindows(bool Hide)
        {
            HideWindows = Hide;

            if (Hide) HideRobloxWindows();
            else RestoreHiddenRoblox();

            RefreshToolButtons();
        }

        private void HideRobloxWindows()
        {
            Process[] processes = Process.GetProcessesByName("RobloxPlayerBeta");

            try
            {
                foreach (Process process in processes)
                    try
                    {
                        IntPtr window = process.MainWindowHandle;

                        if (window == IntPtr.Zero || process.MainWindowTitle != "Roblox") continue; // leave error boxes visible

                        HiddenWindows[process.Id] = window;
                        ShowWindow(window, 0 /* SW_HIDE */);
                    }
                    catch { }

                foreach (int gone in HiddenWindows.Keys.Where(pid => processes.All(p => p.Id != pid)).ToList())
                    HiddenWindows.Remove(gone);
            }
            finally
            {
                foreach (Process process in processes)
                    process.Dispose();
            }
        }

        /// <summary>Also runs when the app closes: a window left hidden would have no way back.</summary>
        private void RestoreHiddenRoblox()
        {
            foreach (IntPtr window in HiddenWindows.Values)
                ShowWindow(window, 4 /* SW_SHOWNOACTIVATE */);

            HiddenWindows.Clear();
            LastArrangeKey = string.Empty; // let auto arrange place them again
        }

        private void SetResourceSaver(bool Enabled)
        {
            General.Set("ResourceSaver", Enabled ? "true" : "false");
            IniSettings.Save("RAMSettings.ini");

            LastSaverPass = DateTime.MinValue;
            ApplyResourceSaver(true);

            try { ClientSettingsPatcher.PatchSettings(); } catch (Exception x) { Program.Logger.Error($"Failed to patch ClientAppSettings: {x.Message}"); }

            RefreshToolButtons();
        }

        private void ApplyResourceSaver(bool Force)
        {
            bool enabled = ResourceSaver;

            if (!Force && (!enabled || (DateTime.Now - LastSaverPass).TotalSeconds < 30)) return;

            LastSaverPass = DateTime.Now;

            Process[] processes = Process.GetProcessesByName("RobloxPlayerBeta");

            foreach (Process process in processes)
                try
                {
                    process.PriorityClass = enabled ? ProcessPriorityClass.BelowNormal : ProcessPriorityClass.Normal;

                    if (enabled) EmptyWorkingSet(process.Handle);
                }
                catch { } // a client that just exited, or one this user may not touch
                finally { process.Dispose(); }
        }

        /// <summary>Called from the stats timer.</summary>
        private void ToolsTick()
        {
            if (HideWindows) HideRobloxWindows(); // clients opened after the switch was turned on

            ApplyResourceSaver(false);
        }

        private void ApplySearch()
        {
            string text = SearchBox.Text.Trim();

            AccountsView.UseFiltering = true;
            AccountsView.ModelFilter = text.Length == 0 ? null : new ModelFilter(model =>
            {
                if (!(model is Account account)) return true;

                RejoinStatus.TryGetValue(account.UserID, out string status);

                return $"{account.Username} {account.Alias} {account.Description} {status ?? "พร้อม"}".IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
            });
        }

        private async void CheckAccounts_Click(object sender, EventArgs e)
        {
            if (CheckingAccounts) return;

            List<Account> accounts = CheckedAccounts();

            if (accounts.Count == 0) accounts = AccountsList.ToList();
            if (accounts.Count == 0) return;

            CheckingAccounts = true;
            CheckButton.Enabled = false;

            int valid = 0, expired = 0;

            try
            {
                foreach (Account account in accounts)
                {
                    bool busy = RejoinIds.Contains(account.UserID); // keep the live rejoin status of running accounts

                    if (!busy) { RejoinStatus[account.UserID] = "กำลังตรวจสอบ..."; AccountsView.RefreshObject(account); }

                    bool ok = false;

                    try { ok = await Task.Run(() => account.GetCSRFToken(out _)); }
                    catch (Exception x) { Program.Logger.Error($"Cookie check failed for {account.Username}: {x.Message}"); }

                    if (ok) valid++; else expired++;

                    if (!busy || !ok) RejoinStatus[account.UserID] = ok ? "✓ ใช้ได้" : "✗ Cookie หมดอายุ ต้อง login ใหม่";

                    AccountsView.RefreshObject(account);

                    await Task.Delay(350); // stay well under Roblox's rate limit when checking many accounts
                }
            }
            finally
            {
                CheckingAccounts = false;
                CheckButton.Enabled = true;
            }

            MessageBox.Show(this, $"ตรวจสอบเสร็จ {accounts.Count} บัญชี\n\nใช้ได้: {valid}\nCookie หมดอายุ: {expired}", "ShiroNeko Rejoin", MessageBoxButtons.OK, expired > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }
    }
}
