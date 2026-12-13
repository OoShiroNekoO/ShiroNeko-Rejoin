using RBX_Alt_Manager.Forms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace RBX_Alt_Manager
{
    public partial class ImportForm : Form
    {
        public ImportForm()
        {
            AccountManager.SetDarkBar(Handle);

            InitializeComponent();
            this.Rescale();
            BuildCookieUI();
        }

        public void ApplyTheme()
        {
            BackColor = ThemeEditor.FormsBackground;
            ForeColor = ThemeEditor.FormsForeground;
            RBX_Alt_Manager.Classes.ModernSkin.Apply(this);

            foreach (Control control in this.Controls)
            {
                if (control is Button || control is CheckBox)
                {
                    if (control is Button)
                    {
                        Button b = control as Button;
                        b.FlatStyle = ThemeEditor.ButtonStyle;
                        b.FlatAppearance.BorderColor = ThemeEditor.ButtonsBorder;
                    }

                    if (!(control is CheckBox)) control.BackColor = ThemeEditor.ButtonsBackground;
                    control.ForeColor = ThemeEditor.ButtonsForeground;
                }
                else if (control is TextBox || control is RichTextBox)
                {
                    if (control is Classes.BorderedTextBox)
                    {
                        Classes.BorderedTextBox b = control as Classes.BorderedTextBox;
                        b.BorderColor = ThemeEditor.TextBoxesBorder;
                    }

                    if (control is Classes.BorderedRichTextBox)
                    {
                        Classes.BorderedRichTextBox b = control as Classes.BorderedRichTextBox;
                        b.BorderColor = ThemeEditor.TextBoxesBorder;
                    }

                    control.BackColor = ThemeEditor.TextBoxesBackground;
                    control.ForeColor = ThemeEditor.TextBoxesForeground;
                }
                else if (control is Label)
                {
                    control.BackColor = ThemeEditor.LabelTransparent ? Color.Transparent : ThemeEditor.LabelBackground;
                    control.ForeColor = ThemeEditor.LabelForeground;
                }
                else if (control is ListBox)
                {
                    control.BackColor = ThemeEditor.ButtonsBackground;
                    control.ForeColor = ThemeEditor.ButtonsForeground;
                }
            }
        }

        private void ImportForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }

        private Button FileButton;
        private Label StatusLabel;
        private bool Importing;

        // Thai labels, bigger window, a file picker and a status line. Built here so the Designer file stays untouched.
        private void BuildCookieUI()
        {
            Text = "เพิ่มบัญชีด้วย Cookie";
            MinimumSize = new Size(Classes.Palette.S(560), Classes.Palette.S(320));
            ClientSize = new Size(Classes.Palette.S(680), Classes.Palette.S(400));
            StartPosition = FormStartPosition.CenterScreen;

            int pad = Classes.Palette.S(14), btnH = Classes.Palette.S(34);

            label1.AutoSize = false;
            label1.Font = Classes.Palette.F(9.25f);
            label1.Text = "วาง .ROBLOSECURITY cookie บรรทัดละ 1 บัญชี (รองรับรูปแบบ user:pass:cookie) หรือเลือกไฟล์ .txt";
            label1.SetBounds(pad, pad, ClientSize.Width - pad * 2, Classes.Palette.S(22));
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            Accounts.Font = new Font("Consolas", 9.5f * (Program.ScaleFonts ? Program.Scale : 1f));
            Accounts.WordWrap = false;
            Accounts.DetectUrls = false;
            Accounts.BorderStyle = BorderStyle.None;
            Accounts.SetBounds(pad, label1.Bottom + Classes.Palette.S(8), ClientSize.Width - pad * 2, ClientSize.Height - label1.Bottom - Classes.Palette.S(8) - btnH - pad * 2);

            ImportButton.SetBounds(pad, ClientSize.Height - pad - btnH, Classes.Palette.S(150), btnH);
            Classes.ButtonSkin.Apply(ImportButton, Classes.ButtonLook.Gold, "เพิ่มบัญชี", 10f);

            FileButton = new Button { Name = "FileButton", Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            FileButton.SetBounds(ImportButton.Right + Classes.Palette.S(10), ImportButton.Top, Classes.Palette.S(150), btnH);
            FileButton.Click += FileButton_Click;
            Controls.Add(FileButton);
            Classes.ButtonSkin.Apply(FileButton, Classes.ButtonLook.Ghost, "เลือกไฟล์ .txt");

            StatusLabel = new Label { AutoSize = false, TextAlign = ContentAlignment.MiddleRight, Font = Classes.Palette.F(9.25f), Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            StatusLabel.SetBounds(FileButton.Right + Classes.Palette.S(10), ImportButton.Top, ClientSize.Width - FileButton.Right - Classes.Palette.S(10) - pad, btnH);
            Controls.Add(StatusLabel);
        }

        private void FileButton_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog { Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*", Multiselect = true, Title = "เลือกไฟล์ cookie" };

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            System.Text.StringBuilder text = new System.Text.StringBuilder(Accounts.Text.TrimEnd());

            foreach (string file in dialog.FileNames)
                try
                {
                    if (text.Length > 0) text.Append('\n');

                    text.Append(System.IO.File.ReadAllText(file).Trim());
                }
                catch (Exception x) { MessageBox.Show(this, $"อ่านไฟล์ไม่ได้: {System.IO.Path.GetFileName(file)}\n{x.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }

            Accounts.Text = text.ToString();
        }

        /// <summary>Pulls the cookie out of one pasted line: a bare token, a full "_|WARNING:...|token" value, or user:pass:cookie.</summary>
        public static string ExtractCookie(string Line)
        {
            Line = (Line ?? string.Empty).Trim().Trim('"', '\'', ';');

            if (Line.Length == 0) return null;

            int warning = Line.IndexOf("_|WARNING:", StringComparison.Ordinal);

            if (warning >= 0)
                Line = Line.Substring(warning);
            else if (Line.StartsWith(".ROBLOSECURITY=", StringComparison.OrdinalIgnoreCase))
                Line = Line.Substring(".ROBLOSECURITY=".Length);

            int end = Line.IndexOfAny(new[] { ' ', '\t', ';' });

            if (end > 0) Line = Line.Substring(0, end);

            return Line.Length < 50 ? null : Line; // far too short to be a session cookie
        }

        private async void ImportButton_Click(object sender, EventArgs e)
        {
            if (Importing) return;

            string[] lines = Accounts.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            System.Collections.Generic.List<string> cookies = new System.Collections.Generic.List<string>();
            int skipped = 0;

            foreach (string line in lines)
            {
                if (line.Trim().StartsWith("✓") || line.Trim().StartsWith("✗")) continue; // result lines from the previous run

                string cookie = ExtractCookie(line);

                if (cookie == null) skipped++;
                else if (!cookies.Contains(cookie)) cookies.Add(cookie);
            }

            if (cookies.Count == 0)
            {
                StatusLabel.Text = "ไม่พบ cookie ในข้อความที่วาง";
                return;
            }

            Importing = true;
            ImportButton.Enabled = FileButton.Enabled = false;
            Accounts.ReadOnly = true;
            Accounts.Text = string.Empty; // never leave cookies on screen after import

            int added = 0, failed = 0;

            try
            {
                for (int i = 0; i < cookies.Count; i++)
                {
                    StatusLabel.Text = $"กำลังตรวจสอบ {i + 1}/{cookies.Count}...";

                    string cookie = cookies[i];
                    Account account = null;

                    try { account = await System.Threading.Tasks.Task.Run(() => AccountManager.AddAccount(cookie)); }
                    catch (Exception x) { Program.Logger.Error($"Cookie import failed: {x.Message}"); }

                    if (account != null) { added++; Accounts.AppendText($"✓ {account.Username}\n"); }
                    else { failed++; Accounts.AppendText($"✗ cookie ลำดับที่ {i + 1} ใช้ไม่ได้หรือหมดอายุ\n"); }
                }
            }
            finally
            {
                Importing = false;
                ImportButton.Enabled = FileButton.Enabled = true;
                Accounts.ReadOnly = false;
                StatusLabel.Text = $"สำเร็จ {added} • ล้มเหลว {failed}" + (skipped > 0 ? $" • ข้าม {skipped} บรรทัด" : "");
            }
        }
    }
}