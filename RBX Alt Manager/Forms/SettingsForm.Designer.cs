
using RBX_Alt_Manager.Classes;

namespace RBX_Alt_Manager.Forms
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SettingsLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.AsyncJoinCB = new System.Windows.Forms.CheckBox();
            this.DelayLabel = new System.Windows.Forms.Label();
            this.LaunchDelayNumber = new System.Windows.Forms.NumericUpDown();
            this.SavePasswordCB = new System.Windows.Forms.CheckBox();
            this.DisableAgingAlertCB = new System.Windows.Forms.CheckBox();
            this.HideMRobloxCB = new System.Windows.Forms.CheckBox();
            this.StartOnPCStartup = new System.Windows.Forms.CheckBox();
            this.ShuffleLowestServerCB = new System.Windows.Forms.CheckBox();
            this.MultiRobloxCB = new System.Windows.Forms.CheckBox();
            this.AutoCookieRefreshCB = new System.Windows.Forms.CheckBox();
            this.RegionFormatLabel = new System.Windows.Forms.Label();
            this.RegionFormatTB = new System.Windows.Forms.TextBox();
            this.MRGLabel = new System.Windows.Forms.Label();
            this.MaxRecentGamesNumber = new System.Windows.Forms.NumericUpDown();
            this.RSLabel = new System.Windows.Forms.Label();
            this.EncryptionSelectionButton = new System.Windows.Forms.Button();
            this.Helper = new System.Windows.Forms.ToolTip(this.components);
            this.WSPWLabel = new System.Windows.Forms.Label();
            this.PasswordTextBox = new System.Windows.Forms.TextBox();
            this.SettingsTC = new RBX_Alt_Manager.Classes.NBTabControl();
            this.GeneralTab = new System.Windows.Forms.TabPage();
            this.DeveloperTab = new System.Windows.Forms.TabPage();
            this.DevSettingsLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.EnableDMCB = new System.Windows.Forms.CheckBox();
            this.EnableWSCB = new System.Windows.Forms.CheckBox();
            this.PortLabel = new System.Windows.Forms.Label();
            this.PortNumber = new System.Windows.Forms.NumericUpDown();
            this.ERRPCB = new System.Windows.Forms.CheckBox();
            this.AllowGCCB = new System.Windows.Forms.CheckBox();
            this.AllowGACB = new System.Windows.Forms.CheckBox();
            this.AllowLACB = new System.Windows.Forms.CheckBox();
            this.AllowAECB = new System.Windows.Forms.CheckBox();
            this.DisableImagesCB = new System.Windows.Forms.CheckBox();
            this.AllowExternalConnectionsCB = new System.Windows.Forms.CheckBox();
            this.MiscellaneousTab = new System.Windows.Forms.TabPage();
            this.MiscellaneousFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.PresenceCB = new System.Windows.Forms.CheckBox();
            this.PresenceUpdateLabel = new System.Windows.Forms.Label();
            this.PresenceUpdateRateNum = new System.Windows.Forms.NumericUpDown();
            this.UnlockFPSCB = new System.Windows.Forms.CheckBox();
            this.FPSCapLabel = new System.Windows.Forms.Label();
            this.MaxFPSValue = new System.Windows.Forms.NumericUpDown();
            this.OverrideWithCustomCB = new System.Windows.Forms.CheckBox();
            this.CustomClientSettingsDialog = new System.Windows.Forms.OpenFileDialog();
            this.SettingsLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LaunchDelayNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MaxRecentGamesNumber)).BeginInit();
            this.SettingsTC.SuspendLayout();
            this.GeneralTab.SuspendLayout();
            this.DeveloperTab.SuspendLayout();
            this.DevSettingsLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PortNumber)).BeginInit();
            this.MiscellaneousTab.SuspendLayout();
            this.MiscellaneousFlowPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PresenceUpdateRateNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MaxFPSValue)).BeginInit();
            this.SuspendLayout();
            // 
            // SettingsLayoutPanel
            // 
            this.SettingsLayoutPanel.Controls.Add(this.AsyncJoinCB);
            this.SettingsLayoutPanel.Controls.Add(this.DelayLabel);
            this.SettingsLayoutPanel.Controls.Add(this.LaunchDelayNumber);
            this.SettingsLayoutPanel.Controls.Add(this.SavePasswordCB);
            this.SettingsLayoutPanel.Controls.Add(this.DisableAgingAlertCB);
            this.SettingsLayoutPanel.Controls.Add(this.HideMRobloxCB);
            this.SettingsLayoutPanel.Controls.Add(this.StartOnPCStartup);
            this.SettingsLayoutPanel.Controls.Add(this.ShuffleLowestServerCB);
            this.SettingsLayoutPanel.Controls.Add(this.MultiRobloxCB);
            this.SettingsLayoutPanel.Controls.Add(this.AutoCookieRefreshCB);
            this.SettingsLayoutPanel.Controls.Add(this.RegionFormatLabel);
            this.SettingsLayoutPanel.Controls.Add(this.RegionFormatTB);
            this.SettingsLayoutPanel.Controls.Add(this.MRGLabel);
            this.SettingsLayoutPanel.Controls.Add(this.MaxRecentGamesNumber);
            this.SettingsLayoutPanel.Controls.Add(this.RSLabel);
            this.SettingsLayoutPanel.Controls.Add(this.EncryptionSelectionButton);
            this.SettingsLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SettingsLayoutPanel.Location = new System.Drawing.Point(3, 3);
            this.SettingsLayoutPanel.Name = "SettingsLayoutPanel";
            this.SettingsLayoutPanel.Padding = new System.Windows.Forms.Padding(12);
            this.SettingsLayoutPanel.Size = new System.Drawing.Size(303, 334);
            this.SettingsLayoutPanel.TabIndex = 0;
            // 
            // 
            // AsyncJoinCB
            // 
            this.AsyncJoinCB.AutoSize = true;
            this.AsyncJoinCB.Location = new System.Drawing.Point(15, 38);
            this.AsyncJoinCB.Margin = new System.Windows.Forms.Padding(3, 3, 20, 3);
            this.AsyncJoinCB.Name = "AsyncJoinCB";
            this.AsyncJoinCB.Size = new System.Drawing.Size(108, 17);
            this.AsyncJoinCB.TabIndex = 1;
            this.AsyncJoinCB.Text = "เปิดทีละบัญชี (รอบัญชีก่อนหน้า)";
            this.Helper.SetToolTip(this.AsyncJoinCB, "เปิดเกมทีละบัญชี รอให้บัญชีแรกเปิดเสร็จก่อนค่อยเปิดบัญชีถัดไป\r\nช่วยลดอาการเครื่องค้างตอนเปิดหลายบัญชี");
            this.AsyncJoinCB.UseVisualStyleBackColor = true;
            this.AsyncJoinCB.CheckedChanged += new System.EventHandler(this.AsyncJoinCB_CheckedChanged);
            // 
            // DelayLabel
            // 
            this.DelayLabel.AutoSize = true;
            this.DelayLabel.Location = new System.Drawing.Point(146, 39);
            this.DelayLabel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.DelayLabel.Name = "DelayLabel";
            this.Helper.SetToolTip(this.DelayLabel, "เวลารอ (วินาที) ระหว่างการเปิดเกมของแต่ละบัญชี เมื่อเปิดหลายบัญชีพร้อมกัน");
            this.DelayLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.DelayLabel.Size = new System.Drawing.Size(73, 13);
            this.DelayLabel.TabIndex = 11;
            this.DelayLabel.Text = "หน่วงเวลาต่อบัญชี";
            // 
            // LaunchDelayNumber
            // 
            this.SettingsLayoutPanel.SetFlowBreak(this.LaunchDelayNumber, true);
            this.LaunchDelayNumber.Location = new System.Drawing.Point(225, 36);
            this.LaunchDelayNumber.Margin = new System.Windows.Forms.Padding(3, 1, 3, 0);
            this.LaunchDelayNumber.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.LaunchDelayNumber.Name = "LaunchDelayNumber";
            this.LaunchDelayNumber.Size = new System.Drawing.Size(56, 20);
            this.LaunchDelayNumber.TabIndex = 10;
            this.LaunchDelayNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.LaunchDelayNumber.ValueChanged += new System.EventHandler(this.LaunchDelayNumber_ValueChanged);
            // 
            // SavePasswordCB
            // 
            this.SavePasswordCB.AutoSize = true;
            this.SettingsLayoutPanel.SetFlowBreak(this.SavePasswordCB, true);
            this.SavePasswordCB.Location = new System.Drawing.Point(15, 61);
            this.SavePasswordCB.Name = "SavePasswordCB";
            this.SavePasswordCB.Size = new System.Drawing.Size(105, 17);
            this.SavePasswordCB.TabIndex = 2;
            this.SavePasswordCB.Text = "บันทึกรหัสผ่าน";
            this.Helper.SetToolTip(this.SavePasswordCB, "จำรหัสผ่านไว้ตอน login ผ่านโปรแกรม (ใช้กับ คัดลอกรหัสผ่าน)");
            this.SavePasswordCB.UseVisualStyleBackColor = true;
            this.SavePasswordCB.CheckedChanged += new System.EventHandler(this.SavePasswordCB_CheckedChanged);
            // 
            // DisableAgingAlertCB
            // 
            this.DisableAgingAlertCB.AutoSize = true;
            this.SettingsLayoutPanel.SetFlowBreak(this.DisableAgingAlertCB, true);
            this.DisableAgingAlertCB.Location = new System.Drawing.Point(15, 84);
            this.DisableAgingAlertCB.Name = "DisableAgingAlertCB";
            this.DisableAgingAlertCB.Size = new System.Drawing.Size(115, 17);
            this.DisableAgingAlertCB.TabIndex = 3;
            this.DisableAgingAlertCB.Text = "ปิดจุดเตือนบัญชีไม่ได้ใช้นาน";
            this.Helper.SetToolTip(this.DisableAgingAlertCB, "ซ่อนจุดสีเหลือง/แดงที่ขึ้นหน้าบัญชีที่ไม่ได้ใช้นาน 20 วันขึ้นไป");
            this.DisableAgingAlertCB.UseVisualStyleBackColor = true;
            this.DisableAgingAlertCB.CheckedChanged += new System.EventHandler(this.DisableAgingAlertCB_CheckedChanged);
            // 
            // HideMRobloxCB
            // 
            this.HideMRobloxCB.AutoSize = true;
            this.SettingsLayoutPanel.SetFlowBreak(this.HideMRobloxCB, true);
            this.HideMRobloxCB.Location = new System.Drawing.Point(15, 107);
            this.HideMRobloxCB.Name = "HideMRobloxCB";
            this.Helper.SetToolTip(this.HideMRobloxCB, "ไม่ต้องแจ้งเตือนตอนเปิดโปรแกรมว่า Roblox เปิดอยู่ทำให้ Multi Roblox ใช้ไม่ได้");
            this.HideMRobloxCB.Size = new System.Drawing.Size(133, 17);
            this.HideMRobloxCB.TabIndex = 4;
            this.HideMRobloxCB.Text = "ไม่ต้องเตือนเรื่อง Multi Roblox";
            this.HideMRobloxCB.UseVisualStyleBackColor = true;
            this.HideMRobloxCB.CheckedChanged += new System.EventHandler(this.HideMRobloxCB_CheckedChanged);
            // 
            // StartOnPCStartup
            // 
            this.StartOnPCStartup.AutoSize = true;
            this.SettingsLayoutPanel.SetFlowBreak(this.StartOnPCStartup, true);
            this.StartOnPCStartup.Location = new System.Drawing.Point(15, 130);
            this.StartOnPCStartup.Name = "StartOnPCStartup";
            this.Helper.SetToolTip(this.StartOnPCStartup, "เปิดโปรแกรมนี้ให้อัตโนมัติเมื่อเปิดเครื่อง");
            this.StartOnPCStartup.Size = new System.Drawing.Size(145, 17);
            this.StartOnPCStartup.TabIndex = 21;
            this.StartOnPCStartup.Text = "เปิดโปรแกรมพร้อม Windows";
            this.StartOnPCStartup.UseVisualStyleBackColor = true;
            this.StartOnPCStartup.CheckedChanged += new System.EventHandler(this.StartOnPCStartup_CheckedChanged);
            // 
            // ShuffleLowestServerCB
            // 
            this.ShuffleLowestServerCB.AutoSize = true;
            this.SettingsLayoutPanel.SetFlowBreak(this.ShuffleLowestServerCB, true);
            this.ShuffleLowestServerCB.Location = new System.Drawing.Point(15, 153);
            this.ShuffleLowestServerCB.Name = "ShuffleLowestServerCB";
            this.Helper.SetToolTip(this.ShuffleLowestServerCB, "ตอนเปิดปุ่มสุ่มเซิร์ฟเวอร์ จะเลือกเซิร์ฟเวอร์ที่มีคนน้อยที่สุดแทนการสุ่มมั่ว");
            this.ShuffleLowestServerCB.Size = new System.Drawing.Size(174, 17);
            this.ShuffleLowestServerCB.TabIndex = 22;
            this.ShuffleLowestServerCB.Text = "สุ่มเซิร์ฟเวอร์: เลือกที่คนน้อยสุด";
            this.ShuffleLowestServerCB.UseVisualStyleBackColor = true;
            this.ShuffleLowestServerCB.CheckedChanged += new System.EventHandler(this.ShuffleLowestServerCB_CheckedChanged);
            // 
            // MultiRobloxCB
            // 
            this.MultiRobloxCB.AutoSize = true;
            this.SettingsLayoutPanel.SetFlowBreak(this.MultiRobloxCB, true);
            this.MultiRobloxCB.Location = new System.Drawing.Point(15, 176);
            this.MultiRobloxCB.Name = "MultiRobloxCB";
            this.Helper.SetToolTip(this.MultiRobloxCB, "ให้เปิด Roblox ได้หลายหน้าต่างพร้อมกัน (ต้องปิด Roblox ทั้งหมดก่อนเปิดโปรแกรม)");
            this.MultiRobloxCB.Size = new System.Drawing.Size(84, 17);
            this.MultiRobloxCB.TabIndex = 24;
            this.MultiRobloxCB.Text = "Multi Roblox (เปิดหลายจอ)";
            this.MultiRobloxCB.UseVisualStyleBackColor = true;
            this.MultiRobloxCB.CheckedChanged += new System.EventHandler(this.MultiRobloxCB_CheckedChanged);
            // 
            // AutoCookieRefreshCB
            // 
            this.AutoCookieRefreshCB.AutoSize = true;
            this.SettingsLayoutPanel.SetFlowBreak(this.AutoCookieRefreshCB, true);
            this.AutoCookieRefreshCB.Location = new System.Drawing.Point(15, 199);
            this.AutoCookieRefreshCB.Name = "AutoCookieRefreshCB";
            this.AutoCookieRefreshCB.Size = new System.Drawing.Size(129, 17);
            this.AutoCookieRefreshCB.TabIndex = 25;
            this.AutoCookieRefreshCB.Text = "ต่ออายุ Cookie อัตโนมัติ";
            this.Helper.SetToolTip(this.AutoCookieRefreshCB, "ต่ออายุ cookie ให้เองก่อนหมดอายุ\r\nคำเตือน: จะออกจากระบบบัญชีนั้นในที่อื่น ๆ (เช่น เบราว์เซอร์)");
            this.AutoCookieRefreshCB.UseVisualStyleBackColor = true;
            this.AutoCookieRefreshCB.CheckedChanged += new System.EventHandler(this.AutoCookieRefreshCB_CheckedChanged);
            // 
            // RegionFormatLabel
            // 
            this.RegionFormatLabel.AutoSize = true;
            this.RegionFormatLabel.Location = new System.Drawing.Point(15, 223);
            this.RegionFormatLabel.Margin = new System.Windows.Forms.Padding(3, 4, 35, 0);
            this.RegionFormatLabel.Name = "RegionFormatLabel";
            this.Helper.SetToolTip(this.RegionFormatLabel, "รูปแบบการแสดงภูมิภาคของเซิร์ฟเวอร์ ใช้ <city> <region> <region_code> <country> ได้");
            this.RegionFormatLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RegionFormatLabel.Size = new System.Drawing.Size(76, 13);
            this.RegionFormatLabel.TabIndex = 17;
            this.RegionFormatLabel.Text = "รูปแบบชื่อภูมิภาค";
            this.Helper.SetToolTip(this.RegionFormatLabel, "ต้องมีอย่างน้อย 6 ตัวอักษร ไม่แนะนำให้ใช้รหัสผ่านหลักของคุณ\r\n\r\n");
            // 
            // RegionFormatTB
            // 
            this.SettingsLayoutPanel.SetFlowBreak(this.RegionFormatTB, true);
            this.RegionFormatTB.Location = new System.Drawing.Point(129, 222);
            this.RegionFormatTB.Name = "RegionFormatTB";
            this.RegionFormatTB.Size = new System.Drawing.Size(152, 20);
            this.RegionFormatTB.TabIndex = 18;
            this.Helper.SetToolTip(this.RegionFormatTB, "ต้องมีอย่างน้อย 6 ตัวอักษร ไม่แนะนำให้ใช้รหัสผ่านหลักของคุณ");
            this.RegionFormatTB.TextChanged += new System.EventHandler(this.RegionFormatTB_TextChanged);
            // 
            // MRGLabel
            // 
            this.MRGLabel.AutoSize = true;
            this.MRGLabel.Location = new System.Drawing.Point(15, 249);
            this.MRGLabel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.MRGLabel.Name = "MRGLabel";
            this.Helper.SetToolTip(this.MRGLabel, "จำนวนเกมที่จำไว้ในรายการ เกมที่เพิ่งเล่น");
            this.MRGLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.MRGLabel.Size = new System.Drawing.Size(101, 13);
            this.MRGLabel.TabIndex = 20;
            this.MRGLabel.Text = "จำนวนเกมล่าสุดที่จำไว้";
            // 
            // MaxRecentGamesNumber
            // 
            this.SettingsLayoutPanel.SetFlowBreak(this.MaxRecentGamesNumber, true);
            this.MaxRecentGamesNumber.Location = new System.Drawing.Point(129, 246);
            this.MaxRecentGamesNumber.Margin = new System.Windows.Forms.Padding(10, 1, 3, 0);
            this.MaxRecentGamesNumber.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.MaxRecentGamesNumber.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.MaxRecentGamesNumber.Name = "MaxRecentGamesNumber";
            this.MaxRecentGamesNumber.Size = new System.Drawing.Size(56, 20);
            this.MaxRecentGamesNumber.TabIndex = 19;
            this.MaxRecentGamesNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.MaxRecentGamesNumber.ValueChanged += new System.EventHandler(this.MaxRecentGamesNumber_ValueChanged);
            // 
            // RSLabel
            // 
            this.RSLabel.AutoSize = true;
            this.SettingsLayoutPanel.SetFlowBreak(this.RSLabel, true);
            this.RSLabel.Location = new System.Drawing.Point(15, 270);
            this.RSLabel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.RSLabel.Name = "RSLabel";
            this.RSLabel.Size = new System.Drawing.Size(263, 26);
            this.RSLabel.TabIndex = 12;
            this.RSLabel.Text = "การตั้งค่าบางอย่าง (เช่น Port ของ Web Server, ปิดจุดเตือนบัญชีไม่ได้ใช้นาน) ต้องเปิดโปรแกรมใหม่ถึงจะมีผล";
            // 
            // EncryptionSelectionButton
            // 
            this.SettingsLayoutPanel.SetFlowBreak(this.EncryptionSelectionButton, true);
            this.EncryptionSelectionButton.Location = new System.Drawing.Point(15, 299);
            this.EncryptionSelectionButton.Name = "EncryptionSelectionButton";
            this.Helper.SetToolTip(this.EncryptionSelectionButton, "เลือกใหม่ว่าจะเข้ารหัสไฟล์บัญชีแบบผูกกับเครื่อง หรือแบบล็อกด้วยรหัสผ่าน");
            this.EncryptionSelectionButton.Size = new System.Drawing.Size(263, 23);
            this.EncryptionSelectionButton.TabIndex = 23;
            this.EncryptionSelectionButton.Text = "เปลี่ยนวิธีเข้ารหัสข้อมูล";
            this.EncryptionSelectionButton.UseVisualStyleBackColor = true;
            this.EncryptionSelectionButton.Click += new System.EventHandler(this.EncryptionSelectionButton_Click);
            // 
            // WSPWLabel
            // 
            this.WSPWLabel.AutoSize = true;
            this.WSPWLabel.Location = new System.Drawing.Point(15, 223);
            this.WSPWLabel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.WSPWLabel.Name = "WSPWLabel";
            this.WSPWLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.WSPWLabel.Size = new System.Drawing.Size(108, 13);
            this.WSPWLabel.TabIndex = 15;
            this.WSPWLabel.Text = "รหัสผ่าน Web Server";
            this.Helper.SetToolTip(this.WSPWLabel, "ต้องมีอย่างน้อย 6 ตัวอักษร ไม่แนะนำให้ใช้รหัสผ่านหลักของคุณ\r\n\r\n");
            // 
            // PasswordTextBox
            // 
            this.PasswordTextBox.Location = new System.Drawing.Point(129, 222);
            this.PasswordTextBox.Name = "PasswordTextBox";
            this.PasswordTextBox.Size = new System.Drawing.Size(152, 20);
            this.PasswordTextBox.TabIndex = 16;
            this.Helper.SetToolTip(this.PasswordTextBox, "ต้องมีอย่างน้อย 6 ตัวอักษร ไม่แนะนำให้ใช้รหัสผ่านหลักของคุณ");
            this.PasswordTextBox.TextChanged += new System.EventHandler(this.PasswordTextBox_TextChanged);
            // 
            // SettingsTC
            // 
            this.SettingsTC.Controls.Add(this.GeneralTab);
            this.SettingsTC.Controls.Add(this.DeveloperTab);
            this.SettingsTC.Controls.Add(this.MiscellaneousTab);
            this.SettingsTC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SettingsTC.Location = new System.Drawing.Point(0, 0);
            this.SettingsTC.Name = "SettingsTC";
            this.SettingsTC.SelectedIndex = 0;
            this.SettingsTC.Size = new System.Drawing.Size(317, 369);
            this.SettingsTC.TabIndex = 18;
            // 
            // GeneralTab
            // 
            this.GeneralTab.Controls.Add(this.SettingsLayoutPanel);
            this.GeneralTab.Location = new System.Drawing.Point(4, 25);
            this.GeneralTab.Name = "GeneralTab";
            this.GeneralTab.Padding = new System.Windows.Forms.Padding(3);
            this.GeneralTab.Size = new System.Drawing.Size(309, 340);
            this.GeneralTab.TabIndex = 0;
            this.GeneralTab.Text = "ทั่วไป";
            this.GeneralTab.UseVisualStyleBackColor = true;
            // 
            // DeveloperTab
            // 
            this.DeveloperTab.BackColor = System.Drawing.Color.Transparent;
            this.DeveloperTab.Controls.Add(this.DevSettingsLayoutPanel);
            this.DeveloperTab.Location = new System.Drawing.Point(4, 25);
            this.DeveloperTab.Name = "DeveloperTab";
            this.DeveloperTab.Padding = new System.Windows.Forms.Padding(3);
            this.DeveloperTab.Size = new System.Drawing.Size(309, 340);
            this.DeveloperTab.TabIndex = 1;
            this.DeveloperTab.Text = "นักพัฒนา";
            // 
            // DevSettingsLayoutPanel
            // 
            this.DevSettingsLayoutPanel.BackColor = System.Drawing.Color.Transparent;
            this.DevSettingsLayoutPanel.Controls.Add(this.EnableDMCB);
            this.DevSettingsLayoutPanel.Controls.Add(this.EnableWSCB);
            this.DevSettingsLayoutPanel.Controls.Add(this.PortLabel);
            this.DevSettingsLayoutPanel.Controls.Add(this.PortNumber);
            this.DevSettingsLayoutPanel.Controls.Add(this.ERRPCB);
            this.DevSettingsLayoutPanel.Controls.Add(this.AllowGCCB);
            this.DevSettingsLayoutPanel.Controls.Add(this.AllowGACB);
            this.DevSettingsLayoutPanel.Controls.Add(this.AllowLACB);
            this.DevSettingsLayoutPanel.Controls.Add(this.AllowAECB);
            this.DevSettingsLayoutPanel.Controls.Add(this.DisableImagesCB);
            this.DevSettingsLayoutPanel.Controls.Add(this.AllowExternalConnectionsCB);
            this.DevSettingsLayoutPanel.Controls.Add(this.WSPWLabel);
            this.DevSettingsLayoutPanel.Controls.Add(this.PasswordTextBox);
            this.DevSettingsLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DevSettingsLayoutPanel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.DevSettingsLayoutPanel.Location = new System.Drawing.Point(3, 3);
            this.DevSettingsLayoutPanel.Name = "DevSettingsLayoutPanel";
            this.DevSettingsLayoutPanel.Padding = new System.Windows.Forms.Padding(12);
            this.DevSettingsLayoutPanel.Size = new System.Drawing.Size(303, 334);
            this.DevSettingsLayoutPanel.TabIndex = 2;
            // 
            // EnableDMCB
            // 
            this.EnableDMCB.AutoSize = true;
            this.DevSettingsLayoutPanel.SetFlowBreak(this.EnableDMCB, true);
            this.EnableDMCB.Location = new System.Drawing.Point(15, 15);
            this.EnableDMCB.Name = "EnableDMCB";
            this.Helper.SetToolTip(this.EnableDMCB, "เปิดเมนูขั้นสูงเพิ่มในคลิกขวา (คัดลอก cookie, ตั๋วเข้าเกม, ลิงก์ ฯลฯ)");
            this.EnableDMCB.Size = new System.Drawing.Size(141, 17);
            this.EnableDMCB.TabIndex = 5;
            this.EnableDMCB.Text = "เปิดโหมดนักพัฒนา";
            this.EnableDMCB.UseVisualStyleBackColor = true;
            this.EnableDMCB.CheckedChanged += new System.EventHandler(this.EnableDMCB_CheckedChanged);
            // 
            // EnableWSCB
            // 
            this.EnableWSCB.AutoSize = true;
            this.EnableWSCB.Location = new System.Drawing.Point(15, 38);
            this.EnableWSCB.Margin = new System.Windows.Forms.Padding(3, 3, 35, 3);
            this.EnableWSCB.Name = "EnableWSCB";
            this.Helper.SetToolTip(this.EnableWSCB, "เปิด Web Server ในเครื่อง ให้สคริปต์หรือโปรแกรมอื่นสั่งงานโปรแกรมนี้ผ่าน HTTP ได้");
            this.EnableWSCB.Size = new System.Drawing.Size(119, 17);
            this.EnableWSCB.TabIndex = 6;
            this.EnableWSCB.Text = "เปิด Web Server";
            this.EnableWSCB.UseVisualStyleBackColor = true;
            this.EnableWSCB.CheckedChanged += new System.EventHandler(this.EnableWSCB_CheckedChanged);
            // 
            // PortLabel
            // 
            this.PortLabel.AutoSize = true;
            this.PortLabel.Location = new System.Drawing.Point(172, 39);
            this.PortLabel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.PortLabel.Name = "PortLabel";
            this.Helper.SetToolTip(this.PortLabel, "Port ของ Web Server (ค่าเริ่มต้น 7963)");
            this.PortLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.PortLabel.Size = new System.Drawing.Size(26, 13);
            this.PortLabel.TabIndex = 9;
            this.PortLabel.Text = "Port";
            // 
            // PortNumber
            // 
            this.DevSettingsLayoutPanel.SetFlowBreak(this.PortNumber, true);
            this.PortNumber.Location = new System.Drawing.Point(204, 36);
            this.PortNumber.Margin = new System.Windows.Forms.Padding(3, 1, 3, 0);
            this.PortNumber.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.PortNumber.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.PortNumber.Name = "PortNumber";
            this.PortNumber.Size = new System.Drawing.Size(56, 20);
            this.PortNumber.TabIndex = 8;
            this.PortNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.PortNumber.ValueChanged += new System.EventHandler(this.PortNumber_ValueChanged);
            // 
            // ERRPCB
            // 
            this.ERRPCB.AutoSize = true;
            this.DevSettingsLayoutPanel.SetFlowBreak(this.ERRPCB, true);
            this.ERRPCB.Location = new System.Drawing.Point(15, 61);
            this.ERRPCB.Name = "ERRPCB";
            this.Helper.SetToolTip(this.ERRPCB, "บังคับให้ทุกคำสั่งที่ส่งมาที่ Web Server ต้องมีรหัสผ่าน");
            this.ERRPCB.Size = new System.Drawing.Size(190, 17);
            this.ERRPCB.TabIndex = 17;
            this.ERRPCB.Text = "ทุกคำขอต้องใส่รหัสผ่าน";
            this.ERRPCB.UseVisualStyleBackColor = true;
            this.ERRPCB.CheckedChanged += new System.EventHandler(this.ERRPCB_CheckedChanged);
            // 
            // AllowGCCB
            // 
            this.AllowGCCB.AutoSize = true;
            this.DevSettingsLayoutPanel.SetFlowBreak(this.AllowGCCB, true);
            this.AllowGCCB.Location = new System.Drawing.Point(15, 84);
            this.AllowGCCB.Name = "AllowGCCB";
            this.Helper.SetToolTip(this.AllowGCCB, "อนุญาตให้ดึง cookie ของบัญชีผ่าน Web Server\r\nอันตราย: เปิดเฉพาะเมื่อจำเป็นจริง ๆ");
            this.AllowGCCB.Size = new System.Drawing.Size(143, 17);
            this.AllowGCCB.TabIndex = 7;
            this.AllowGCCB.Text = "อนุญาต GetCookie";
            this.AllowGCCB.UseVisualStyleBackColor = true;
            this.AllowGCCB.CheckedChanged += new System.EventHandler(this.AllowGCCB_CheckedChanged);
            // 
            // AllowGACB
            // 
            this.AllowGACB.AutoSize = true;
            this.DevSettingsLayoutPanel.SetFlowBreak(this.AllowGACB, true);
            this.AllowGACB.Location = new System.Drawing.Point(15, 107);
            this.AllowGACB.Name = "AllowGACB";
            this.Helper.SetToolTip(this.AllowGACB, "อนุญาตให้ดึงรายชื่อบัญชีผ่าน Web Server");
            this.AllowGACB.Size = new System.Drawing.Size(155, 17);
            this.AllowGACB.TabIndex = 12;
            this.AllowGACB.Text = "อนุญาต GetAccounts";
            this.AllowGACB.UseVisualStyleBackColor = true;
            this.AllowGACB.CheckedChanged += new System.EventHandler(this.AllowGACB_CheckedChanged);
            // 
            // AllowLACB
            // 
            this.AllowLACB.AutoSize = true;
            this.DevSettingsLayoutPanel.SetFlowBreak(this.AllowLACB, true);
            this.AllowLACB.Location = new System.Drawing.Point(15, 130);
            this.AllowLACB.Name = "AllowLACB";
            this.Helper.SetToolTip(this.AllowLACB, "อนุญาตให้สั่งเปิดเกมด้วยบัญชีผ่าน Web Server");
            this.AllowLACB.Size = new System.Drawing.Size(169, 17);
            this.AllowLACB.TabIndex = 13;
            this.AllowLACB.Text = "อนุญาต LaunchAccount";
            this.AllowLACB.UseVisualStyleBackColor = true;
            this.AllowLACB.CheckedChanged += new System.EventHandler(this.AllowLACB_CheckedChanged);
            // 
            // AllowAECB
            // 
            this.AllowAECB.AutoSize = true;
            this.DevSettingsLayoutPanel.SetFlowBreak(this.AllowAECB, true);
            this.AllowAECB.Location = new System.Drawing.Point(15, 153);
            this.AllowAECB.Name = "AllowAECB";
            this.Helper.SetToolTip(this.AllowAECB, "อนุญาตให้แก้ชื่อเล่น คำอธิบาย และข้อมูลเสริมของบัญชีผ่าน Web Server");
            this.AllowAECB.Size = new System.Drawing.Size(198, 17);
            this.AllowAECB.TabIndex = 14;
            this.AllowAECB.Text = "อนุญาตให้แก้ไขข้อมูลบัญชี";
            this.AllowAECB.UseVisualStyleBackColor = true;
            this.AllowAECB.CheckedChanged += new System.EventHandler(this.AllowAECB_CheckedChanged);
            // 
            // DisableImagesCB
            // 
            this.DisableImagesCB.AutoSize = true;
            this.DevSettingsLayoutPanel.SetFlowBreak(this.DisableImagesCB, true);
            this.DisableImagesCB.Location = new System.Drawing.Point(15, 176);
            this.DisableImagesCB.Name = "DisableImagesCB";
            this.Helper.SetToolTip(this.DisableImagesCB, "ไม่โหลดรูปอวาตาร์และรูปเกม ช่วยลดการใช้แรม");
            this.DisableImagesCB.Size = new System.Drawing.Size(201, 17);
            this.DisableImagesCB.TabIndex = 18;
            this.DisableImagesCB.Text = "ไม่โหลดรูปภาพ [ประหยัดแรม]";
            this.DisableImagesCB.UseVisualStyleBackColor = true;
            this.DisableImagesCB.CheckedChanged += new System.EventHandler(this.DisableImagesCB_CheckedChanged);
            // 
            // AllowExternalConnectionsCB
            // 
            this.AllowExternalConnectionsCB.AutoSize = true;
            this.DevSettingsLayoutPanel.SetFlowBreak(this.AllowExternalConnectionsCB, true);
            this.AllowExternalConnectionsCB.Location = new System.Drawing.Point(15, 199);
            this.AllowExternalConnectionsCB.Name = "AllowExternalConnectionsCB";
            this.Helper.SetToolTip(this.AllowExternalConnectionsCB, "ให้เครื่องอื่นในเครือข่ายเชื่อมต่อ Web Server ได้\r\nอันตราย: ต้องตั้งรหัสผ่านก่อนเปิด");
            this.AllowExternalConnectionsCB.Size = new System.Drawing.Size(154, 17);
            this.AllowExternalConnectionsCB.TabIndex = 19;
            this.AllowExternalConnectionsCB.Text = "อนุญาตให้เครื่องอื่นเชื่อมต่อ";
            this.AllowExternalConnectionsCB.UseVisualStyleBackColor = true;
            this.AllowExternalConnectionsCB.CheckedChanged += new System.EventHandler(this.AllowExternalConnectionsCB_CheckedChanged);
            // 
            // MiscellaneousTab
            // 
            this.MiscellaneousTab.Controls.Add(this.MiscellaneousFlowPanel);
            this.MiscellaneousTab.Location = new System.Drawing.Point(4, 25);
            this.MiscellaneousTab.Name = "MiscellaneousTab";
            this.MiscellaneousTab.Padding = new System.Windows.Forms.Padding(3);
            this.MiscellaneousTab.Size = new System.Drawing.Size(309, 340);
            this.MiscellaneousTab.TabIndex = 2;
            this.MiscellaneousTab.Text = "อื่น ๆ";
            this.MiscellaneousTab.UseVisualStyleBackColor = true;
            // 
            // MiscellaneousFlowPanel
            // 
            this.MiscellaneousFlowPanel.Controls.Add(this.PresenceCB);
            this.MiscellaneousFlowPanel.Controls.Add(this.PresenceUpdateLabel);
            this.MiscellaneousFlowPanel.Controls.Add(this.PresenceUpdateRateNum);
            this.MiscellaneousFlowPanel.Controls.Add(this.UnlockFPSCB);
            this.MiscellaneousFlowPanel.Controls.Add(this.FPSCapLabel);
            this.MiscellaneousFlowPanel.Controls.Add(this.MaxFPSValue);
            this.MiscellaneousFlowPanel.Controls.Add(this.OverrideWithCustomCB);
            this.MiscellaneousFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MiscellaneousFlowPanel.Location = new System.Drawing.Point(3, 3);
            this.MiscellaneousFlowPanel.Name = "MiscellaneousFlowPanel";
            this.MiscellaneousFlowPanel.Padding = new System.Windows.Forms.Padding(12);
            this.MiscellaneousFlowPanel.Size = new System.Drawing.Size(303, 334);
            this.MiscellaneousFlowPanel.TabIndex = 1;
            // 
            // PresenceCB
            // 
            this.PresenceCB.AutoSize = true;
            this.PresenceCB.Location = new System.Drawing.Point(15, 15);
            this.PresenceCB.Name = "PresenceCB";
            this.Helper.SetToolTip(this.PresenceCB, "แสดงว่าแต่ละบัญชีออนไลน์ อยู่ในเกม หรือออฟไลน์");
            this.PresenceCB.Size = new System.Drawing.Size(144, 17);
            this.PresenceCB.TabIndex = 13;
            this.PresenceCB.Text = "แสดงสถานะออนไลน์ของบัญชี";
            this.PresenceCB.UseVisualStyleBackColor = true;
            this.PresenceCB.CheckedChanged += new System.EventHandler(this.PresenceCB_CheckedChanged);
            // 
            // PresenceUpdateLabel
            // 
            this.PresenceUpdateLabel.AutoSize = true;
            this.PresenceUpdateLabel.Location = new System.Drawing.Point(165, 16);
            this.PresenceUpdateLabel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.PresenceUpdateLabel.Name = "PresenceUpdateLabel";
            this.Helper.SetToolTip(this.PresenceUpdateLabel, "ความถี่ในการอัปเดตสถานะออนไลน์ (นาที)");
            this.PresenceUpdateLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.PresenceUpdateLabel.Size = new System.Drawing.Size(69, 13);
            this.PresenceUpdateLabel.TabIndex = 15;
            this.PresenceUpdateLabel.Text = "รีเฟรชทุก (นาที)";
            // 
            // PresenceUpdateRateNum
            // 
            this.MiscellaneousFlowPanel.SetFlowBreak(this.PresenceUpdateRateNum, true);
            this.PresenceUpdateRateNum.Location = new System.Drawing.Point(240, 13);
            this.PresenceUpdateRateNum.Margin = new System.Windows.Forms.Padding(3, 1, 3, 0);
            this.PresenceUpdateRateNum.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.PresenceUpdateRateNum.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.PresenceUpdateRateNum.Name = "PresenceUpdateRateNum";
            this.PresenceUpdateRateNum.Size = new System.Drawing.Size(44, 20);
            this.PresenceUpdateRateNum.TabIndex = 14;
            this.PresenceUpdateRateNum.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.PresenceUpdateRateNum.ValueChanged += new System.EventHandler(this.PresenceUpdateRateNum_ValueChanged);
            // 
            // UnlockFPSCB
            // 
            this.UnlockFPSCB.AutoSize = true;
            this.UnlockFPSCB.Location = new System.Drawing.Point(15, 38);
            this.UnlockFPSCB.Margin = new System.Windows.Forms.Padding(3, 3, 60, 3);
            this.UnlockFPSCB.Name = "UnlockFPSCB";
            this.Helper.SetToolTip(this.UnlockFPSCB, "ปลดล็อกเฟรมเรตของ Roblox ให้เกิน 60 FPS");
            this.UnlockFPSCB.Size = new System.Drawing.Size(83, 17);
            this.UnlockFPSCB.TabIndex = 0;
            this.UnlockFPSCB.Text = "ปลดล็อก FPS";
            this.UnlockFPSCB.UseVisualStyleBackColor = true;
            this.UnlockFPSCB.CheckedChanged += new System.EventHandler(this.UnlockFPSCB_CheckedChanged);
            // 
            // FPSCapLabel
            // 
            this.FPSCapLabel.AutoSize = true;
            this.FPSCapLabel.Location = new System.Drawing.Point(161, 39);
            this.FPSCapLabel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.FPSCapLabel.Name = "FPSCapLabel";
            this.Helper.SetToolTip(this.FPSCapLabel, "FPS สูงสุดที่ยอมให้ Roblox ใช้ (ใส่ต่ำ ๆ เพื่อลดการใช้เครื่อง)");
            this.FPSCapLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.FPSCapLabel.Size = new System.Drawing.Size(50, 13);
            this.FPSCapLabel.TabIndex = 11;
            this.FPSCapLabel.Text = "FPS สูงสุด";
            // 
            // MaxFPSValue
            // 
            this.MiscellaneousFlowPanel.SetFlowBreak(this.MaxFPSValue, true);
            this.MaxFPSValue.Location = new System.Drawing.Point(217, 36);
            this.MaxFPSValue.Margin = new System.Windows.Forms.Padding(3, 1, 3, 0);
            this.MaxFPSValue.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.MaxFPSValue.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.MaxFPSValue.Name = "MaxFPSValue";
            this.MaxFPSValue.Size = new System.Drawing.Size(56, 20);
            this.MaxFPSValue.TabIndex = 10;
            this.MaxFPSValue.Value = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.MaxFPSValue.ValueChanged += new System.EventHandler(this.MaxFPSValue_ValueChanged);
            // 
            // OverrideWithCustomCB
            // 
            this.OverrideWithCustomCB.AutoSize = true;
            this.OverrideWithCustomCB.Location = new System.Drawing.Point(15, 61);
            this.OverrideWithCustomCB.Margin = new System.Windows.Forms.Padding(3, 3, 60, 3);
            this.OverrideWithCustomCB.Name = "OverrideWithCustomCB";
            this.Helper.SetToolTip(this.OverrideWithCustomCB, "ใช้ไฟล์ ClientAppSettings.json ของคุณเองแทนค่าที่โปรแกรมตั้งให้");
            this.OverrideWithCustomCB.Size = new System.Drawing.Size(169, 17);
            this.OverrideWithCustomCB.TabIndex = 12;
            this.OverrideWithCustomCB.Text = "ใช้ ClientAppSettings ของตัวเอง";
            this.OverrideWithCustomCB.UseVisualStyleBackColor = true;
            this.OverrideWithCustomCB.CheckedChanged += new System.EventHandler(this.OverrideWithCustomCB_CheckedChanged);
            // 
            // CustomClientSettingsDialog
            // 
            this.CustomClientSettingsDialog.DefaultExt = "json";
            this.CustomClientSettingsDialog.FileName = "ClientAppSettings.json";
            this.CustomClientSettingsDialog.Filter = "Json Files|*.json|All Files|*.*";
            // 
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(317, 369);
            this.Controls.Add(this.SettingsTC);
            this.MinimumSize = new System.Drawing.Size(333, 408);
            this.Name = "SettingsForm";
            this.ShowIcon = false;
            this.Text = "ตั้งค่า";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SettingsForm_FormClosing);
            this.Load += new System.EventHandler(this.SettingsForm_Load);
            this.SettingsLayoutPanel.ResumeLayout(false);
            this.SettingsLayoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LaunchDelayNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MaxRecentGamesNumber)).EndInit();
            this.SettingsTC.ResumeLayout(false);
            this.GeneralTab.ResumeLayout(false);
            this.DeveloperTab.ResumeLayout(false);
            this.DevSettingsLayoutPanel.ResumeLayout(false);
            this.DevSettingsLayoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PortNumber)).EndInit();
            this.MiscellaneousTab.ResumeLayout(false);
            this.MiscellaneousFlowPanel.ResumeLayout(false);
            this.MiscellaneousFlowPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PresenceUpdateRateNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MaxFPSValue)).EndInit();
            this.ResumeLayout(false);

        }

