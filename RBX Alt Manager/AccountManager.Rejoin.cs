using BrightIdeasSoftware;
using RBX_Alt_Manager.Classes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace RBX_Alt_Manager
{
    // Simple mode: type a Place ID, pick accounts, press Start. The accounts are launched one by one and
    // launched again whenever Roblox reports they are no longer in a game, until Stop is pressed.
    public partial class AccountManager
    {

        private Button StartButton, StopButton, SelectAllButton;
        private OLVColumn StatusColumn, PlaceColumn, JobColumn;
        private readonly HashSet<long> CheckedIds = new HashSet<long>();

        private List<Account> CheckedAccounts() => AccountsList.Where(a => CheckedIds.Contains(a.UserID)).ToList();

        private void SaveChecked()
        {
            General.Set("CheckedAccounts", string.Join(",", CheckedIds));
            IniSettings.Save("RAMSettings.ini");
            UpdateSelectAllText();
        }

        /// <summary>ปุ่มติ๊กทั้งหมด: ถ้าติ๊กครบทุกบัญชีแล้ว เปลี่ยนเป็นปุ่มเอาติ๊กออกทั้งหมด</summary>
        private void UpdateSelectAllText()
        {
            if (SelectAllButton == null) return;

            bool all = AccountsList.Count > 0 && AccountsList.All(a => CheckedIds.Contains(a.UserID));

            SelectAllButton.Text = all ? "เอาติ๊กออก" : "ติ๊กทั้งหมด";
            SelectAllButton.Invalidate();
        }
        private DateTime RejoinLastLaunch = DateTime.MinValue;
        private System.Windows.Forms.Timer RejoinTimer;

        private readonly List<long> RejoinIds = new List<long>();
        private readonly Dictionary<long, string> RejoinStatus = new Dictionary<long, string>();
        private readonly Dictionary<long, DateTime> RejoinLast = new Dictionary<long, DateTime>();
        private long RejoinPlace;
        private string RejoinJob = string.Empty;
        private bool RejoinBusy;

        private void BuildSimpleMode()
        {
            // Everything here still exists and keeps working from the right-click menu and the sidebar; it is only taken off the front page.
            foreach (Control hidden in new Control[] { JoinServer, UserID, Follow, SaveToAccount, ShuffleIcon, HistoryIcon, Alias, SetAlias, DescriptionBox, SetDescription, OpenBrowser })
                hidden.Visible = false;

            GameCard.Title = "เริ่มเกม";
            GameCard.Subtitle = "ใส่ Place ID เลือกบัญชี แล้วกด เริ่ม  •  บัญชีไหนหลุด จะเข้าเกมให้ใหม่เอง";
            AccountsCard.Subtitle = "ติ๊กบัญชีที่ต้องการใช้งาน  •  แต่ละบัญชีเข้าคนละเกม/เซิร์ฟได้: กด ＋ ตั้งเกม / ＋ ใส่ลิงก์เซิร์ฟส่วนตัว ในแถวของบัญชี แล้ววางลิงก์";

            StartButton = new Button { Name = "StartButton", Parent = GameCard };
            StartButton.Click += StartRejoin_Click;
            ButtonSkin.Apply(StartButton, ButtonLook.Gold, "▶  เริ่ม", 10.5f);

            StopButton = new Button { Name = "StopButton", Parent = GameCard, Enabled = false };
            StopButton.Click += (s, e) => StopRejoin("หยุดแล้ว");
            ButtonSkin.Apply(StopButton, ButtonLook.Ghost, "■  หยุด", 10f);

            SelectAllButton = new Button { Name = "SelectAllButton", Parent = AccountsCard };
            SelectAllButton.Click += (s, e) =>
            {
                bool all = AccountsList.Count > 0 && AccountsList.All(a => CheckedIds.Contains(a.UserID));

                CheckedIds.Clear();

                if (!all)
                    foreach (Account account in AccountsList) CheckedIds.Add(account.UserID);

                SaveChecked();
                AccountsView.BuildList(true);
                UpdateSelectAllText();
            };
            ButtonSkin.Apply(SelectAllButton, ButtonLook.Ghost, "ติ๊กทั้งหมด");

            SaveTooltip.SetToolTip(StartButton, "เปิด Roblox ด้วยบัญชีที่เลือก แล้วคอยเข้าเกมให้ใหม่ทุกครั้งที่หลุด");
            SaveTooltip.SetToolTip(StopButton, "เลิกเข้าเกมให้ใหม่ (ไม่ปิดเกมที่เปิดอยู่)");
            SaveTooltip.SetToolTip(SelectAllButton, "ติ๊กทุกบัญชี กดอีกครั้งเพื่อเอาติ๊กออกทั้งหมด");
            SaveTooltip.SetToolTip(JobID, "ไม่ต้องใส่ก็ได้ วางลิงก์เซิร์ฟเวอร์ส่วนตัวถ้าอยากให้ทุกบัญชีเข้าเซิร์ฟเวอร์เดียวกัน");

            StatusColumn = new OLVColumn("สถานะ", string.Empty)
            {
                Width = S(210),
                IsEditable = false,
                Sortable = false,
                AspectGetter = model => model is Account account && RejoinStatus.TryGetValue(account.UserID, out string status) ? status : "พร้อม"
            };

            PlaceColumn = new OLVColumn("เกมของบัญชี (คลิกเพื่อตั้ง)", string.Empty)
            {
                Width = S(200),
                IsEditable = true, // ดับเบิลคลิกแล้ววางลิงก์เกม/ลิงก์เซิร์ฟ = ตั้งเกมเฉพาะบัญชีนี้
                Sortable = false,
                AspectPutter = (model, value) => { if (model is Account account) ApplyTargetInput(account, value as string, false); },
                AspectGetter = model => model is Account account && (RejoinIds.Contains(account.UserID) || HasOwnTarget(account)) ? TargetOf(account).Place.ToString() : string.Empty
            };

            JobColumn = new OLVColumn("เซิร์ฟส่วนตัว (คลิกเพื่อตั้ง)", string.Empty)
            {
                Width = S(210),
                IsEditable = true,
                Sortable = false,
                AspectPutter = (model, value) => { if (model is Account account) ApplyTargetInput(account, value as string, true); },
                AspectGetter = model =>
                {
                    if (!(model is Account account) || !(RejoinIds.Contains(account.UserID) || HasOwnTarget(account))) return string.Empty;

                    string job = TargetOf(account).Job;
                    bool isPrivate = job.IndexOf("privateServerLinkCode", StringComparison.OrdinalIgnoreCase) >= 0 || job.StartsWith("VIP:");

                    return $"เซิร์ฟส่วนตัว: {(isPrivate ? "✓" : "-")}  |  Job: {(isPrivate || job.Length == 0 ? "-" : (job.Length > 12 ? job.Substring(0, 12) + "…" : job))}";
                }
            };

            StatusColumn.Renderer = new StatusPillRenderer();

            Username.Text = "บัญชี";
            Username.Width = S(190);
            Description.Text = "หมายเหตุ";
            AccountAlias.IsVisible = false; // still editable from the right-click menu; the note column covers the same need here

            AccountsView.AllColumns.Insert(Math.Min(1, AccountsView.AllColumns.Count), StatusColumn);
            AccountsView.AllColumns.Insert(Math.Min(2, AccountsView.AllColumns.Count), PlaceColumn);
            AccountsView.AllColumns.Insert(Math.Min(3, AccountsView.AllColumns.Count), JobColumn);
            BuildUsageColumn();

            // tick boxes decide which accounts Start works on; they are remembered between runs
            if (General.Exists("CheckedAccounts"))
                foreach (string part in General.Get("CheckedAccounts").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    if (long.TryParse(part, out long id)) CheckedIds.Add(id);

            AccountsView.CheckBoxes = true;
            AccountsView.BooleanCheckStateGetter = model => model is Account account && CheckedIds.Contains(account.UserID);
            AccountsView.BooleanCheckStatePutter = (model, value) =>
            {
                if (model is Account account)
                {
                    if (value) CheckedIds.Add(account.UserID); else CheckedIds.Remove(account.UserID);

                    SaveChecked();
                }

                return value;
            };

            // กล่องติ๊กเล็กมาก คลิกพลาดไปโดนชื่อก็กลายเป็นแค่เลือกแถว ให้คลิกที่ชื่อบัญชีติ๊ก/เอาติ๊กออกได้ด้วย
            // (กด Ctrl/Shift ค้างไว้ = เลือกหลายแถวแบบเดิม ไม่ยุ่งกับติ๊ก)
            AccountsView.CellClick += (s, e) =>
            {
                if (e.Column != Username || !(e.Model is Account account) || e.HitTest?.HitTestLocation == HitTestLocation.CheckBox) return;
                if ((ModifierKeys & (Keys.Control | Keys.Shift)) != 0) return;

                if (!CheckedIds.Remove(account.UserID)) CheckedIds.Add(account.UserID);

                SaveChecked();
                AccountsView.RefreshObject(account);
            };

            AccountsView.RebuildColumns();

            // same left-to-right order as the reference: account, status, place, private / job, note
            OLVColumn[] order = { Username, StatusColumn, PlaceColumn, JobColumn, Description };

            for (int i = 0; i < order.Length; i++)
                if (order[i].ListView != null) order[i].DisplayIndex = i;

            BuildSettingsPage();
            BuildTools();
            BuildTargetMenu();
            BuildTargetEditing();
            UpdateSelectAllText();

            RejoinTimer = new System.Windows.Forms.Timer { Interval = Setting("RejoinCheckSeconds", 10, 3) * 1000 };
            RejoinTimer.Tick += (s, e) => RejoinTick();
        }

        private void LayoutSimple()
        {
            int pad = S(22), gap = S(12);
            int width = Math.Max(S(600), ContentPanel.ClientSize.Width - pad * 2);
            int height = ContentPanel.ClientSize.Height;

            if (SettingsPage != null && SettingsPage.Visible) LayoutSettingsPage();

            ArgumentsB.SetBounds(pad + width - S(30), S(18), S(30), S(30));

            int statY = S(90), statH = S(64), statW = (width - gap * 2) / 3;

            TotalStat.SetBounds(pad, statY, statW, statH);
            SelectedStat.SetBounds(pad + statW + gap, statY, statW, statH);
            RunningStat.SetBounds(pad + (statW + gap) * 2, statY, width - (statW + gap) * 2, statH);

            // Start card: two inputs, Start / Stop on the left, window tools on the right
            int gameY = statY + statH + gap, gameH = S(206), inner = S(16), btnH = S(36);

            GameCard.SetBounds(pad, gameY, width, gameH);

            int avail = width - inner * 2 - gap, placeW = (int)(avail * 0.34f), jobW = avail - placeW;
            int capY = S(56), boxY = S(74), btnY = S(110), toolY = S(156), toolH = S(32);

            Font capFont = PlaceIdCaptionFont ??= Palette.F(7.5f, FontStyle.Bold);
            Font thaiFont = ThaiCaptionFont ??= Palette.F(8.5f);

            GameCard.Captions.Clear();
            GameCard.Captions.Add(new Caption { Text = "เลขเกม (Place ID)", Location = new Point(inner, capY - S(3)), Font = thaiFont, Color = Palette.Muted });
            GameCard.Captions.Add(new Caption { Text = "ลิงก์เซิร์ฟเวอร์ส่วนตัว (ไม่ใส่ก็ได้)", Location = new Point(inner + placeW + gap, capY - S(3)), Font = thaiFont, Color = Palette.Muted });

            PlaceID.SetBounds(inner, boxY, placeW, PlaceID.Height);
            JobID.SetBounds(inner + placeW + gap, boxY, jobW, JobID.Height);
            CurrentPlace.SetBounds(width / 2, S(12), width / 2 - inner, S(24));

            StartButton.SetBounds(inner, btnY, S(150), btnH);
            StopButton.SetBounds(StartButton.Right + gap, btnY, S(104), btnH);

            CloseAllButton.SetBounds(width - inner - S(124), btnY, S(124), btnH);

            // second row: window and performance tools
            ArrangeButton.SetBounds(inner, toolY, S(108), toolH);
            AutoArrangeCheck.Location = new Point(ArrangeButton.Right + gap, toolY + (toolH - AutoArrangeCheck.Height) / 2);
            HideWindowsButton.SetBounds(AutoArrangeCheck.Right + gap * 2, toolY, S(156), toolH);
            SaverButton.SetBounds(HideWindowsButton.Right + gap, toolY, S(186), toolH);

            GameCard.Invalidate();

            // Accounts card: the list takes the whole width
            int accY = gameY + gameH + gap, accH = Math.Max(S(220), height - accY - pad);

            AccountsCard.SetBounds(pad, accY, width, accH);

            int listY = S(58), bottomY = accH - S(48), rowH = S(34);

            AccountsCard.Captions.Clear();
            AccountsView.SetBounds(inner, listY, width - inner * 2, bottomY - listY - gap);

            Add.SetBounds(inner, bottomY, S(140), rowH);
            CookieButton.SetBounds(Add.Right + gap, bottomY, S(150), rowH);
            SelectAllButton.SetBounds(CookieButton.Right + gap, bottomY, S(120), rowH);
            CheckButton.SetBounds(SelectAllButton.Right + gap, bottomY, S(100), rowH);
            Remove.SetBounds(width - inner - S(100), bottomY, S(100), rowH);

            DLChromiumLabel.AutoSize = false; // shown in place of the Add button while the browser downloads
            DLChromiumLabel.SetBounds(inner, bottomY, S(140), S(16));
            DownloadProgressBar.SetBounds(inner, bottomY + S(20), S(140), S(8));

            HideUsernamesCheckbox.Location = new Point(width - inner - HideUsernamesCheckbox.Width, S(18));
            SearchBox.SetBounds(HideUsernamesCheckbox.Left - gap - S(230), S(15), S(230), SearchBox.Height);

            AccountsCard.Invalidate();
        }

        private void StartRejoin_Click(object sender, EventArgs e)
        {
            if (!ResolveShareLinkInput()) return;

            List<Account> accounts = CheckedAccounts();
            bool hasPlace = TryParsePlaceInput(out long place);

            if (!hasPlace && (accounts.Count == 0 || !accounts.All(HasOwnTarget)))
            {
                MessageBox.Show(this, "ใส่ Place ID ของเกมก่อน\n\nดูได้จากลิงก์ roblox.com/games/<เลขนี้>/ หรือวางลิงก์เกมทั้งลิงก์ก็ได้", "ShiroNeko Rejoin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PlaceID.Focus();
                return;
            }

            if (accounts.Count == 0)
            {
                MessageBox.Show(this, "ติ๊กบัญชีในตารางก่อน\n\nติ๊กช่องหน้าชื่อบัญชี หรือกดปุ่ม \"เลือกทั้งหมด\"", "ShiroNeko Rejoin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (accounts.Count > 6 && !Utilities.YesNoPrompt("ShiroNeko Rejoin", $"จะเปิด Roblox {accounts.Count} หน้าต่างพร้อมกัน", "เครื่องอาจช้าหรือค้างถ้าแรมไม่พอ ต้องการเริ่มหรือไม่?")) return;

            if (hasPlace) PlaceID.Text = place.ToString();
            General.Set("SavedPlaceId", PlaceID.Text);
            General.Set("SavedPrivateServer", JobID.Text.Trim()); // จำลิงก์เซิร์ฟส่วนตัวไว้ เปิดโปรแกรมครั้งหน้าไม่ต้องวางใหม่ (ช่องว่าง = เซิร์ฟสาธารณะ)
            IniSettings.Save("RAMSettings.ini");

            CancelLaunching();

            RejoinPlace = place;
            RejoinJob = JobID.Text.Trim();

            PrepareNexus(accounts);
            RejoinUniverses.Clear();

            foreach (long target in accounts.Select(a => TargetOf(a).Place).Where(p => p > 0).Distinct())
                ResolveUniverse(target);
            RejoinStates.Clear();

            RejoinIds.Clear();
            RejoinStatus.Clear();
            RejoinLast.Clear();
            RejoinRestarts.Clear();

            foreach (Account account in accounts)
            {
                RejoinIds.Add(account.UserID);
                RejoinStatus[account.UserID] = "รอคิว";
            }

            StopButton.Enabled = true;
            ButtonSkin.Apply(StartButton, ButtonLook.Gold, "▶  เริ่มใหม่");
            AccountsView.RefreshObjects(accounts);

            RejoinLastLaunch = DateTime.MinValue;
            WebhookLastSummary = DateTime.Now; // สรุปครั้งแรกหลังเริ่มครบเวลาที่ตั้ง
            WebhookLastError.Clear();
            WebhookNotify($"▶️ เริ่มแล้ว {accounts.Count} บัญชี • {(accounts.Any(HasOwnTarget) ? "บางบัญชีใช้เกมของตัวเอง" : $"Place {place}")}", true);

            RejoinTimer.Interval = Setting("RejoinCheckSeconds", 10, 3) * 1000;
            RejoinTimer.Start();
            RejoinTick();
        }

        private static readonly Regex ShareLinkPattern = new Regex(@"roblox\.com/share\?code=([0-9a-zA-Z]+)[^\s]*type=Server", RegexOptions.IgnoreCase);

        /// <summary>
        /// ถ้าวางลิงก์แชร์แบบใหม่ (roblox.com/share?code=...&type=Server) ไว้ในช่องเลขเกมหรือช่องเซิร์ฟส่วนตัว
        /// จะถาม Roblox ให้แปลงเป็นเลขเกม + ลิงก์ privateServerLinkCode แบบเดิมที่ระบบเข้าเกมใช้ได้ คืน false ถ้าแปลงไม่สำเร็จ
        /// </summary>
        private bool ResolveShareLinkInput()
        {
            Match share = ShareLinkPattern.Match(JobID.Text);
            if (!share.Success) share = ShareLinkPattern.Match(PlaceID.Text);
            if (!share.Success) return true;

            Account account = CheckedAccounts().FirstOrDefault() ?? AccountsList.FirstOrDefault();

            if (account == null)
            {
                MessageBox.Show(this, "ต้องมีบัญชีอย่างน้อย 1 บัญชีเพื่อเปิดลิงก์แชร์", "ShiroNeko Rejoin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            Cursor = Cursors.WaitCursor;
            string error;
            long place;
            string linkCode;

            try { error = account.ResolveShareLink(share.Groups[1].Value, out place, out linkCode); }
            finally { Cursor = Cursors.Default; }

            if (error != null)
            {
                MessageBox.Show(this, "เปิดลิงก์แชร์เซิร์ฟส่วนตัวไม่ได้: " + error + "\n\nลองเปิดลิงก์ในเบราว์เซอร์ แล้วคัดลอกลิงก์ที่มี privateServerLinkCode= มาวางแทน", "ShiroNeko Rejoin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            PlaceID.Text = place.ToString();
            JobID.Text = $"https://www.roblox.com/games/{place}/server?privateServerLinkCode={linkCode}";
            return true;
        }

        /// <summary>Reads a whole-number setting from [General], falling back to the default when it is missing, unreadable or below the minimum.</summary>
        private static int Setting(string Key, int Default, int Minimum)
        {
            try { if (General.Exists(Key) && int.TryParse(General.Get(Key), out int value)) return Math.Max(Minimum, value); }
            catch { }

            return Default;
        }

        private Panel SettingsPage;
        private CardPanel TimingCard, TileCard, NexusCard;
        private CheckBox RequireNexusCheck;
        private Button NexusFileButton;
        private readonly List<NumericUpDown> SettingInputs = new List<NumericUpDown>();

        // In-app settings page with only the numbers that matter for Start / auto rejoin.
        private void BuildSettingsPage()
        {
            SettingsPage = new Panel { BackColor = Palette.Bg, Visible = false, AutoScroll = true }; // เลื่อนได้ เผื่อหน้าต่างเตี้ยกว่าการ์ดทั้งหมด
            ContentPanel.Controls.Add(SettingsPage);

            TimingCard = new CardPanel { Title = "จังหวะการทำงาน", Subtitle = "ค่าจะถูกใช้เมื่อกด เริ่ม", Parent = SettingsPage };
            TileCard = new CardPanel { Title = "ขนาดจอเล็ก", Subtitle = "ขนาดของแต่ละหน้าต่าง Roblox เมื่อกด จัดหน้าต่าง", Parent = SettingsPage };

            AddSetting(TimingCard, "RejoinCheckSeconds", 10, 3, 600);
            AddSetting(TimingCard, "RejoinGraceSeconds", 90, 20, 3600);
            AddSetting(TimingCard, "RejoinLaunchDelaySeconds", 20, 3, 600);
            AddSetting(TileCard, "ArrangeWidth", 400, 200, 3840);
            AddSetting(TileCard, "ArrangeHeight", 300, 150, 2160);
            AddSetting(TimingCard, "RejoinHungSeconds", 30, 10, 600);

            NexusCard = new CardPanel { Title = "Nexus (เช็กจากในเกม)", Subtitle = "ไม่บังคับ ใช้เมื่อมี executor ของตัวเอง จะรู้ทันทีว่าเกมค้าง หลุด หรือสคริปต์ไม่ทำงาน", Parent = SettingsPage };

            NexusFileButton = new Button { Name = "NexusFileButton", Parent = NexusCard };
            NexusFileButton.Click += SaveNexusFile_Click;
            ButtonSkin.Apply(NexusFileButton, ButtonLook.Gold, "บันทึกไฟล์ Nexus.lua", 10f);

            RequireNexusCheck = new CheckBox { Name = "RequireNexusCheck", Parent = NexusCard, AutoSize = true, Font = Palette.F(9.25f), BackColor = Color.Transparent, ForeColor = Palette.Text, Text = "เข้าเกมใหม่ถ้าสคริปต์ไม่เชื่อมต่อเข้ามา", Checked = General.Exists("RejoinRequireNexus") && General.Get<bool>("RejoinRequireNexus") };
            RequireNexusCheck.CheckedChanged += (s, e) => { General.Set("RejoinRequireNexus", RequireNexusCheck.Checked ? "true" : "false"); IniSettings.Save("RAMSettings.ini"); };
            ModernSkin.Apply(RequireNexusCheck);

            SaveTooltip.SetToolTip(RequireNexusCheck, "เปิดเฉพาะเมื่อทุกบัญชีรัน Nexus.lua ไม่งั้นบัญชีที่ไม่มีสคริปต์จะถูกเปิดใหม่วนไปเรื่อย ๆ");

            RamCard = new CardPanel { Title = "จำกัดแรมต่อหน้าต่าง", Subtitle = "ใช้กับบัญชีที่กด เริ่ม ไว้ เมื่อ Roblox หน้าต่างไหนใช้แรมเกินที่ตั้ง จะล้างแรมหรือออกแล้วเข้าเกมใหม่ให้", Parent = SettingsPage };

            AddSetting(RamCard, "RamLimitMB", 6000, 0, 32000); // SettingInputs[6]

            RamModeBox = new ComboBox { Name = "RamModeBox", Parent = RamCard, DropDownStyle = ComboBoxStyle.DropDownList, Font = Palette.F(10f) };
            RamModeBox.Items.AddRange(new object[] { "ปิด (ไม่เช็กแรม)", "ล้างแรมอย่างเดียว", "ออกแล้วเข้าเกมใหม่ทันที", "ล้างแรมก่อน ถ้ายังเกินค่อยเข้าเกมใหม่ (แนะนำ)" });
            RamModeBox.SelectedIndex = Math.Min(RamModeBox.Items.Count - 1, Setting("RamLimitMode", RamTrimThenRestart, 0));
            RamModeBox.SelectedIndexChanged += (s, e) => { General.Set("RamLimitMode", RamModeBox.SelectedIndex.ToString()); IniSettings.Save("RAMSettings.ini"); };
            ModernSkin.Apply(RamModeBox);

            SaveTooltip.SetToolTip(SettingInputs[6], "แรมสูงสุดต่อ Roblox 1 หน้าต่าง (MB) เช่น 3000 = 3 GB ใส่ 0 = ไม่เช็ก\nเริ่มเช็กหลังเปิดเกมไปแล้ว 1 นาที");
            SaveTooltip.SetToolTip(RamModeBox,
                "ล้างแรม = สั่ง Windows ย้ายข้อมูลที่เกมไม่ได้ใช้ออกจากแรม เกมไม่หลุด (ทำได้ไม่เกินทุก 2 นาที)\n" +
                "ออกแล้วเข้าใหม่ = ปิดหน้าต่างนั้นแล้วเข้าเกมเดิมใหม่ แรมกลับมาเริ่มต้น\n" +
                "แบบแนะนำ = ล้างก่อน ถ้าผ่านไป 30 วินาทีแรมยังเกินอยู่ (เกมใช้จริง ล้างไม่ลง) ค่อยออกแล้วเข้าใหม่");

            VersionCard = new CardPanel { Title = "เวอร์ชัน Roblox", Subtitle = "เลือกเวอร์ชันที่ใช้เปิดเกม ล็อกไว้ให้ตรงกับที่ตัวฉีด/executor รองรับ", Parent = SettingsPage };

            VersionBox = new ComboBox { Name = "VersionBox", Parent = VersionCard, DropDownStyle = ComboBoxStyle.DropDownList, Font = Palette.F(10f) };
            VersionBox.SelectedIndexChanged += (s, e) =>
            {
                if (FillingVersions || VersionBox.SelectedItem == null) return;
                RobloxClient.PinnedVersion = VersionBox.SelectedIndex == 0 ? string.Empty : ((VersionChoice)VersionBox.SelectedItem).Name;
            };
            ModernSkin.Apply(VersionBox);

            VersionRefreshButton = new Button { Name = "VersionRefreshButton", Parent = VersionCard };
            VersionRefreshButton.Click += (s, e) => FillVersions();
            ButtonSkin.Apply(VersionRefreshButton, ButtonLook.Ghost, "ค้นหาใหม่");

            SaveTooltip.SetToolTip(VersionBox, "อัตโนมัติ = ใช้ตัวที่ Windows ลงทะเบียนไว้ ถ้าไม่มีจะใช้ตัวที่ใหม่สุด\nเลือกเวอร์ชัน = ใช้ตัวนี้เสมอ แม้ Roblox จะลงเวอร์ชันใหม่เพิ่ม");
            SaveTooltip.SetToolTip(VersionRefreshButton, "ค้นหาโฟลเดอร์เวอร์ชัน Roblox ในเครื่องใหม่อีกครั้ง");

            BuildWebhookCard(); // ต้องอยู่หลัง AddSetting ของการ์ดแรม เพราะใช้ SettingInputs[7]
            AddSetting(TimingCard, "RejoinNexusLostSeconds", 120, 15, 1800); // SettingInputs[8]
            SaveTooltip.SetToolTip(SettingInputs[8], "Nexus หลุดได้ไม่กี่วินาทีตอนวาปข้ามโลกหรือเข้า/ออก raid\nถ้าหลุดนานกว่านี้ (และหน้าต่าง Roblox ยังเปิดอยู่) ค่อยปิดแล้วเข้าเกมใหม่\nเกมปิดหรือค้างยังเข้าใหม่ตามปกติ");
            AddSetting(TimingCard, "RejoinMaxRestarts", 5, 0, 100); // SettingInputs[9]
            SaveTooltip.SetToolTip(SettingInputs[9], $"ถ้าบัญชีไหนต้องเปิดใหม่ (พัง หลุด ค้าง เปิดไม่ขึ้น) ครบเท่านี้ภายใน {BreakerWindowMinutes} นาที จะหยุดเปิดบัญชีนั้น\nกันวนเปิดไม่จบตอนโดนแบนหรือคุกกี้หมดอายุ  ใส่ 0 = ไม่จำกัด");
            FillVersions();
        }

        private CardPanel VersionCard, RamCard;
        private ComboBox RamModeBox;
        private ComboBox VersionBox;
        private Button VersionRefreshButton;
        private bool FillingVersions;

        private class VersionChoice
        {
            public string Name, Text;
            public override string ToString() => Text;
        }

        /// <summary>ใส่รายการเวอร์ชัน Roblox ที่ติดตั้งอยู่ลงในกล่องเลือก และเลือกตัวที่ล็อกไว้</summary>
        private void FillVersions()
        {
            FillingVersions = true;
            VersionBox.Items.Clear();
            VersionBox.Items.Add(new VersionChoice { Name = string.Empty, Text = "อัตโนมัติ" });

            string pinned = RobloxClient.PinnedVersion;
            int select = 0;

            foreach (DirectoryInfo folder in RobloxClient.InstalledVersions())
            {
                DateTime date = File.GetLastWriteTime(Path.Combine(folder.FullName, RobloxClient.PlayerExe));
                string where = folder.FullName.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), StringComparison.OrdinalIgnoreCase) ? "AppData" : "Program Files";

                if (folder.Name.Equals(pinned, StringComparison.OrdinalIgnoreCase)) select = VersionBox.Items.Count;
                VersionBox.Items.Add(new VersionChoice { Name = folder.Name, Text = $"{folder.Name}   ({where}, {date:dd/MM/yyyy HH:mm})" });
            }

            if (pinned.Length > 0 && select == 0) // ล็อกไว้แต่หาไม่เจอ ยังแสดงให้เห็นว่าล็อกตัวไหนไว้
            {
                select = VersionBox.Items.Count;
                VersionBox.Items.Add(new VersionChoice { Name = pinned, Text = $"{pinned}   (ไม่พบในเครื่อง!)" });
            }

            VersionBox.SelectedIndex = select;
            FillingVersions = false;
        }

        private void AddSetting(CardPanel Card, string Key, int Default, int Minimum, int Maximum)
        {
            NumericUpDown input = new NumericUpDown
            {
                Parent = Card, Tag = Key, Minimum = Minimum, Maximum = Maximum, Value = Math.Min(Maximum, Setting(Key, Default, Minimum)),
                Font = Palette.F(11f), BackColor = Palette.Input, ForeColor = Palette.Text, BorderStyle = BorderStyle.FixedSingle
            };

            input.ValueChanged += (s, e) =>
            {
                General.Set(Key, ((int)input.Value).ToString());
                IniSettings.Save("RAMSettings.ini");

                if (Key == "RejoinCheckSeconds" && RejoinTimer != null) RejoinTimer.Interval = (int)input.Value * 1000;
                if (Key.StartsWith("Arrange") && AutoArrangeCheck != null && AutoArrangeCheck.Checked) ArrangeRobloxWindows(true);
            };

            SettingInputs.Add(input);
        }

        private void ShowPage(bool Settings)
        {
            HomeNav.Active = !Settings;
            SettingsNav.Active = Settings;
            HomeNav.Invalidate();
            SettingsNav.Invalidate();

            PageTitle = Settings ? "ตั้งค่าการทำงาน" : "หน้าแรก";
            PageSubtitle = Settings ? "กำหนดเวลาตรวจสอบและการเปิดเกมจากหน้านี้" : "จัดการบัญชี Roblox ได้จากหน้านี้";

            SettingsPage.Visible = Settings;
            if (Settings) SettingsPage.BringToFront();

            LayoutContent();
            ContentPanel.Invalidate();
        }

        private void LayoutSettingsPage()
        {
            int pad = S(22), gap = S(12), inner = S(16);
            int top = S(90), width = Math.Max(S(600), ContentPanel.ClientSize.Width - pad * 2);

            SettingsPage.SetBounds(0, top, ContentPanel.ClientSize.Width, Math.Max(0, ContentPanel.ClientSize.Height - top));

            Font caption = ThaiCaptionFont ??= Palette.F(8.5f);
            int column = (width - inner * 2 - gap) / 2, boxH = SettingInputs[0].Height;

            TimingCard.SetBounds(pad, 0, width, S(64) + (boxH + S(34)) * 3 + S(56));
            TimingCard.Captions.Clear();

            string[] labels = { "ตรวจสอบสถานะทุก (วินาที)", "รอเข้าเกมก่อนนับว่าหลุด (วินาที)", "หน่วงก่อนเปิดบัญชีถัดไป (วินาที)", "เกมค้างนานเท่านี้ให้ปิดแล้วเข้าใหม่ (วินาที)", "Nexus หลุดนานเท่านี้ค่อยเข้าใหม่ (วินาที)", $"พังเกินกี่ครั้งใน {BreakerWindowMinutes} นาทีให้หยุดบัญชีนั้น (0 = ไม่จำกัด)" };
            int[] inputs = { 0, 1, 2, 5, 8, 9 };

            for (int i = 0; i < inputs.Length; i++)
            {
                int x = inner + (i % 2) * (column + gap), y = S(60) + (i / 2) * (boxH + S(34));

                TimingCard.Captions.Add(new Caption { Text = labels[i], Location = new Point(x, y), Font = caption, Color = Palette.Muted });
                SettingInputs[inputs[i]].SetBounds(x, y + S(20), column, boxH);
            }

            TimingCard.Captions.Add(new Caption { Text = "✦  ถ้าบัญชีไหนไม่อยู่ในเกม ระบบจะเข้าเกมให้ใหม่หลังการตรวจสอบรอบถัดไป", Location = new Point(inner, TimingCard.Height - S(36)), Font = caption, Color = Palette.Gold });
            TimingCard.Invalidate();

            TileCard.SetBounds(pad, TimingCard.Bottom + gap, width, S(64) + boxH + S(40));
            TileCard.Captions.Clear();

            string[] tileLabels = { "กว้าง (พิกเซล)", "สูง (พิกเซล)" };

            for (int i = 0; i < 2; i++)
            {
                int x = inner + i * (column + gap);

                TileCard.Captions.Add(new Caption { Text = tileLabels[i], Location = new Point(x, S(60)), Font = caption, Color = Palette.Muted });
                SettingInputs[3 + i].SetBounds(x, S(80), column, boxH);
            }

            TileCard.Invalidate();

            RamCard.SetBounds(pad, TileCard.Bottom + gap, width, S(64) + boxH + S(40));
            RamCard.Captions.Clear();
            RamCard.Captions.Add(new Caption { Text = "แรมสูงสุดต่อหน้าต่าง (MB)", Location = new Point(inner, S(60)), Font = caption, Color = Palette.Muted });
            RamCard.Captions.Add(new Caption { Text = "เมื่อเกิน ให้ทำอะไร", Location = new Point(inner + column + gap, S(60)), Font = caption, Color = Palette.Muted });
            SettingInputs[6].SetBounds(inner, S(80), column, boxH);
            RamModeBox.SetBounds(inner + column + gap, S(80) + (boxH - RamModeBox.Height) / 2, column, RamModeBox.Height);
            RamCard.Invalidate();

            VersionCard.SetBounds(pad, RamCard.Bottom + gap, width, S(64) + S(36) + S(20));
            VersionRefreshButton.SetBounds(width - inner - S(110), S(62), S(110), S(34));
            VersionBox.SetBounds(inner, S(62) + (S(34) - VersionBox.Height) / 2, VersionRefreshButton.Left - inner - gap, VersionBox.Height);
            VersionCard.Invalidate();

            NexusCard.SetBounds(pad, VersionCard.Bottom + gap, width, S(196));
            NexusCard.Captions.Clear();

            string[] steps =
            {
                "1. กด บันทึกไฟล์ Nexus.lua แล้วโฟลเดอร์จะเปิดขึ้นพร้อมไฟล์",
                "2. คัดลอก Nexus.lua ไปวางในโฟลเดอร์ autoexec ของ executor ที่คุณใช้",
                "3. กด เริ่ม ตามปกติ เมื่อเกมเปิดและสคริปต์ทำงาน สถานะจะเป็น \"● เชื่อมต่อแล้ว (Nexus)\""
            };

            for (int i = 0; i < steps.Length; i++)
                NexusCard.Captions.Add(new Caption { Text = steps[i], Location = new Point(inner, S(58) + i * S(22)), Font = caption, Color = Palette.Text });

            NexusFileButton.SetBounds(inner, S(140), S(210), S(36));
            RequireNexusCheck.Location = new Point(NexusFileButton.Right + gap * 2, S(140) + (S(36) - RequireNexusCheck.Height) / 2);
            NexusCard.Invalidate();

            LayoutWebhookCard(NexusCard.Bottom + gap, width, inner, gap, column, boxH, caption);
            SettingsPage.AutoScrollMargin = new Size(0, pad); // เว้นที่ใต้การ์ดล่างสุดตอนเลื่อนลงสุด
        }

        /// <summary>Puts a tool window in the middle of the main window, kept inside the screen.</summary>
        internal void CenterOver(Form form)
        {
            if (form == null || form.IsDisposed) return;

            Rectangle screen = Screen.FromControl(this).WorkingArea;
            int x = Left + (Width - form.Width) / 2, y = Top + (Height - form.Height) / 2;

            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(Math.Max(screen.Left, Math.Min(x, screen.Right - form.Width)), Math.Max(screen.Top, Math.Min(y, screen.Bottom - form.Height)));
        }

        private readonly HashSet<Form> CenteredForms = new HashSet<Form>();

        /// <summary>The original windows opened wherever the old layout put them (beside or below the main window). Open them centered instead.</summary>
        private void CenterNewWindows()
        {
            foreach (Form form in Application.OpenForms.Cast<Form>().ToList())
            {
                if (form == this || form.IsDisposed || !CenteredForms.Add(form)) continue;

                void Center()
                {
                    if (!form.Visible || form.WindowState != FormWindowState.Normal) return;

                    Rectangle screen = Screen.FromControl(this).WorkingArea;
                    int x = Left + (Width - form.Width) / 2, y = Top + (Height - form.Height) / 2;

                    form.Location = new Point(Math.Max(screen.Left, Math.Min(x, screen.Right - form.Width)), Math.Max(screen.Top, Math.Min(y, screen.Bottom - form.Height)));
                }

                // the click handlers set Top/Left right after Show(), so center once they are done
                form.VisibleChanged += (s, e) => { if (form.Visible && IsHandleCreated) BeginInvoke((Action)Center); };
                form.Disposed += (s, e) => CenteredForms.Remove(form);

                Center();
            }
        }

        private void StopRejoin(string Status)
        {
            RejoinTimer.Stop();
            CancelLaunching();

            if (RejoinIds.Count > 0)
            {
                WebhookNotify($"⏹️ {Status} ({RejoinIds.Count} บัญชี)", true);
                WebhookFlush();
            }

            foreach (long id in RejoinIds)
                RejoinStatus[id] = Status;

            RejoinIds.Clear();
            StopButton.Enabled = false;
            ButtonSkin.Apply(StartButton, ButtonLook.Gold, "▶  เริ่ม");
            AccountsView.BuildList(true);
        }

        private class RejoinState
        {
            public DateTime Launched = DateTime.MinValue;
            public bool EverLaunched, ProcessSeen, NexusSeen;
            public DateTime NexusLostSince = DateTime.MinValue;
            public DateTime HungSince = DateTime.MinValue, DisconnectSince = DateTime.MinValue, TrimmedAt = DateTime.MinValue;
            public string LogFile, LastStage;
        }

        // Crash breaker: เวลาที่แต่ละบัญชีต้องเปิดใหม่ (เพราะพัง/หลุด/เปิดไม่ขึ้น) นับเฉพาะในช่วง BreakerWindowMinutes ล่าสุด
        private const int BreakerWindowMinutes = 15;
        private const string OfflineStatus = "เน็ตหลุด รอเชื่อมต่อ...";
        private readonly Dictionary<long, List<DateTime>> RejoinRestarts = new Dictionary<long, List<DateTime>>();

        private List<DateTime> RecentRestarts(long id)
        {
            if (!RejoinRestarts.TryGetValue(id, out List<DateTime> times)) RejoinRestarts[id] = times = new List<DateTime>();

            times.RemoveAll(t => (DateTime.Now - t).TotalMinutes > BreakerWindowMinutes);
            return times;
        }

        private void RecordRestart(long id) => RecentRestarts(id).Add(DateTime.Now);

        /// <summary>True when this account already had RejoinMaxRestarts restarts inside the window, so launching it again would only loop. 0 = no limit.</summary>
        private bool BreakerTripped(long id, out int restarts)
        {
            restarts = RecentRestarts(id).Count;
            int max = Setting("RejoinMaxRestarts", 5, 0);

            return max > 0 && restarts >= max;
        }

        private readonly Dictionary<long, RejoinState> RejoinStates = new Dictionary<long, RejoinState>();
        private readonly Dictionary<int, string> TrackerByPid = new Dictionary<int, string>();
        private readonly Dictionary<long, long> RejoinUniverses = new Dictionary<long, long>(); // place -> universe ของแต่ละเกมที่กำลังเล่น

        private static readonly Regex DisconnectPattern = new Regex(@"Disconnection Notification|Sending disconnect with reason|Disconnect(?:ed)? from game|Lost connection|Connection lost|Error ?Code[ :=]+(\d{3})", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex StagePattern = new Regex(@"\[FLog::SingleSurfaceApp\] setStage: \(stage:(\w+)\)", RegexOptions.Compiled);
        private static readonly Regex JoinPattern = new Regex(@"game_join_loadtime|Joining game", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>Roblox clients by the browser tracker id this app put on their command line, so each one can be tied to an account.</summary>
        private Dictionary<string, Process> MapRobloxProcesses(List<Process> All)
        {
            Dictionary<string, Process> map = new Dictionary<string, Process>();

            foreach (Process process in Process.GetProcessesByName("RobloxPlayerBeta"))
            {
                All.Add(process);

                try
                {
                    if (!TrackerByPid.TryGetValue(process.Id, out string tracker))
                    {
                        Match match = Regex.Match(process.GetCommandLine() ?? string.Empty, @"browsertrackerid:(\d+)|-b (\d+)", RegexOptions.IgnoreCase);

                        tracker = match.Success ? (match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value) : string.Empty;
                        TrackerByPid[process.Id] = tracker;
                    }

                    if (tracker.Length > 0) map[tracker] = process;
                }
                catch { }
            }

            foreach (int gone in TrackerByPid.Keys.Where(pid => All.All(x => x.Id != pid)).ToList())
                TrackerByPid.Remove(gone);

            return map;
        }

        /// <summary>Looks in the Roblox client log of this account for a disconnect that was not followed by a new join. Returns a short reason or null.</summary>
        private string CheckClientLog(Account account, RejoinState state)
        {
            try
            {
                if (state.LogFile == null || !File.Exists(state.LogFile))
                {
                    state.LogFile = null;

                    string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Roblox", "logs");

                    if (!Directory.Exists(folder)) return null;

                    // userid only shows up once the client got into a game; browserid is written at startup, so a client
                    // that never joined (and went straight back to the Home page) can still be found
                    string browser = string.IsNullOrEmpty(account.BrowserTrackerID) ? null : $"browserid={account.BrowserTrackerID}";

                    foreach (FileInfo file in new DirectoryInfo(folder).GetFiles("*_Player_*_last.log").Where(f => f.LastWriteTime >= state.Launched.AddSeconds(-5) && f.CreationTime >= state.Launched.AddSeconds(-30)).OrderByDescending(f => f.LastWriteTime).Take(40))
                    {
                        string head = ReadLogPart(file.FullName, 0, 768 * 1024);

                        if (head.Contains($"userid:{account.UserID},") || (browser != null && head.Contains(browser)))
                        {
                            state.LogFile = file.FullName;
                            break;
                        }
                    }

                    if (state.LogFile == null) return null;
                }

                long length = new FileInfo(state.LogFile).Length;
                string tail = ReadLogPart(state.LogFile, Math.Max(0, length - 96 * 1024), 96 * 1024);

                // new Roblox client: leaving or failing a game does not close the window, it goes back to the app's Home page
                Match stage = StagePattern.Matches(tail).Cast<Match>().LastOrDefault();

                if (stage != null) state.LastStage = stage.Groups[1].Value; // remembered, the line may scroll out of the tail later

                if (state.LastStage == "LuaApp" || state.LastStage == "InitializedLuaApp") return "กลับหน้าหลัก ไม่อยู่ในเกม";

                Match disconnect = DisconnectPattern.Matches(tail).Cast<Match>().LastOrDefault();

                if (disconnect == null) return null;

                Match join = JoinPattern.Matches(tail).Cast<Match>().LastOrDefault();

                if (join != null && join.Index > disconnect.Index) return null; // teleported or rejoined on its own

                return disconnect.Groups[1].Success ? $"รหัส {disconnect.Groups[1].Value}" : "ตัดการเชื่อมต่อ";
            }
            catch { return null; }
        }

        private static string ReadLogPart(string FileName, long Offset, int Count)
        {
            using FileStream stream = new FileStream(FileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);

            stream.Seek(Math.Min(Offset, stream.Length), SeekOrigin.Begin);

            byte[] buffer = new byte[(int)Math.Min(Count, stream.Length - stream.Position)];
            int read = stream.Read(buffer, 0, buffer.Length);

            return System.Text.Encoding.UTF8.GetString(buffer, 0, read);
        }

        private Nexus.ControlledAccount NexusOf(Account account) => ControlForm?.Accounts.FirstOrDefault(x => x.LinkedAccount == account);

        /// <summary>Why this account has to be launched again, or null when it looks fine. Label gets the text to show while it is fine.</summary>
        private string FindProblem(Account account, RejoinState state, Process process, int grace, out string label)
        {
            double since = (DateTime.Now - state.Launched).TotalSeconds;
            label = "กำลังเข้าเกม...";

            // 1. the client itself: gone, showing an error box, or frozen
            if (process != null)
            {
                state.ProcessSeen = true;

                string title = string.Empty;
                bool responding = true;

                try { title = process.MainWindowTitle; responding = process.Responding; } catch { }

                if (title.Length > 0 && title != "Roblox" && since > 10) return $"ผิดพลาด (หน้าต่าง): {title}";

                if (!responding)
                {
                    if (state.HungSince == DateTime.MinValue) state.HungSince = DateTime.Now;
                    else if ((DateTime.Now - state.HungSince).TotalSeconds > Setting("RejoinHungSeconds", 30, 10)) return "เกมค้าง";
                }
                else
                    state.HungSince = DateTime.MinValue;

                string memory = CheckMemory(process, state, since);
                if (memory != null) return memory;
            }
            else if (state.ProcessSeen && since > 15)
                return "เกมปิด"; // only trusted once this client was actually seen, so an unknown command line format can never cause a relaunch loop

            // 2. the client's own log: kicked or disconnected and still sitting on the error screen
            if (process != null && since > 15)
            {
                string logged = CheckClientLog(account, state);

                if (logged == null) state.DisconnectSince = DateTime.MinValue;
                else if (state.DisconnectSince == DateTime.MinValue) state.DisconnectSince = DateTime.Now;
                else if ((DateTime.Now - state.DisconnectSince).TotalSeconds > 20) return $"หลุด ({logged})";
            }

            // 3. Nexus.lua running inside the game is the strongest signal there is
            Nexus.ControlledAccount nexus = NexusOf(account);

            if (nexus != null && nexus.Status == AccountStatus.Online)
            {
                state.NexusSeen = true;
                state.NexusLostSince = DateTime.MinValue;

                if ((DateTime.Now - nexus.LastPing).TotalSeconds > 45) return "Nexus ไม่ตอบ";

                label = "● เชื่อมต่อแล้ว (Nexus)";
                return null;
            }

            // Nexus หลุดชั่วคราวเป็นเรื่องปกติตอนวาปข้ามโลก/เข้าออก raid (เกมย้ายเซิร์ฟ สคริปต์ตัดแล้วรันใหม่ในเซิร์ฟถัดไป)
            // จึงนับเวลาจากตอนที่หลุด ไม่ใช่จากตอนเปิดเกม และระหว่างรอจะไม่ใช้สถานะออนไลน์ของ Roblox มาตัดสิน
            if (state.NexusSeen && process != null)
            {
                if (state.NexusLostSince == DateTime.MinValue) state.NexusLostSince = DateTime.Now;

                int wait = Setting("RejoinNexusLostSeconds", 120, 15);
                double lost = (DateTime.Now - state.NexusLostSince).TotalSeconds;

                if (lost > wait) return "Nexus หลุด";

                label = $"Nexus หลุด รอต่อกลับ ({Math.Max(0, (int)(wait - lost))} วิ)";
                return null;
            }

            if (General.Exists("RejoinRequireNexus") && General.Get<bool>("RejoinRequireNexus") && since > grace) return "สคริปต์ไม่เชื่อมต่อ";

            // 4. what Roblox itself reports, only when it was read recently: a failed presence request must not look like "left the game"
            if (!(Presence.UpdatedAt.TryGetValue(account.UserID, out DateTime presenceAt) && (DateTime.Now - presenceAt).TotalSeconds < 60))
            {
                if (process == null) return since > grace ? "ไม่พบหน้าต่างเกม" : null;

                label = "● เปิดเกมอยู่ (เช็กสถานะ Roblox ไม่ได้)";
                return null;
            }

            UserPresence presence = account.Presence;

            if (presence?.userPresenceType == UserPresenceType.InGame)
            {
                if (RejoinUniverses.TryGetValue(TargetOf(account).Place, out long expected) && expected > 0 && presence.universeId is long universe && universe != expected && since > grace) return "อยู่ผิดเกม";

                label = "● อยู่ในเกม";
                return null;
            }

            return since > grace ? "หลุดจากเกม" : null;
        }

        // โหมดจำกัดแรม (ค่า RamLimitMode ใน RAMSettings.ini)
        private const int RamOff = 0, RamTrimOnly = 1, RamRestart = 2, RamTrimThenRestart = 3;

        /// <summary>
        /// เช็กแรมของ Roblox หน้าต่างนี้ (ตัวเลขเดียวกับคอลัมน์ Memory ใน Task Manager โดยประมาณ)
        /// ถ้าเกินที่ตั้ง: ล้างแรม (ย้ายข้อมูลที่ไม่ได้ใช้ออกจากแรม) หรือคืนเหตุผลให้ลูป rejoin ปิดแล้วเข้าเกมใหม่
        /// </summary>
        private string CheckMemory(Process process, RejoinState state, double since)
        {
            int limit = Setting("RamLimitMB", 6000, 0), mode = Setting("RamLimitMode", RamTrimThenRestart, 0);

            if (mode == RamOff || limit <= 0 || since < 60) return null; // ช่วงกำลังโหลดเกมแรมพุ่งได้ ไม่นับ

            long mb;
            try { process.Refresh(); mb = process.WorkingSet64 / 1024 / 1024; }
            catch { return null; }

            if (mb <= limit) return null;

            double sinceTrim = state.TrimmedAt == DateTime.MinValue ? double.MaxValue : (DateTime.Now - state.TrimmedAt).TotalSeconds;

            // ล้างไปแล้ว 30-120 วินาทีก่อน แต่แรมกลับขึ้นมาเกินอีก = เกมใช้แรมจริงขนาดนั้น ล้างไม่ช่วย ต้องเข้าใหม่
            if (mode == RamRestart || (mode == RamTrimThenRestart && sinceTrim >= 30 && sinceTrim < 120))
                return $"แรมเกิน ({mb / 1024.0:0.0} GB)";

            if ((mode == RamTrimOnly || mode == RamTrimThenRestart) && sinceTrim >= 120) // ล้างได้ไม่เกินทุก 2 นาที
            {
                try { EmptyWorkingSet(process.Handle); } catch { }

                state.TrimmedAt = DateTime.Now;
                Program.Logger.Info($"Rejoin: trimmed memory of process {process.Id} ({mb} MB > {limit} MB)");
            }

            return null;
        }

        private async void RejoinTick()
        {
            if (RejoinBusy || RejoinIds.Count == 0) return;

            RejoinBusy = true;

            List<Process> processes = new List<Process>();

            try
            {
                long[] ids = RejoinIds.ToArray();

                // No internet: nothing can be checked or launched, and hammering the launcher only stacks up broken clients.
                if (!Utilities.IsConnectedToInternet())
                {
                    foreach (long id in ids) RejoinStatus[id] = OfflineStatus;

                    AccountsView.RefreshObjects(AccountsList.Where(a => RejoinStatus.ContainsKey(a.UserID)).ToList());
                    return;
                }

                try { await Presence.UpdatePresence(ids); }
                catch (Exception x) { Program.Logger.Error($"Rejoin: presence update failed: {x.Message}"); }

                Dictionary<string, Process> byTracker = MapRobloxProcesses(processes);

                int grace = Setting("RejoinGraceSeconds", 90, 20), launchDelay = Setting("RejoinLaunchDelaySeconds", 20, 3);
                bool launched = (DateTime.Now - RejoinLastLaunch).TotalSeconds < launchDelay; // keep the gap between two launches
                Dictionary<long, long> ramById = new Dictionary<long, long>(); // ใช้ในสรุป Webhook
                bool anyTripped = false;
                bool? reachable = null; // asked at most once per tick, and only when an account has to be launched

                foreach (long id in ids)
                {
                    if (!RejoinIds.Contains(id)) continue; // Stop was pressed while this tick was running

                    Account account = AccountsList.FirstOrDefault(a => a.UserID == id);

                    if (account == null) { RejoinIds.Remove(id); continue; }

                    if (!RejoinStates.TryGetValue(id, out RejoinState state)) RejoinStates[id] = state = new RejoinState();

                    Process process = null;

                    if (!string.IsNullOrEmpty(account.BrowserTrackerID)) byTracker.TryGetValue(account.BrowserTrackerID, out process);

                    if (process != null)
                        try { process.Refresh(); ramById[id] = process.WorkingSet64; } catch { }

                    string problem = null;

                    if (state.EverLaunched)
                    {
                        problem = FindProblem(account, state, process, grace, out string label);

                        if (problem == null)
                        {
                            if (label.StartsWith("●") || !RejoinStatus.TryGetValue(id, out string current) || !current.StartsWith("ผิดพลาด"))
                                RejoinStatus[id] = label;

                            continue;
                        }
                    }

                    if (reachable == null) reachable = await Utilities.IsRobloxReachable();

                    if (!RejoinIds.Contains(id)) continue; // Stop was pressed while waiting for the answer

                    if (reachable == false)
                    {
                        // เน็ตหลุดหรือ Roblox ล่ม: รอเฉย ๆ ไม่เปิดเกม และล้างตัวนับ เพราะที่พังก่อนหน้านี้มาจากเน็ต ไม่ใช่จากบัญชี
                        RejoinRestarts.Remove(id);
                        RejoinStatus[id] = OfflineStatus;
                        continue;
                    }

                    if (problem != null && BreakerTripped(id, out int restarts))
                    {
                        // พังซ้ำเกินที่ตั้งในช่วงเวลาที่กำหนด (เช่น โดนแบน คุกกี้หมดอายุ เกมพังตลอด) เลิกเปิดบัญชีนี้ แทนที่จะวนเปิดไปเรื่อย ๆ
                        Program.Logger.Error($"Rejoin: giving up on {account.Username} after {restarts} restarts in {BreakerWindowMinutes} min: {problem}");
                        WebhookNotify($"⛔ **{account.Username}** พัง {restarts} ครั้งใน {BreakerWindowMinutes} นาที ({problem}) • หยุดเปิดบัญชีนี้แล้ว", true);

                        if (process != null)
                            try { process.Kill(); } catch { }

                        RejoinIds.Remove(id);
                        RejoinStatus[id] = $"หยุดแล้ว: พัง {restarts} ครั้งใน {BreakerWindowMinutes} นาที";
                        anyTripped = true;
                        continue;
                    }

                    if (launched)
                    {
                        RejoinStatus[id] = problem != null ? $"{problem} • รอคิวเข้าใหม่" : "รอคิว";
                        continue;
                    }

                    launched = true; // one launch at a time keeps the clients from starting on top of each other

                    bool counted = problem != null;

                    if (counted) RecordRestart(id);

                    if (problem != null)
                    {
                        Program.Logger.Info($"Rejoin: relaunching {account.Username}: {problem}");
                        WebhookNotify($"🔄 **{account.Username}** {problem} • กำลังเข้าเกมใหม่");
                    }

                    if (process != null)
                        try { process.Kill(); } catch { } // frozen client or leftover error box of this account

                    RejoinStates[id] = state = new RejoinState { Launched = DateTime.Now, EverLaunched = true };
                    RejoinLast[id] = RejoinLastLaunch = DateTime.Now;
                    RejoinStatus[id] = problem != null ? $"{problem} • กำลังเข้าใหม่..." : "กำลังเปิดเกม...";
                    AccountsView.RefreshObject(account);

                    // JoinServer only returns when the launched process exits, and the launcher is now the game itself,
                    // so waiting for it would freeze this loop for as long as the game runs. Errors (expired cookie, no ticket)
                    // come back within a few seconds; anything still running after that is a client that started.
                    string result = "Success";

                    try
                    {
                        (long targetPlace, string targetJob) = TargetOf(account);
                        System.Threading.Tasks.Task<string> join = account.JoinServer(targetPlace, targetJob);

                        if (await System.Threading.Tasks.Task.WhenAny(join, System.Threading.Tasks.Task.Delay(8000)) == join)
                            result = await join;
                        else
                            _ = join.ContinueWith(done => { if (done.IsFaulted) Program.Logger.Error($"Rejoin: launch of {account.Username} ended with {done.Exception?.GetBaseException().Message}"); });
                    }
                    catch (Exception x) { result = x.Message; }

                    if (result != "Success" && !await Utilities.IsRobloxReachable())
                    {
                        // the line died during the launch: the error (often "session expired") is about the network, not the account
                        reachable = false;
                        RejoinRestarts.Remove(id);
                        Program.Logger.Error($"Rejoin: launch of {account.Username} failed because Roblox cannot be reached");

                        if (RejoinIds.Contains(id)) RejoinStatus[id] = OfflineStatus;
                    }
                    else if (result != "Success")
                    {
                        string reason = Regex.Replace(result ?? "ไม่ทราบสาเหตุ", @"\s+", " ");

                        if (!counted) RecordRestart(id); // เปิดไม่ขึ้นตั้งแต่แรกก็นับเป็นการพังครั้งหนึ่ง
                        Program.Logger.Error($"Rejoin failed for {account.Username}: {reason}");
                        RejoinStatus[id] = "ผิดพลาด: " + (reason.Length > 70 ? reason.Substring(0, 70) + "..." : reason);
                        WebhookNotifyError(account, reason.Length > 300 ? reason.Substring(0, 300) + "..." : reason);
                    }
                    else if (RejoinIds.Contains(id))
                    {
                        RejoinStatus[id] = "กำลังเข้าเกม...";
                        WebhookLastError.Remove(id);
                    }
                }

                WebhookSummaryIfDue(ramById);

                AccountsView.RefreshObjects(AccountsList.Where(a => RejoinStatus.ContainsKey(a.UserID)).ToList());

                if (anyTripped && RejoinIds.Count == 0)
                    StopRejoin("หยุดแล้ว"); // ทุกบัญชีโดนตัดหมด ปิดตัวจับเวลาและคืนปุ่ม เริ่ม (สถานะ "หยุดแล้ว: พัง..." ของแต่ละบัญชียังอยู่)
            }
            catch (Exception x) { Program.Logger.Error($"Rejoin tick failed: {x}"); }
            finally
            {
                foreach (Process process in processes)
                    process.Dispose();

                WebhookFlush();
                RejoinBusy = false;
            }
        }

        /// <summary>Starts the Nexus server without showing the old window, and registers the accounts so Nexus.lua connections from them are accepted.</summary>
        private void PrepareNexus(List<Account> accounts)
        {
            try
            {
                if (ControlForm == null)
                {
                    ControlForm = new Forms.AccountControl { StartPosition = FormStartPosition.Manual, Left = -32000, Top = -32000, ShowInTaskbar = false };
                    ControlForm.Show(); // its Load handler is what opens the server
                    ControlForm.ApplyTheme();
                    ControlForm.Hide();
                    ControlForm.ShowInTaskbar = true;
                }

                foreach (Nexus.ControlledAccount controlled in ControlForm.Accounts)
                    controlled.AutoRelaunch = false; // two relaunch loops would open every account twice

                foreach (Account account in accounts)
                {
                    Nexus.ControlledAccount controlled = NexusOf(account);

                    if (controlled == null) ControlForm.Accounts.Add(controlled = new Nexus.ControlledAccount(account));

                    (controlled.PlaceId, controlled.JobId) = TargetOf(account);
                    controlled.AutoRelaunch = false;
                }

                ControlForm.AccountsView.SetObjects(ControlForm.Accounts);
                ControlForm.SaveAccounts();
            }
            catch (Exception x) { Program.Logger.Error($"Rejoin: could not prepare Nexus: {x.Message}"); }
        }

        private async void ResolveUniverse(long place)
        {
            try
            {
                using var client = new RestSharp.RestClient("https://apis.roblox.com/");
                var response = await client.ExecuteAsync(new RestSharp.RestRequest($"universes/v1/places/{place}/universe"));

                if (response.IsSuccessful && Newtonsoft.Json.Linq.JObject.Parse(response.Content).TryGetValue("universeId", out var universe))
                    RejoinUniverses[place] = universe.ToObject<long?>() ?? 0;
            }
            catch (Exception x) { Program.Logger.Error($"Rejoin: could not resolve the universe of {place}: {x.Message}"); }
        }

        private void SaveNexusFile_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Path.Combine(Environment.CurrentDirectory, "Nexus.lua");

                File.WriteAllText(path, Properties.Resources.NexusLoader);
                Process.Start("explorer.exe", "/select, \"" + path + "\"");
            }
            catch (Exception x) { MessageBox.Show(this, x.Message, "ShiroNeko Rejoin", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
