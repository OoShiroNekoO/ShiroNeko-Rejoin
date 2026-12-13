using BrightIdeasSoftware;
using RBX_Alt_Manager.Classes;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace RBX_Alt_Manager
{
    // Redesigned main window: sidebar + cards in black and gold.
    // The Designer-created controls are re-parented and re-skinned here, so all existing logic and event handlers stay untouched.
    public partial class AccountManager
    {
        private Panel SidebarPanel, ContentPanel;
        private CardPanel GameCard, AccountsCard;
        private StatCard TotalStat, SelectedStat, RunningStat;
        private System.Windows.Forms.Timer StatsTimer;
        private Button CookieButton, ArrangeButton, CloseAllButton;
        private NavButton HomeNav, SettingsNav;
        private int AdvancedCaptionY;
        private string PageTitle = "หน้าแรก", PageSubtitle = "จัดการบัญชี Roblox ได้จากหน้านี้";
        private CheckBox AutoArrangeCheck;
        private string LastArrangeKey = string.Empty;
        private bool TitledTilesRefused;

        private static int S(float Value) => Palette.S(Value);

        private void BuildModernLayout()
        {
            SuspendLayout();

            Font = Palette.F(9f);
            MinimumSize = new Size(S(980), S(700));
            ClientSize = new Size(S(1080), S(750));

            Rectangle screen = Screen.FromControl(this).WorkingArea;
            Location = new Point(screen.X + Math.Max(0, (screen.Width - Width) / 2), screen.Y + Math.Max(0, (screen.Height - Height) / 2));

            try { DwmSetWindowAttribute(Handle, 35 /* DWMWA_CAPTION_COLOR, Windows 11 */, new[] { 0x00080A0B }, 4); } catch { }

            ContentPanel = new Panel { Dock = DockStyle.Fill, BackColor = Palette.Bg };
            SidebarPanel = new Panel { Dock = DockStyle.Left, Width = S(214), BackColor = Palette.Sidebar };

            typeof(Panel).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(ContentPanel, true);
            typeof(Panel).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(SidebarPanel, true);

            Controls.Add(ContentPanel);
            Controls.Add(SidebarPanel);

            BuildSidebar();
            BuildContent();

            // Controls replaced by painted captions or sidebar entries. The buttons stay "visible" off-screen because PerformClick ignores hidden buttons.
            foreach (Control hidden in new Control[] { LabelPlaceID, LabelJobID, LabelUserID })
                hidden.Visible = false;

            foreach (Control parked in new Control[] { ServerList, LaunchNexus, BrowserButton, EditTheme, ConfigButton })
            {
                parked.Parent = ContentPanel;
                parked.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                parked.TabStop = false;
                parked.Location = new Point(-4000, -4000);
            }

            StylePasswordPanel();

            ContentPanel.Resize += (s, e) => { LayoutContent(); ContentPanel.Invalidate(new Rectangle(0, 0, ContentPanel.Width, S(90))); };
            ContentPanel.Paint += PaintContentHeader;

            ResumeLayout(true);
            LayoutContent();

            StatsTimer = new System.Windows.Forms.Timer { Interval = 1500 };
            StatsTimer.Tick += (s, e) => UpdateStats();
            StatsTimer.Start();
            UpdateStats();

            if (WebServerLockedDown)
                BeginInvoke((Action)(() => MessageBox.Show(this, "ปิด \"Allow External Connections\" ของ Web Server ให้แล้ว\n\nเดิมตั้งไว้ให้เครื่องอื่นในเครือข่ายดึง cookie ของทุกบัญชีได้โดยไม่มีรหัสผ่าน ซึ่งเท่ากับเปิดบัญชีทั้งหมดให้คนอื่นเข้าได้\n\nถ้าต้องใช้จากเครื่องอื่นจริง ให้ตั้ง Password ใน ตั้งค่า > Developer ก่อนแล้วค่อยเปิดใหม่", "ShiroNeko Rejoin", MessageBoxButtons.OK, MessageBoxIcon.Warning)));
        }

        private void BuildSidebar()
        {
            SidebarPanel.Paint += PaintSidebar;

            int y = S(196);

            HomeNav = AddNav("หน้าแรก", "⌂", ref y, null, true);
            SettingsNav = AddNav("ตั้งค่าการทำงาน", "⚙", ref y, null, false, "ตั้งเวลาตรวจสอบ เวลารอเข้าเกม และขนาดจอเล็ก");

            HomeNav.Click += (s, e) => ShowPage(false);
            SettingsNav.Click += (s, e) => ShowPage(true);

            AdvancedCaptionY = y + S(6);
            y += S(28);

            // The original windows. Nothing on the front page needs them; they stay for people who want the extra tools.
            AddNav("ค้นหาเซิร์ฟเวอร์", "☰", ref y, ServerList, false, "ดูรายชื่อเซิร์ฟเวอร์ของเกม ค้นหาเกม และเกมโปรด");
            AddNav("ควบคุมบัญชี", "⚑", ref y, LaunchNexus, false, "ระบบเดิมสำหรับคนที่ใช้ Nexus กับ executor ของตัวเอง ไม่จำเป็นสำหรับการเปิดเกมค้าง");
            AddNav("เครื่องมือบัญชี", "✎", ref y, BrowserButton, false, "เปลี่ยนรหัสผ่าน อีเมล ชื่อที่แสดง บล็อกผู้เล่น ของบัญชีที่เลือก");
            AddNav("แก้ไขธีม", "◐", ref y, EditTheme, false, "เปลี่ยนสีของโปรแกรม");
            AddNav("ตั้งค่าทั้งหมด", "☷", ref y, ConfigButton, false, "ตัวเลือกทั้งหมดของโปรแกรม ค่าที่แนะนำถูกเปิดให้แล้ว");

            SidebarPanel.Paint += (s, e) =>
            {
                using (Font small = Palette.F(8f))
                    Palette.DrawText(e.Graphics, "ขั้นสูง (ไม่จำเป็นต้องใช้)", small, Palette.Muted, new Rectangle(S(16), AdvancedCaptionY, SidebarPanel.Width - S(32), S(16)));
            };

            foreach (Button small in new[] { DonateButton, JoinDiscord })
            {
                small.Parent = SidebarPanel;
                small.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
                small.Size = new Size(S(34), S(34));
                ButtonSkin.Apply(small, ButtonLook.Ghost, "");
            }

            DonateButton.Location = new Point(S(16), SidebarPanel.Height - S(50));
            JoinDiscord.Location = new Point(S(56), SidebarPanel.Height - S(50));
        }

        private NavButton AddNav(string Text, string Glyph, ref int Y, Button Target, bool Active = false, string Tip = null)
        {
            NavButton nav = new NavButton { Text = Text, Glyph = Glyph, Active = Active, Bounds = new Rectangle(S(12), Y, SidebarPanel.Width - S(24), S(38)) };

            if (Target != null)
                nav.Click += (s, e) => Target.PerformClick();

            SidebarPanel.Controls.Add(nav);

            if (Tip != null) SaveTooltip.SetToolTip(nav, Tip);

            Y += S(44);

            return nav;
        }

        private void PaintSidebar(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = SidebarPanel.Width;

            using (var pen = new Pen(Palette.Border))
                g.DrawLine(pen, w - 1, 0, w - 1, SidebarPanel.Height);

            Rectangle logo = new Rectangle(S(16), S(18), S(42), S(42));

            using (GraphicsPath path = Palette.RoundRect(logo, S(11)))
            using (var brush = new LinearGradientBrush(logo, Palette.GoldLight, Palette.GoldDark, 60f))
                g.FillPath(brush, path);

            using (Font logoFont = Palette.F(15f, FontStyle.Bold))
                Palette.DrawText(g, "S", logoFont, Color.FromArgb(28, 20, 4), logo, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            using (Font name = Palette.F(13f, FontStyle.Bold))
                Palette.DrawText(g, "ShiroNeko", name, Palette.Gold, new Rectangle(logo.Right + S(12), S(16), w - logo.Right - S(16), S(24)));

            using (Font small = Palette.F(7.5f, FontStyle.Bold))
            {
                Palette.DrawText(g, "REJOIN", small, Palette.Muted, new Rectangle(logo.Right + S(12), S(40), w - logo.Right - S(16), S(16)));
                Palette.DrawText(g, $"เวอร์ชัน {Application.ProductVersion}", small, Palette.Muted, new Rectangle(S(16), S(70), w - S(32), S(16)));
            }

            Rectangle status = new Rectangle(S(12), S(96), w - S(24), S(68));

            using (GraphicsPath path = Palette.RoundRect(status, S(12)))
            {
                using (var brush = new SolidBrush(Palette.Card)) g.FillPath(brush, path);
                using (var pen = new Pen(Palette.Border)) g.DrawPath(pen, path);
            }

            bool multi = General != null && General.Exists("EnableMultiRbx") && General.Get<bool>("EnableMultiRbx");

            using (Font small = Palette.F(8f))
            using (Font bold = Palette.F(9.25f, FontStyle.Bold))
            {
                Palette.DrawText(g, "สถานะระบบ", small, Palette.Muted, new Rectangle(status.X + S(12), status.Y + S(6), status.Width - S(24), S(16)));

                using (var dot = new SolidBrush(Palette.Green))
                    g.FillEllipse(dot, status.X + S(12), status.Y + S(30), S(8), S(8));

                Palette.DrawText(g, "พร้อมใช้งาน", bold, Palette.Green, new Rectangle(status.X + S(26), status.Y + S(23), status.Width - S(38), S(22)));
                Palette.DrawText(g, "Multi Roblox (หลายจอ): " + (multi ? "เปิด" : "ปิด"), small, Palette.Muted, new Rectangle(status.X + S(12), status.Y + S(45), status.Width - S(24), S(16)));

                Palette.DrawText(g, "เมนู", small, Palette.Muted, new Rectangle(S(16), S(174), w - S(32), S(16)));
            }
        }

        private void BuildContent()
        {
            TotalStat = new StatCard { Label = "บัญชีทั้งหมด", Glyph = "◈", Accent = Palette.Gold };
            SelectedStat = new StatCard { Label = "ติ๊กไว้", Glyph = "✓", Accent = Palette.Green };
            RunningStat = new StatCard { Label = "Roblox ที่เปิดอยู่", Glyph = "↗", Accent = ColorTranslator.FromHtml("#7CC4FF") };

            GameCard = new CardPanel { Title = "เริ่มเกม", Subtitle = "1. เลือกบัญชีด้านล่าง (เลือกหลายบัญชีได้)   2. ใส่ Place ID   3. กด เริ่มเกม" };
            AccountsCard = new CardPanel { Title = "บัญชี Roblox", Subtitle = "เลือกบัญชีที่ต้องการใช้งาน คลิกขวาเพื่อดูคำสั่งเพิ่มเติม" };

            ContentPanel.Controls.AddRange(new Control[] { TotalStat, SelectedStat, RunningStat, GameCard, AccountsCard });

            foreach (Control c in new Control[] { PlaceID, JobID, UserID, HistoryIcon, ShuffleIcon, CurrentPlace, JoinServer, Follow, SaveToAccount })
                MoveTo(c, GameCard);

            foreach (Control c in new Control[] { AccountsView, Add, Remove, OpenBrowser, HideUsernamesCheckbox, Alias, SetAlias, DescriptionBox, SetDescription, DLChromiumLabel, DownloadProgressBar })
                MoveTo(c, AccountsCard);

            MoveTo(ArgumentsB, ContentPanel);

            Font input = Palette.F(10f);

            foreach (Control box in new Control[] { PlaceID, JobID, UserID, Alias, DescriptionBox })
                box.Font = input;

            ButtonSkin.Apply(JoinServer, ButtonLook.Gold, "เริ่มเกม", 10f);

            ArrangeButton = new Button { Name = "ArrangeButton", Parent = GameCard };
            ArrangeButton.Click += (s, e) => ArrangeRobloxWindows(true);
            ButtonSkin.Apply(ArrangeButton, ButtonLook.Ghost, "จัดหน้าต่าง");

            CloseAllButton = new Button { Name = "CloseAllButton", Parent = GameCard };
            CloseAllButton.Click += CloseAllRoblox_Click;
            ButtonSkin.Apply(CloseAllButton, ButtonLook.Danger, "ปิดเกมทั้งหมด");

            AutoArrangeCheck = new CheckBox { Name = "AutoArrangeCheck", Parent = GameCard, Text = "จัดอัตโนมัติ", AutoSize = true, Font = Palette.F(9f), BackColor = Color.Transparent, Checked = General.Get<bool>("AutoArrange") };
            AutoArrangeCheck.CheckedChanged += (s, e) =>
            {
                General.Set("AutoArrange", AutoArrangeCheck.Checked ? "true" : "false");
                IniSettings.Save("RAMSettings.ini");

                if (AutoArrangeCheck.Checked) ArrangeRobloxWindows(true);
            };

            SaveTooltip.SetToolTip(PlaceID, "เลขของเกม ดูได้จากลิงก์ roblox.com/games/<เลขนี้>/ หรือวางลิงก์เกมทั้งลิงก์ก็ได้");
            SaveTooltip.SetToolTip(JobID, "ไม่ต้องใส่ก็ได้ ใส่เมื่ออยากเข้าเซิร์ฟเวอร์เดิม หรือวางลิงก์เซิร์ฟเวอร์ส่วนตัว");
            SaveTooltip.SetToolTip(UserID, "ไม่ต้องใส่ก็ได้ ใส่ชื่อผู้เล่นแล้วกด ตามผู้เล่น เพื่อเข้าเซิร์ฟเวอร์เดียวกับเขา");
            SaveTooltip.SetToolTip(JoinServer, "เปิด Roblox ด้วยทุกบัญชีที่เลือก เข้าเกมตาม Place ID");
            SaveTooltip.SetToolTip(Follow, "เข้าเซิร์ฟเวอร์เดียวกับผู้เล่นที่ใส่ชื่อไว้");
            SaveTooltip.SetToolTip(SaveToAccount, "จำ Place ID / Job ID นี้ไว้กับบัญชีที่เลือก");
            SaveTooltip.SetToolTip(HistoryIcon, "เกมที่เพิ่งเล่น");
            SaveTooltip.SetToolTip(ShuffleIcon, "สุ่มเซิร์ฟเวอร์ทุกครั้งที่เข้า");
            SaveTooltip.SetToolTip(ArrangeButton, "เรียงหน้าต่าง Roblox ทั้งหมดเป็นตารางให้เต็มจอ");
            SaveTooltip.SetToolTip(AutoArrangeCheck, "เรียงหน้าต่างให้เองทุกครั้งที่มี Roblox เปิดหรือปิด");
            SaveTooltip.SetToolTip(CloseAllButton, "ปิด Roblox ทุกหน้าต่างที่เปิดอยู่");
            SaveTooltip.SetToolTip(Add, "login ผ่านหน้าเว็บ Roblox เพื่อเพิ่มบัญชี");
            SaveTooltip.SetToolTip(Remove, "ลบบัญชีที่เลือกออกจากโปรแกรม");
            SaveTooltip.SetToolTip(OpenBrowser, "เปิดเว็บ Roblox โดย login เป็นบัญชีที่เลือก");
            SaveTooltip.SetToolTip(HideUsernamesCheckbox, "ซ่อนชื่อบัญชีในตาราง เหมาะตอนแชร์หน้าจอ");
            ButtonSkin.Apply(Follow, ButtonLook.Ghost, "ตามผู้เล่น");
            ButtonSkin.Apply(SaveToAccount, ButtonLook.Ghost);
            ButtonSkin.Apply(Add, ButtonLook.Gold, "เพิ่มบัญชี", 10f);
            CookieButton = new Button { Name = "CookieButton", Parent = AccountsCard };
            CookieButton.Click += byCookieToolStripMenuItem_Click;
            SaveTooltip.SetToolTip(CookieButton, "วาง .ROBLOSECURITY cookie เพื่อเพิ่มบัญชีโดยไม่ต้อง login");
            ButtonSkin.Apply(CookieButton, ButtonLook.Ghost, "เพิ่มด้วย Cookie");

            ButtonSkin.Apply(Remove, ButtonLook.Danger, "ลบบัญชี");
            ButtonSkin.Apply(OpenBrowser, ButtonLook.Ghost, "เปิดเบราว์เซอร์");
            ButtonSkin.Apply(SetAlias, ButtonLook.Ghost, "บันทึก");
            ButtonSkin.Apply(SetDescription, ButtonLook.Ghost, "บันทึกคำอธิบาย");
            ButtonSkin.Apply(ArgumentsB, ButtonLook.Ghost);

            HideUsernamesCheckbox.Text = "ซ่อนชื่อบัญชี";
            HideUsernamesCheckbox.Font = Palette.F(9f);
            HideUsernamesCheckbox.AutoSize = true;
            HideUsernamesCheckbox.BackColor = Color.Transparent;

            CurrentPlace.AutoSize = false;
            CurrentPlace.TextAlign = ContentAlignment.MiddleRight;
            CurrentPlace.Font = Palette.F(9.25f, FontStyle.Bold);
            CurrentPlace.AutoEllipsis = true;

            foreach (Control skinned in new Control[] { AccountsView, DescriptionBox, AutoArrangeCheck, HideUsernamesCheckbox })
                ModernSkin.Apply(skinned); // dark scroll bars and gold check boxes

            StyleAccountsView(); // after the generic skin, which resets the list header
            BuildSimpleMode();
        }

        private static void MoveTo(Control Control, Control NewParent)
        {
            Control.Parent = NewParent;
            Control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        }

        private void StyleAccountsView()
        {
            AccountsView.BorderStyle = BorderStyle.None;
            AccountsView.Font = Palette.F(9.5f);
            AccountsView.RowHeight = S(28);
            AccountsView.UseCustomSelectionColors = true;
            AccountsView.HighlightBackgroundColor = AccountsView.UnfocusedHighlightBackgroundColor = ColorTranslator.FromHtml("#3D2F10");
            AccountsView.HighlightForegroundColor = AccountsView.UnfocusedHighlightForegroundColor = Palette.GoldLight;
            AccountsView.SelectedBackColor = AccountsView.UnfocusedSelectedBackColor = ColorTranslator.FromHtml("#3D2F10");
            AccountsView.SelectedForeColor = AccountsView.UnfocusedSelectedForeColor = Palette.GoldLight;

            HeaderFormatStyle header = new HeaderFormatStyle();
            header.SetBackColor(ColorTranslator.FromHtml("#1B170F"));
            header.SetForeColor(Palette.Muted);
            header.SetFont(Palette.F(8.5f, FontStyle.Bold));

            AccountsView.HeaderUsesThemes = false;
            AccountsView.HeaderFormatStyle = header;

            Description.FillsFreeSpace = true; // no unstyled header strip right of the last column

            AccountsView.EmptyListMsg = "ยังไม่มีบัญชี กด \"เพิ่มบัญชี\" เพื่อเริ่มต้น";
            AccountsView.EmptyListMsgFont = Palette.F(10.5f);

            if (AccountsView.EmptyListMsgOverlay is TextOverlay empty)
            {
                empty.TextColor = Palette.Muted;
                empty.BackColor = ColorTranslator.FromHtml("#12100B");
                empty.BorderWidth = 0f;
            }
        }

        private void StylePasswordPanel()
        {
            ButtonSkin.Apply(DefaultEncryptionButton, ButtonLook.Ghost, null, 11f);
            ButtonSkin.Apply(PasswordEncryptionButton, ButtonLook.Gold, null, 11f);
            ButtonSkin.Apply(UnlockButton, ButtonLook.Gold, null, 10.5f);
            ButtonSkin.Apply(SetPasswordButton, ButtonLook.Gold, null, 10.5f);

            Control[] centered = { PasswordLayoutPanel, PasswordSelectionPanel, EncryptionSelectionPanel };

            foreach (Control panel in centered)
                panel.Anchor = AnchorStyles.None;

            void Center()
            {
                foreach (Control panel in centered)
                    panel.Location = new Point((PasswordPanel.Width - panel.Width) / 2, (PasswordPanel.Height - panel.Height) / 2);
            }

            PasswordPanel.Resize += (s, e) => Center();
            Center();
        }

        private void PaintContentHeader(object sender, PaintEventArgs e)
        {
            // soft gold glow behind the header, kept above the cards so their flat corners never cut into it
            Rectangle glow = new Rectangle(ContentPanel.Width - S(520), -S(170), S(640), S(250));

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(glow);

                using (PathGradientBrush brush = new PathGradientBrush(path) { CenterColor = Color.FromArgb(46, Palette.Gold), SurroundColors = new[] { Color.FromArgb(0, Palette.Gold) } })
                    e.Graphics.FillRectangle(brush, new Rectangle(0, 0, ContentPanel.Width, S(86)));
            }

            using (Font kicker = Palette.F(7.5f, FontStyle.Bold))
            using (Font title = Palette.F(17f, FontStyle.Bold))
            using (Font sub = Palette.F(9f))
            {
                Palette.DrawText(e.Graphics, "SHIRONEKO REJOIN", kicker, Palette.Gold, new Rectangle(S(24), S(12), S(400), S(16)));
                Palette.DrawText(e.Graphics, PageTitle, title, Palette.Text, new Rectangle(S(22), S(26), S(400), S(34)));
                Palette.DrawText(e.Graphics, PageSubtitle, sub, Palette.Muted, new Rectangle(S(24), S(60), S(500), S(18)));
            }
        }

        private void LayoutContent()
        {
            if (ContentPanel == null || GameCard == null) return;

            if (StartButton != null) { LayoutSimple(); return; } // simple front page; the layout below is the old full one

            int pad = S(22), gap = S(12);
            int width = Math.Max(S(600), ContentPanel.ClientSize.Width - pad * 2);
            int height = ContentPanel.ClientSize.Height;

            ArgumentsB.SetBounds(pad + width - S(30), S(18), S(30), S(30));

            // Stats
            int statY = S(90), statH = S(64), statW = (width - gap * 2) / 3;

            TotalStat.SetBounds(pad, statY, statW, statH);
            SelectedStat.SetBounds(pad + statW + gap, statY, statW, statH);
            RunningStat.SetBounds(pad + (statW + gap) * 2, statY, width - (statW + gap) * 2, statH);

            // Game card
            int gameY = statY + statH + gap, gameH = S(156);

            GameCard.SetBounds(pad, gameY, width, gameH);

            int inner = S(16), avail = width - inner * 2 - gap * 2;
            int placeW = (int)(avail * 0.26f), jobW = (int)(avail * 0.44f), userW = avail - placeW - jobW;
            int placeX = inner, jobX = placeX + placeW + gap, userX = jobX + jobW + gap;
            int capY = S(56), boxY = S(74), btnY = gameH - S(46), btnH = S(34);

            Font capFont = PlaceIdCaptionFont ??= Palette.F(7.5f, FontStyle.Bold);

            GameCard.Captions.Clear();
            GameCard.Captions.Add(new Caption { Text = "เลขเกม (Place ID)", Location = new Point(placeX, capY - S(3)), Font = ThaiCaptionFont ??= Palette.F(8.5f), Color = Palette.Muted });
            GameCard.Captions.Add(new Caption { Text = "Job ID / ลิงก์เซิร์ฟส่วนตัว", Location = new Point(jobX, capY - S(3)), Font = ThaiCaptionFont ??= Palette.F(8.5f), Color = Palette.Muted });
            GameCard.Captions.Add(new Caption { Text = "ชื่อผู้เล่นที่จะตาม", Location = new Point(userX, capY - S(3)), Font = ThaiCaptionFont ??= Palette.F(8.5f), Color = Palette.Muted });

            PlaceID.SetBounds(placeX, boxY, placeW, PlaceID.Height);
            JobID.SetBounds(jobX, boxY, jobW, JobID.Height);
            UserID.SetBounds(userX, boxY, userW, UserID.Height);

            HistoryIcon.Location = new Point(placeX + placeW - HistoryIcon.Width, capY - S(2));
            ShuffleIcon.Location = new Point(jobX + jobW - ShuffleIcon.Width, capY - S(2));

            CurrentPlace.SetBounds(width / 2, S(12), width / 2 - inner, S(24));

            int joinW = S(150), followW = S(100), saveW = S(38);

            CloseAllButton.SetBounds(inner, btnY, S(124), btnH);
            ArrangeButton.SetBounds(CloseAllButton.Right + gap, btnY, S(108), btnH);
            AutoArrangeCheck.Location = new Point(ArrangeButton.Right + gap, btnY + (btnH - AutoArrangeCheck.Height) / 2);

            JoinServer.SetBounds(width - inner - joinW, btnY, joinW, btnH);
            SaveToAccount.SetBounds(JoinServer.Left - gap - saveW, btnY, saveW, btnH);
            Follow.SetBounds(SaveToAccount.Left - gap - followW, btnY, followW, btnH);

            GameCard.Invalidate();

            // Accounts card
            int accY = gameY + gameH + gap, accH = Math.Max(S(220), height - accY - pad);

            AccountsCard.SetBounds(pad, accY, width, accH);

            int detailW = S(236), listY = S(58), bottomY = accH - S(48);
            int listW = width - inner * 2 - detailW - gap, listH = bottomY - listY - gap;
            int detailX = inner + listW + gap;

            AccountsView.SetBounds(inner, listY, listW, listH);

            Add.SetBounds(inner, bottomY, S(140), btnH);
            CookieButton.SetBounds(Add.Right + gap, bottomY, S(150), btnH);
            Remove.SetBounds(CookieButton.Right + gap, bottomY, S(96), btnH);

            DLChromiumLabel.Location = new Point(inner, bottomY - S(2));
            DownloadProgressBar.SetBounds(inner, bottomY + S(18), S(220), S(10));

            HideUsernamesCheckbox.Location = new Point(width - inner - HideUsernamesCheckbox.Width, S(18));
            OpenBrowser.SetBounds(HideUsernamesCheckbox.Left - gap - S(150), S(12), S(150), S(30));

            AccountsCard.Captions.Clear();
            AccountsCard.Captions.Add(new Caption { Text = "ชื่อเล่น", Location = new Point(detailX, listY - S(3)), Font = ThaiCaptionFont ??= Palette.F(8.5f), Color = Palette.Muted });
            AccountsCard.Captions.Add(new Caption { Text = "คำอธิบาย", Location = new Point(detailX, listY + S(51)), Font = ThaiCaptionFont ??= Palette.F(8.5f), Color = Palette.Muted });

            int setW = S(68);

            Alias.SetBounds(detailX, listY + S(18), detailW - setW - S(8), Alias.Height);
            SetAlias.SetBounds(detailX + detailW - setW, listY + S(17), setW, Math.Max(S(26), Alias.Height + 2));

            int descY = listY + S(72);

            DescriptionBox.SetBounds(detailX, descY, detailW, Math.Max(S(40), bottomY - gap - descY));
            SetDescription.SetBounds(detailX, bottomY, detailW, btnH);

            AccountsCard.Invalidate();
        }

        private Font PlaceIdCaptionFont, ThaiCaptionFont;

        [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
        [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr hWnd);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] private static extern int GetWindowLong32(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
        [DllImport("user32.dll", EntryPoint = "SetWindowLongW")] private static extern int SetWindowLong32(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [StructLayout(LayoutKind.Sequential)] private struct RECT { public int Left, Top, Right, Bottom; }

        // this app runs as a 32-bit process (Prefer32Bit), where the *Ptr exports do not exist
        private static IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex) => IntPtr.Size == 8 ? GetWindowLongPtr64(hWnd, nIndex) : new IntPtr(GetWindowLong32(hWnd, nIndex));
        private static IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr value) => IntPtr.Size == 8 ? SetWindowLongPtr64(hWnd, nIndex, value) : new IntPtr(SetWindowLong32(hWnd, nIndex, unchecked((int)value.ToInt64())));

        /// <summary>Tiles every Roblox game window in a grid on the monitor this window is on. Without Force it only acts when the set of windows changed.</summary>
        private void ArrangeRobloxWindows(bool Force)
        {
            Process[] processes = Process.GetProcessesByName("RobloxPlayerBeta");

            try
            {
                var windows = processes
                    .Select(p => { try { return new { Handle = p.MainWindowHandle, Title = p.MainWindowTitle, Start = p.StartTime }; } catch { return null; } })
                    .Where(w => w != null && w.Handle != IntPtr.Zero && w.Title == "Roblox") // skips error dialogs and clients without a window yet
                    .OrderBy(w => w.Start)
                    .Select(w => w.Handle)
                    .ToList();

                string key = string.Join(",", windows.Select(h => h.ToInt64()));

                if (!Force && key == LastArrangeKey) return;

                LastArrangeKey = key;

                if (windows.Count == 0) return;

                Rectangle area = Screen.FromControl(this).WorkingArea;

                // Emulator-style: small tiles packed from the top-left corner, left to right, then the next row.
                int tileW = Setting("ArrangeWidth", 400, 200);
                int tileH = Setting("ArrangeHeight", 300, 150);

                int perRow = Math.Max(1, area.Width / tileW), tileRows = (int)Math.Ceiling(windows.Count / (double)perRow);
                int rowStep = tileRows > 1 && tileRows * tileH > area.Height ? (area.Height - tileH) / (tileRows - 1) : tileH; // overlap rows rather than leave the screen
                bool small = true;

                for (int i = 0; i < windows.Count && small; i++)
                {
                    IntPtr window = windows[i];

                    if (IsIconic(window)) ShowWindow(window, 9 /* SW_RESTORE */);

                    // Roblox enforces its 816x638 minimum on normal framed windows; a popup-style window accepts any size (tested on client 0.746).
                    // First choice keeps the title bar so the tile still looks and behaves like a window (drag, minimize, close).
                    // If this client refuses that, fall back to a bare borderless tile.
                    int style = unchecked((int)GetWindowLongPtr(window, -16 /* GWL_STYLE */).ToInt64());
                    int bare = (style & ~0x00CF0000 /* caption, frame, system menu, min/max boxes */) | unchecked((int)0x80000000) /* WS_POPUP */;
                    int titled = bare | 0x00C00000 /* WS_CAPTION */ | 0x00080000 /* WS_SYSMENU */ | 0x00020000 /* WS_MINIMIZEBOX */;

                    int x = area.X + (i % perRow) * tileW, y = area.Y + (i / perRow) * rowStep;
                    const uint Flags = 0x0004 /* SWP_NOZORDER */ | 0x0010 /* SWP_NOACTIVATE */ | 0x0020 /* SWP_FRAMECHANGED */;

                    foreach (int wanted in TitledTilesRefused ? new[] { bare } : new[] { titled, bare })
                    {
                        if (style != wanted) SetWindowLongPtr(window, -16, new IntPtr(wanted));

                        style = wanted;
                        SetWindowPos(window, IntPtr.Zero, x, y, tileW, tileH, Flags);

                        if (GetWindowRect(window, out RECT actual) && actual.Right - actual.Left <= tileW + 24) break;

                        if (wanted == titled) TitledTilesRefused = true;
                        else small = false; // even the borderless size was refused
                    }
                }

                if (small) return;

                Program.Logger.Info("Roblox refused the small window size, arranging at its minimum size instead");

                // Roblox refuses to shrink below roughly 816x638, so a plain grid would push windows off-screen.
                // Fit as many full rows as the screen allows, then let neighbours overlap instead of leaving the screen.
                const int MinWidth = 816, MinHeight = 638;

                int maxRows = Math.Max(1, area.Height / MinHeight);
                int columns = Math.Max((int)Math.Ceiling(Math.Sqrt(windows.Count)), (int)Math.Ceiling(windows.Count / (double)maxRows));
                int rows = (int)Math.Ceiling(windows.Count / (double)columns);

                int width = Math.Min(area.Width, Math.Max(area.Width / columns, MinWidth)), height = Math.Min(area.Height, Math.Max(area.Height / rows, MinHeight));
                int stepX = columns > 1 ? (area.Width - width) / (columns - 1) : 0, stepY = rows > 1 ? (area.Height - height) / (rows - 1) : 0;

                for (int i = 0; i < windows.Count; i++)
                    SetWindowPos(windows[i], IntPtr.Zero, area.X + (i % columns) * stepX, area.Y + (i / columns) * stepY, width, height, 0x0004 /* SWP_NOZORDER */ | 0x0010 /* SWP_NOACTIVATE */);
            }
            catch (Exception x) { Program.Logger.Error($"Failed to arrange Roblox windows: {x.Message}"); }
            finally
            {
                foreach (Process process in processes)
                    process.Dispose();
            }
        }

        private void CloseAllRoblox_Click(object sender, EventArgs e)
        {
            Process[] processes = Process.GetProcessesByName("RobloxPlayerBeta");

            try
            {
                if (processes.Length == 0) return;

                if (!Utilities.YesNoPrompt("ShiroNeko Rejoin", $"ปิด Roblox ทั้งหมด {processes.Length} หน้าต่าง?", "เกมที่กำลังเล่นอยู่จะถูกปิดทันที")) return;

                CancelLaunching();

                foreach (Process process in processes)
                    try { process.Kill(); } catch { }
            }
            finally
            {
                foreach (Process process in processes)
                    process.Dispose();
            }
        }

        private void UpdateStats()
        {
            try
            {
                TotalStat.Value = (AccountsList?.Count ?? 0).ToString();
                SelectedStat.Value = AccountsList == null ? "0" : AccountsList.Count(a => CheckedIds.Contains(a.UserID)).ToString();

                Process[] running = Process.GetProcessesByName("RobloxPlayerBeta");

                RunningStat.Value = running.Length.ToString();

                foreach (Process process in running)
                    process.Dispose();

                if (AutoArrangeCheck != null && AutoArrangeCheck.Checked)
                    ArrangeRobloxWindows(false);

                CenterNewWindows();
                ToolsTick();
                UpdateUsage();
            }
            catch { }
        }
    }
}
