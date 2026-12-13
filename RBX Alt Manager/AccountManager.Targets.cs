using BrightIdeasSoftware;
using RBX_Alt_Manager.Classes;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace RBX_Alt_Manager
{
    // เกม/เซิร์ฟเฉพาะบัญชี: แต่ละบัญชีเก็บเลขเกม + ลิงก์เซิร์ฟของตัวเองไว้ใน Account.Fields ได้
    // บัญชีที่ตั้งไว้จะเข้าเกมนั้นเสมอ บัญชีที่ไม่ได้ตั้งใช้เลขเกม/ลิงก์ในช่องด้านบนเหมือนเดิม
    public partial class AccountManager
    {
        private const string TargetPlaceField = "RejoinPlace", TargetJobField = "RejoinJob";

        private static bool HasOwnTarget(Account account) => long.TryParse(account.GetField(TargetPlaceField), out long place) && place > 0;

        /// <summary>The game and server this account joins: its own target when one is set, otherwise the one typed at the top when Start was pressed.</summary>
        private (long Place, string Job) TargetOf(Account account) =>
            long.TryParse(account.GetField(TargetPlaceField), out long place) && place > 0
                ? (place, account.GetField(TargetJobField))
                : (RejoinPlace, RejoinJob);

        /// <summary>Reads the place id box: a plain number or any roblox.com/games/&lt;id&gt; link.</summary>
        private bool TryParsePlaceInput(out long place)
        {
            Match link = Regex.Match(PlaceID.Text, @"/games/(\d+)");
            string digits = link.Success ? link.Groups[1].Value : Regex.Replace(PlaceID.Text, "[^0-9]", "");

            return long.TryParse(digits, out place) && place > 0;
        }

        private void BuildTargetMenu()
        {
            ToolStripMenuItem set = new ToolStripMenuItem("ใช้เกม + เซิร์ฟในช่องด้านบน กับบัญชีที่เลือก");
            ToolStripMenuItem clear = new ToolStripMenuItem("ล้างเกมเฉพาะบัญชี (กลับไปใช้ช่องด้านบน)");

            set.Click += (s, e) => SetOwnTarget(SelectedTargetAccounts());
            clear.Click += (s, e) => ClearOwnTarget(SelectedTargetAccounts());

            AccountsStrip.Items.Insert(0, set);
            AccountsStrip.Items.Insert(1, clear);
            AccountsStrip.Items.Insert(2, new ToolStripSeparator());
            AccountsStrip.Opening += (s, e) => clear.Enabled = SelectedTargetAccounts().Any(HasOwnTarget);
        }

        /// <summary>Double-click editing of the place / server cells: the editor opens with the raw value instead of the display text.</summary>
        private void BuildTargetEditing()
        {
            PlaceColumn.Renderer = new TargetCellRenderer(false);
            JobColumn.Renderer = new TargetCellRenderer(true);

            // one click on the game cell opens the box to paste a link (double-click still works)
            AccountsView.CellClick += (s, e) =>
            {
                if ((e.Column != PlaceColumn && e.Column != JobColumn) || e.Item == null || e.ClickCount > 1 || (ModifierKeys & (Keys.Control | Keys.Shift)) != 0) return;

                AccountsView.StartCellEdit(e.Item, e.ColumnIndex);
            };

            AccountsView.CellEditStarting += (s, e) =>
            {
                if (!(e.RowObject is Account account) || (e.Column != PlaceColumn && e.Column != JobColumn)) return;

                string raw = !HasOwnTarget(account) ? string.Empty : e.Column == PlaceColumn ? account.GetField(TargetPlaceField) : account.GetField(TargetJobField);
                e.Control.Text = raw;
            };
        }

        /// <summary>
        /// ตั้งเกมเฉพาะบัญชีจากข้อความที่พิมพ์/วางในตาราง รับได้ทั้ง: เลขเกม, ลิงก์เกม, ลิงก์เซิร์ฟส่วนตัว (privateServerLinkCode) และลิงก์แชร์ (share?code=)
        /// ช่องเลขเกมว่าง = ล้าง (กลับไปใช้ช่องด้านบน)  •  ช่องเซิร์ฟว่าง = เซิร์ฟสาธารณะของเกมเดิม
        /// </summary>
        private void ApplyTargetInput(Account account, string text, bool ServerCell)
        {
            text = (text ?? string.Empty).Trim();

            if (text.Length == 0)
            {
                if (ServerCell) account.Fields.Remove(TargetJobField);
                else { account.Fields.Remove(TargetPlaceField); account.Fields.Remove(TargetJobField); }

                SaveAccounts();
                AfterTargetChange(new List<Account> { account });
                return;
            }

            long place;
            string job = null; // null = keep what the account already has

            Match share = ShareLinkPattern.Match(text);
            Match game = Regex.Match(text, @"/games/(\d+)");

            if (share.Success)
            {
                string error;
                Cursor = Cursors.WaitCursor;

                try { error = account.ResolveShareLink(share.Groups[1].Value, out place, out string linkCode); job = $"https://www.roblox.com/games/{place}/server?privateServerLinkCode={linkCode}"; }
                finally { Cursor = Cursors.Default; }

                if (error != null)
                {
                    MessageBox.Show(this, "เปิดลิงก์แชร์เซิร์ฟส่วนตัวไม่ได้: " + error + "\n\nลองเปิดลิงก์ในเบราว์เซอร์ แล้วคัดลอกลิงก์ที่มี privateServerLinkCode= มาวางแทน", "ShiroNeko Rejoin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else if (game.Success && long.TryParse(game.Groups[1].Value, out place))
                job = text.IndexOf("privateServerLinkCode=", StringComparison.OrdinalIgnoreCase) >= 0 ? text : string.Empty; // ลิงก์เกมเฉย ๆ = เซิร์ฟสาธารณะ
            else if (ServerCell && HasOwnTarget(account))
            {
                place = long.Parse(account.GetField(TargetPlaceField));
                job = text; // Job ID หรือรูปแบบอื่นที่ระบบเข้าเกมรองรับ
            }
            else if (!ServerCell && long.TryParse(Regex.Replace(text, "[^0-9]", ""), out place) && place > 0)
            {
                if (long.TryParse(account.GetField(TargetPlaceField), out long old) && old != place) job = string.Empty; // เปลี่ยนเกม ลิงก์เซิร์ฟของเกมเก่าใช้ไม่ได้แล้ว
            }
            else
            {
                MessageBox.Show(this, ServerCell
                    ? "วางลิงก์เซิร์ฟส่วนตัว หรือลิงก์แชร์ของเซิร์ฟ\n(ถ้ายังไม่ได้ตั้งเลขเกม ให้วางลิงก์ที่มี /games/<เลขเกม>/ หรือลิงก์แชร์)"
                    : "ใส่เลขเกม, ลิงก์เกม, ลิงก์เซิร์ฟส่วนตัว หรือลิงก์แชร์\nปล่อยว่าง = กลับไปใช้เกมในช่องด้านบน", "ShiroNeko Rejoin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            account.Fields[TargetPlaceField] = place.ToString();

            if (job != null)
            {
                if (job.Length > 0) account.Fields[TargetJobField] = job;
                else account.Fields.Remove(TargetJobField);
            }

            SaveAccounts();
            AfterTargetChange(new List<Account> { account });
        }

        /// <summary>
        /// ช่องเกมของบัญชี: ยังไม่ได้ตั้ง = ปุ่มเส้นประ "＋ ตั้งเกม"  •  ตั้งแล้ว = ป้ายทอง "✎ เลขเกม" (+ "เซิร์ฟส่วนตัว" ถ้ามีลิงก์เซิร์ฟ)
        /// กำลังเล่นด้วยเกมจากช่องด้านบน = เลขเกมตัวจาง ๆ พร้อมคำว่า (ช่องบน)
        /// </summary>
        private class TargetCellRenderer : BaseRenderer
        {
            private static readonly Font PillFont = Palette.F(8.75f, FontStyle.Bold);
            private readonly bool Server;

            public TargetCellRenderer(bool Server) { this.Server = Server; }

            public override void Render(Graphics g, Rectangle r)
            {
                DrawBackground(g, r);

                if (!(RowObject is Account account)) return;

                bool own = HasOwnTarget(account);
                string text = GetText();
                string label;
                Color color;
                bool dashed = false;

                if (Server)
                {
                    string job = own ? account.GetField(TargetJobField) : string.Empty;

                    if (job.Length > 0)
                    {
                        own = true;
                        label = job.IndexOf("privateServerLinkCode", StringComparison.OrdinalIgnoreCase) >= 0 || job.StartsWith("VIP:") ? "✎ เซิร์ฟส่วนตัว ✓" : "✎ Job " + (job.Length > 10 ? job.Substring(0, 10) + "…" : job);
                        color = Palette.Gold;
                    }
                    else if (!own && !string.IsNullOrEmpty(text))
                    {
                        label = (text.Contains("เซิร์ฟส่วนตัว: ✓") ? "เซิร์ฟส่วนตัว" : "เซิร์ฟสาธารณะ") + "  (ช่องบน)";
                        color = Palette.Muted;
                    }
                    else
                    {
                        own = false;
                        label = "＋ ใส่ลิงก์เซิร์ฟส่วนตัว";
                        color = Palette.Muted;
                        dashed = true;
                    }
                }
                else if (own)
                {
                    label = "✎ " + text + (account.GetField(TargetJobField).IndexOf("privateServerLinkCode", StringComparison.OrdinalIgnoreCase) >= 0 ? "  • เซิร์ฟส่วนตัว" : string.Empty);
                    color = Palette.Gold;
                }
                else if (!string.IsNullOrEmpty(text))
                {
                    label = text + "  (ช่องบน)";
                    color = Palette.Muted;
                }
                else
                {
                    label = "＋ ตั้งเกม";
                    color = Palette.Muted;
                    dashed = true;
                }

                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                int height = Math.Min(r.Height - Palette.S(6), Palette.S(22));
                int width = Math.Min(r.Width - Palette.S(8), (int)Math.Ceiling(g.MeasureString(label, PillFont).Width) + Palette.S(18));

                if (width < Palette.S(20) || height < Palette.S(10)) return;

                Rectangle pill = new Rectangle(r.X + Palette.S(4), r.Y + (r.Height - height) / 2, width, height);

                if (own || dashed)
                    using (GraphicsPath path = Palette.RoundRect(pill, height / 2f))
                    {
                        if (own) using (var fill = new SolidBrush(Color.FromArgb(34, color))) g.FillPath(fill, path);

                        using (var border = new Pen(Color.FromArgb(own ? 160 : 200, color)) { DashStyle = dashed ? DashStyle.Dash : DashStyle.Solid })
                            g.DrawPath(border, path);
                    }

                // GDI+ text: TextRenderer output is lost in the list's buffered owner-draw surface
                using (var brush = new SolidBrush(color))
                using (var format = new StringFormat(StringFormatFlags.NoWrap) { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
                    g.DrawString(label, PillFont, brush, pill, format);
            }
        }

        private List<Account> SelectedTargetAccounts() => AccountsView.SelectedObjects.OfType<Account>().ToList();

        private void SetOwnTarget(List<Account> accounts)
        {
            if (accounts.Count == 0) return;
            if (!ResolveShareLinkInput()) return;

            if (!TryParsePlaceInput(out long place))
            {
                MessageBox.Show(this, "ใส่เลขเกม (Place ID) ในช่องด้านบนก่อน แล้วค่อยคลิกขวาเลือกเมนูนี้\n\nลิงก์เซิร์ฟส่วนตัวใส่หรือเว้นว่างก็ได้ (ว่าง = เซิร์ฟสาธารณะ)", "ShiroNeko Rejoin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PlaceID.Focus();
                return;
            }

            string job = JobID.Text.Trim();

            foreach (Account account in accounts)
            {
                account.Fields[TargetPlaceField] = place.ToString();

                if (job.Length > 0) account.Fields[TargetJobField] = job;
                else account.Fields.Remove(TargetJobField);
            }

            SaveAccounts();
            AfterTargetChange(accounts);
        }

        private void ClearOwnTarget(List<Account> accounts)
        {
            if (accounts.Count == 0) return;

            foreach (Account account in accounts)
            {
                account.Fields.Remove(TargetPlaceField);
                account.Fields.Remove(TargetJobField);
            }

            SaveAccounts();
            AfterTargetChange(accounts);
        }

        /// <summary>Running accounts pick the new target up on their next relaunch; the expected game is resolved now so "wrong game" keeps working.</summary>
        private void AfterTargetChange(List<Account> accounts)
        {
            foreach (Account account in accounts.Where(a => RejoinIds.Contains(a.UserID)))
            {
                (long place, _) = TargetOf(account);

                if (place > 0 && !RejoinUniverses.ContainsKey(place)) ResolveUniverse(place);
            }

            AccountsView.RefreshObjects(accounts);
        }
    }
}