#endregion

        private System.Windows.Forms.FlowLayoutPanel SettingsLayoutPanel;
        private System.Windows.Forms.CheckBox AsyncJoinCB;
        private System.Windows.Forms.CheckBox SavePasswordCB;
        private System.Windows.Forms.CheckBox DisableAgingAlertCB;
        private System.Windows.Forms.CheckBox HideMRobloxCB;
        private System.Windows.Forms.Label DelayLabel;
        private System.Windows.Forms.NumericUpDown LaunchDelayNumber;
        private System.Windows.Forms.ToolTip Helper;
        private System.Windows.Forms.TabPage GeneralTab;
        private System.Windows.Forms.TabPage DeveloperTab;
        private System.Windows.Forms.FlowLayoutPanel DevSettingsLayoutPanel;
        private System.Windows.Forms.CheckBox EnableDMCB;
        private System.Windows.Forms.CheckBox EnableWSCB;
        private System.Windows.Forms.Label PortLabel;
        private System.Windows.Forms.NumericUpDown PortNumber;
        private System.Windows.Forms.CheckBox AllowGCCB;
        private System.Windows.Forms.CheckBox AllowGACB;
        private System.Windows.Forms.CheckBox AllowLACB;
        private System.Windows.Forms.CheckBox AllowAECB;
        private System.Windows.Forms.Label WSPWLabel;
        private System.Windows.Forms.TextBox PasswordTextBox;
        private System.Windows.Forms.CheckBox ERRPCB;
        private System.Windows.Forms.Label RSLabel;
        private System.Windows.Forms.Label RegionFormatLabel;
        private System.Windows.Forms.TextBox RegionFormatTB;
        private System.Windows.Forms.Label MRGLabel;
        private System.Windows.Forms.NumericUpDown MaxRecentGamesNumber;
        private System.Windows.Forms.CheckBox StartOnPCStartup;
        private System.Windows.Forms.CheckBox DisableImagesCB;
        private System.Windows.Forms.CheckBox ShuffleLowestServerCB;
        private NBTabControl SettingsTC;
        private System.Windows.Forms.CheckBox AllowExternalConnectionsCB;
        private System.Windows.Forms.TabPage MiscellaneousTab;
        private System.Windows.Forms.FlowLayoutPanel MiscellaneousFlowPanel;
        private System.Windows.Forms.CheckBox UnlockFPSCB;
        private System.Windows.Forms.Label FPSCapLabel;
        private System.Windows.Forms.NumericUpDown MaxFPSValue;
        private System.Windows.Forms.CheckBox OverrideWithCustomCB;
        private System.Windows.Forms.Button EncryptionSelectionButton;
        private System.Windows.Forms.CheckBox MultiRobloxCB;
        private System.Windows.Forms.CheckBox PresenceCB;
        private System.Windows.Forms.Label PresenceUpdateLabel;
        private System.Windows.Forms.NumericUpDown PresenceUpdateRateNum;
        private System.Windows.Forms.OpenFileDialog CustomClientSettingsDialog;
        private System.Windows.Forms.CheckBox AutoCookieRefreshCB;
    }
}