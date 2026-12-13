using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RBX_Alt_Manager.Classes
{
    /// <summary>Black and gold palette shared by the redesigned main window.</summary>
    public static class Palette
    {
        public static readonly Color Bg = ColorTranslator.FromHtml("#0B0A08");
        public static readonly Color Sidebar = ColorTranslator.FromHtml("#0E0C09");
        public static readonly Color Card = ColorTranslator.FromHtml("#13110C");
        public static readonly Color CardTop = ColorTranslator.FromHtml("#191610");
        public static readonly Color Border = ColorTranslator.FromHtml("#2C2415");
        public static readonly Color BorderStrong = ColorTranslator.FromHtml("#5A4720");
        public static readonly Color Gold = ColorTranslator.FromHtml("#E8C566");
        public static readonly Color GoldLight = ColorTranslator.FromHtml("#F6DE95");
        public static readonly Color GoldDark = ColorTranslator.FromHtml("#B8862B");
        public static readonly Color Text = ColorTranslator.FromHtml("#F3ECDA");
        public static readonly Color Muted = ColorTranslator.FromHtml("#9A8E72");
        public static readonly Color Green = ColorTranslator.FromHtml("#4ADE9A");
        public static readonly Color Red = ColorTranslator.FromHtml("#F08A8A");
        public static readonly Color Input = ColorTranslator.FromHtml("#17140E");

        public const string FontName = "Leelawadee UI"; // has Thai glyphs, Latin looks like Segoe UI

        public static int S(float Value) => (int)Math.Round(Value * Program.Scale);

        public static Font F(float Size, FontStyle Style = FontStyle.Regular) => new Font(FontName, Size * (Program.ScaleFonts ? Program.Scale : 1f), Style);

        public static GraphicsPath RoundRect(RectangleF r, float Radius)
        {
            float d = Math.Max(1f, Math.Min(Radius * 2f, Math.Min(r.Width, r.Height)));
            GraphicsPath path = new GraphicsPath();

            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }

        /// <summary>First opaque BackColor up the parent chain; Clear(Color.Transparent) would paint black.</summary>
        public static Color BackOf(Control Control)
        {
            for (Control c = Control?.Parent; c != null; c = c.Parent)
                if (c.BackColor.A == 255)
                    return c.BackColor;

            return Bg;
        }

        public static void DrawText(Graphics g, string Text, Font Font, Color Color, Rectangle Bounds, TextFormatFlags Flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter) =>
            TextRenderer.DrawText(g, Text, Font, Bounds, Color, Flags | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
    }

    public class Caption
    {
        public string Text;
        public Point Location;
        public Font Font;
        public Color Color;
    }

    /// <summary>Rounded card with an optional title and subtitle; extra captions are painted instead of using Label controls so the theme code leaves them alone.</summary>
    public class CardPanel : Panel
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public readonly List<Caption> Captions = new List<Caption>();

        private readonly Font TitleFont = Palette.F(11f, FontStyle.Bold);
        private readonly Font SubtitleFont = Palette.F(8.5f);

        public CardPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Palette.Card;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? Palette.Bg);

            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);

            using (GraphicsPath path = Palette.RoundRect(r, Palette.S(14)))
            {
                using (var brush = new LinearGradientBrush(new RectangleF(0, 0, Width, Math.Max(1, Height)), Palette.CardTop, Palette.Card, 90f))
                    g.FillPath(brush, path);

                using (var pen = new Pen(Palette.Border))
                    g.DrawPath(pen, path);
            }

            if (!string.IsNullOrEmpty(Title))
            {
                int x = Palette.S(16), y = Palette.S(14);

                using (var dot = new SolidBrush(Palette.Gold))
                    g.FillEllipse(dot, x, y + Palette.S(6), Palette.S(7), Palette.S(7));

                Palette.DrawText(g, Title, TitleFont, Palette.Text, new Rectangle(x + Palette.S(14), y - Palette.S(2), Width - x * 2, Palette.S(22)));

                if (!string.IsNullOrEmpty(Subtitle))
                    Palette.DrawText(g, Subtitle, SubtitleFont, Palette.Muted, new Rectangle(x, y + Palette.S(20), Width - x * 2, Palette.S(18)));
            }

            foreach (Caption caption in Captions)
                TextRenderer.DrawText(g, caption.Text, caption.Font, caption.Location, caption.Color, TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>Small card showing one number.</summary>
    public class StatCard : Control
    {
        private string _Value = "0";

        public string Label { get; set; }
        public string Glyph { get; set; }
        public Color Accent { get; set; } = Palette.Gold;
        public string Value { get => _Value; set { if (_Value != value) { _Value = value; Invalidate(); } } }

        private readonly Font LabelFont = Palette.F(8.5f);
        private readonly Font ValueFont = Palette.F(16f, FontStyle.Bold);
        private readonly Font GlyphFont = new Font("Segoe UI Symbol", 11f * (Program.ScaleFonts ? Program.Scale : 1f));

        public StatCard() => SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? Palette.Bg);

            using (GraphicsPath path = Palette.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), Palette.S(12)))
            {
                using (var brush = new LinearGradientBrush(new RectangleF(0, 0, Width, Math.Max(1, Height)), Palette.CardTop, Palette.Card, 90f))
                    g.FillPath(brush, path);

                using (var pen = new Pen(Palette.Border))
                    g.DrawPath(pen, path);
            }

            int tile = Palette.S(36), pad = Palette.S(14);
            Rectangle tileRect = new Rectangle(pad, (Height - tile) / 2, tile, tile);

            using (GraphicsPath path = Palette.RoundRect(tileRect, Palette.S(9)))
            {
                using (var brush = new SolidBrush(Color.FromArgb(34, Accent)))
                    g.FillPath(brush, path);

                using (var pen = new Pen(Color.FromArgb(150, Accent)))
                    g.DrawPath(pen, path);
            }

            Palette.DrawText(g, Glyph ?? "", GlyphFont, Accent, tileRect, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            int tx = tileRect.Right + Palette.S(12);

            Palette.DrawText(g, Label ?? "", LabelFont, Palette.Muted, new Rectangle(tx, Palette.S(9), Width - tx - pad, Palette.S(18)));
            Palette.DrawText(g, Value, ValueFont, Palette.Text, new Rectangle(tx - Palette.S(2), Palette.S(25), Width - tx - pad, Palette.S(32)));
        }
    }

    /// <summary>Sidebar navigation row.</summary>
    public class NavButton : Control
    {
        private bool Hover;

        public string Glyph { get; set; }
        public bool Active { get; set; }

        private readonly Font TextFont = Palette.F(9.75f, FontStyle.Bold);
        private readonly Font GlyphFont = new Font("Segoe UI Symbol", 10.5f * (Program.ScaleFonts ? Program.Scale : 1f));

        public NavButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { Hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { Hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? Palette.Sidebar);

            if (Active || Hover)
                using (GraphicsPath path = Palette.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), Palette.S(10)))
                {
                    using (var brush = new SolidBrush(Active ? Color.FromArgb(40, Palette.Gold) : Color.FromArgb(16, Palette.Gold)))
                        g.FillPath(brush, path);

                    using (var pen = new Pen(Active ? Palette.BorderStrong : Palette.Border))
                        g.DrawPath(pen, path);
                }

            if (Active)
                using (var bar = new SolidBrush(Palette.Gold))
                    g.FillRectangle(bar, 0, Palette.S(9), Palette.S(3), Height - Palette.S(18));

            int tile = Palette.S(26), x = Palette.S(10);
            Rectangle tileRect = new Rectangle(x, (Height - tile) / 2, tile, tile);

            using (GraphicsPath path = Palette.RoundRect(tileRect, Palette.S(7)))
            using (var pen = new Pen(Active ? Palette.Gold : Palette.BorderStrong))
                g.DrawPath(pen, path);

            Palette.DrawText(g, Glyph ?? "", GlyphFont, Active ? Palette.Gold : Palette.Muted, tileRect, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            Palette.DrawText(g, Text, TextFont, Active || Hover ? Palette.Text : Palette.Muted, new Rectangle(tileRect.Right + Palette.S(10), 0, Width - tileRect.Right - Palette.S(30), Height));
            Palette.DrawText(g, "›", TextFont, Active ? Palette.Gold : Palette.Muted, new Rectangle(Width - Palette.S(22), 0, Palette.S(14), Height), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    public enum ButtonLook { Gold, Ghost, Danger }

    /// <summary>Repaints existing Button instances as rounded buttons without changing their type, so every Click handler and Designer reference keeps working.</summary>
    public static class ButtonSkin
    {
        private class State { public ButtonLook Look; public bool Hover, Down; public Font Font; }

        public static bool IsSkinned(Button b) => States.ContainsKey(b);

        private static readonly Dictionary<Button, State> States = new Dictionary<Button, State>();

        public static void Apply(Button b, ButtonLook Look, string Text = null, float FontSize = 9.25f, bool KeepFont = false)
        {
            if (Text != null) b.Text = Text;

            if (States.TryGetValue(b, out State existing)) { existing.Look = Look; b.Invalidate(); return; }

            State state = new State { Look = Look, Font = KeepFont ? null : Palette.F(FontSize, FontStyle.Bold) };
            States[b] = state;

            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Cursor = Cursors.Hand;
            b.TabStop = false;

            b.MouseEnter += (s, e) => { state.Hover = true; b.Invalidate(); };
            b.MouseLeave += (s, e) => { state.Hover = state.Down = false; b.Invalidate(); };
            b.MouseDown += (s, e) => { state.Down = true; b.Invalidate(); };
            b.MouseUp += (s, e) => { state.Down = false; b.Invalidate(); };
            b.Disposed += (s, e) => States.Remove(b);
            b.Paint += (s, e) => Paint(b, state, e.Graphics);
        }

        private static void Paint(Button b, State state, Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Palette.BackOf(b));

            RectangleF r = new RectangleF(0.5f, 0.5f, b.Width - 1f, b.Height - 1f);
            bool menu = b is MenuButton mb && mb.Menu != null;
            Color text;

            using (GraphicsPath path = Palette.RoundRect(r, Palette.S(9)))
            {
                if (!b.Enabled)
                {
                    using (var brush = new SolidBrush(Palette.Input)) g.FillPath(brush, path);
                    using (var pen = new Pen(Palette.Border)) g.DrawPath(pen, path);
                    text = Palette.Muted;
                }
                else if (state.Look == ButtonLook.Gold)
                {
                    Color top = state.Down ? Palette.GoldDark : (state.Hover ? Color.FromArgb(255, 236, 170) : Palette.GoldLight);
                    Color bottom = state.Down ? Palette.GoldDark : (state.Hover ? Palette.Gold : Palette.GoldDark);

                    using (var brush = new LinearGradientBrush(new RectangleF(0, 0, b.Width, Math.Max(1, b.Height)), top, bottom, 90f)) g.FillPath(brush, path);
                    text = Color.FromArgb(28, 20, 4);
                }
                else
                {
                    Color accent = state.Look == ButtonLook.Danger ? Palette.Red : Palette.Gold;

                    using (var brush = new SolidBrush(state.Down ? Color.FromArgb(60, accent) : (state.Hover ? Color.FromArgb(30, accent) : Palette.Input))) g.FillPath(brush, path);
                    using (var pen = new Pen(state.Hover ? accent : (state.Look == ButtonLook.Danger ? Color.FromArgb(110, Palette.Red) : Palette.BorderStrong))) g.DrawPath(pen, path);
                    text = state.Look == ButtonLook.Danger ? Palette.Red : Palette.GoldLight;
                }
            }

            Rectangle content = new Rectangle(0, 0, b.Width - (menu ? Palette.S(18) : 0), b.Height);

            if (b.Image != null)
            {
                int ix = string.IsNullOrEmpty(b.Text) ? (content.Width - b.Image.Width) / 2 : Palette.S(10);

                g.DrawImage(b.Image, ix, (b.Height - b.Image.Height) / 2, b.Image.Width, b.Image.Height);
                content = new Rectangle(ix + b.Image.Width, 0, content.Width - ix - b.Image.Width, b.Height);
            }

            if (!string.IsNullOrEmpty(b.Text))
                Palette.DrawText(g, b.Text, state.Font ?? b.Font, text, content, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            if (menu) // MenuButton draws its arrow with ForeColor right after this handler
                if (b.ForeColor != text) b.ForeColor = text;
        }
    }

    /// <summary>Applies the black and gold look to any window without touching its layout: rounded buttons, gold check boxes, dark lists, inputs and scroll bars.</summary>
    public static class ModernSkin
    {
        [System.Runtime.InteropServices.DllImport("uxtheme.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

        [System.Runtime.InteropServices.DllImport("DwmApi")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, int[] attrValue, int attrSize);

        private static readonly HashSet<Control> Hooked = new HashSet<Control>();
        private static readonly HashSet<Control> Themed = new HashSet<Control>();
        private static readonly HashSet<CheckBox> Checks = new HashSet<CheckBox>();

        private static bool DarkTheme => Forms.ThemeEditor.FormsBackground.GetBrightness() < 0.5f;

        public static void Apply(Control Root)
        {
            if (Root == null || !DarkTheme) return; // the skin is drawn for dark themes only

            if (Root is Form form)
                WhenHandleExists(form, Themed, () => { try { DwmSetWindowAttribute(form.Handle, 35 /* DWMWA_CAPTION_COLOR */, new[] { 0x00080A0B }, 4); } catch { } });

            Skin(Root);
        }

        private static void WhenHandleExists(Control Control, HashSet<Control> Set, Action Action)
        {
            if (Control.IsHandleCreated) Action();

            if (Set.Add(Control))
            {
                Control.HandleCreated += (s, e) => Action();
                Control.Disposed += (s, e) => Set.Remove(Control);
            }
        }

        private static void DarkScrollBars(Control Control) =>
            WhenHandleExists(Control, Themed, () => { try { SetWindowTheme(Control.Handle, "DarkMode_Explorer", null); } catch { } });

        private static void Skin(Control Control)
        {
            switch (Control)
            {
                case Button button:
                    if (!ButtonSkin.IsSkinned(button))
                        ButtonSkin.Apply(button, ButtonLook.Ghost, null, 9f, true);
                    break;

                case CheckBox check when check.Appearance == Appearance.Normal:
                    if (Checks.Add(check))
                    {
                        check.Paint += (s, e) => PaintCheck(check, e.Graphics);
                        check.Disposed += (s, e) => Checks.Remove(check);
                        check.Cursor = Cursors.Hand;
                    }
                    break;

                case NumericUpDown number:
                    number.BackColor = Palette.Input;
                    number.ForeColor = Palette.Text;
                    number.BorderStyle = BorderStyle.FixedSingle;
                    break;

                case ComboBox combo:
                    combo.FlatStyle = FlatStyle.Flat;
                    combo.BackColor = Palette.Input;
                    combo.ForeColor = Palette.Text;
                    break;

                case BrightIdeasSoftware.ObjectListView list:
                    BrightIdeasSoftware.HeaderFormatStyle header = new BrightIdeasSoftware.HeaderFormatStyle();
                    header.SetBackColor(ColorTranslator.FromHtml("#1B170F"));
                    header.SetForeColor(Palette.Muted);

                    list.HeaderUsesThemes = false;
                    list.HeaderFormatStyle = header;
                    list.BackColor = Forms.ThemeEditor.AccountBackground;
                    list.ForeColor = Forms.ThemeEditor.AccountForeground;
                    list.UseCustomSelectionColors = true;
                    list.HighlightBackgroundColor = list.UnfocusedHighlightBackgroundColor = ColorTranslator.FromHtml("#3D2F10");
                    list.HighlightForegroundColor = list.UnfocusedHighlightForegroundColor = Palette.GoldLight;
                    list.SelectedBackColor = list.UnfocusedSelectedBackColor = ColorTranslator.FromHtml("#3D2F10");
                    list.SelectedForeColor = list.UnfocusedSelectedForeColor = Palette.GoldLight;
                    DarkScrollBars(list);
                    list.GridLines = false; // native grid lines are always light grey

                    if (list.AllColumns.Count > 0 && !list.AllColumns.Exists(column => column.FillsFreeSpace))
                        list.AllColumns[list.AllColumns.Count - 1].FillsFreeSpace = true; // no unstyled header strip right of the last column
                    break;

                case ListBox listBox:
                    listBox.BackColor = Palette.Input;
                    listBox.ForeColor = Palette.Text;
                    listBox.BorderStyle = BorderStyle.FixedSingle;
                    DarkScrollBars(listBox);
                    break;

                case FastColoredTextBoxNS.FastColoredTextBox editor:
                    editor.BackColor = Palette.Input;
                    editor.ForeColor = Palette.Text;
                    editor.IndentBackColor = ColorTranslator.FromHtml("#100E0A");
                    editor.LineNumberColor = Palette.Muted;
                    editor.ServiceLinesColor = Palette.Border;
                    editor.CaretColor = Palette.Gold;
                    editor.SelectionColor = Color.FromArgb(90, Palette.Gold);
                    editor.CurrentLineColor = Color.Transparent;
                    DarkScrollBars(editor);
                    break;

                case BorderedTextBox bordered:
                    bordered.BorderColor = Forms.ThemeEditor.TextBoxesBorder;
                    bordered.BackColor = Forms.ThemeEditor.TextBoxesBackground;
                    bordered.ForeColor = Forms.ThemeEditor.TextBoxesForeground;
                    break;

                case TextBoxBase _:
                case ScrollableControl _:
                    DarkScrollBars(Control);
                    break;
            }

            if (Control is FastColoredTextBoxNS.FastColoredTextBox || Control is NumericUpDown || Control is ComboBox)
                return; // their children are internal parts

            foreach (Control child in Control.Controls)
                Skin(child);

            if (Control.Controls.Count > 0 || Control is ScrollableControl)
                if (Hooked.Add(Control))
                {
                    Control.ControlAdded += (s, e) => { if (DarkTheme) Skin(e.Control); };
                    Control.Disposed += (s, e) => Hooked.Remove(Control);
                }
        }

        private static void PaintCheck(CheckBox check, Graphics g)
        {
            if (!DarkTheme) return;

            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(check.BackColor.A == 255 ? check.BackColor : Palette.BackOf(check));

            int size = Math.Min(Palette.S(15), check.Height - 2);
            RectangleF box = new RectangleF(1.5f, (check.Height - size) / 2f, size, size);

            using (System.Drawing.Drawing2D.GraphicsPath path = Palette.RoundRect(box, Palette.S(4)))
            {
                if (check.Checked)
                {
                    using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(box, Palette.GoldLight, Palette.GoldDark, 90f)) g.FillPath(brush, path);

                    using (var pen = new Pen(Color.FromArgb(28, 20, 4), Math.Max(1.6f, size / 8f)) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round })
                        g.DrawLines(pen, new[] { new PointF(box.X + size * 0.24f, box.Y + size * 0.52f), new PointF(box.X + size * 0.43f, box.Y + size * 0.72f), new PointF(box.X + size * 0.77f, box.Y + size * 0.30f) });
                }
                else
                {
                    using (var brush = new SolidBrush(Palette.Input)) g.FillPath(brush, path);
                    using (var pen = new Pen(check.Enabled ? Palette.BorderStrong : Palette.Border)) g.DrawPath(pen, path);
                }
            }

            Rectangle text = new Rectangle((int)box.Right + Palette.S(5), 0, check.Width - (int)box.Right - Palette.S(5), check.Height);

            TextRenderer.DrawText(g, check.Text, check.Font, text, check.Enabled ? check.ForeColor : Palette.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>Draws a cell's text as a rounded status badge, coloured by what the status means.</summary>
    public class StatusPillRenderer : BrightIdeasSoftware.BaseRenderer
    {
        private static readonly Font BadgeFont = Palette.F(8.75f, FontStyle.Bold);

        public static Color ColorOf(string Status)
        {
            if (Status.StartsWith("●") || Status.StartsWith("✓")) return Palette.Green;
            if (Status.StartsWith("ผิดพลาด") || Status.StartsWith("✗") || Status.StartsWith("error") || Status.Contains("หลุด") || Status.Contains("ค้าง") || Status.Contains("เกมปิด") || Status.Contains("ผิดเกม") || Status.Contains("Nexus ไม่ตอบ") || Status.Contains("ไม่เชื่อมต่อ") || Status.Contains("แรมเกิน")) return Palette.Red;
            if (Status.StartsWith("กำลัง") || Status.StartsWith("รอคิว")) return Palette.Gold;

            return Palette.Muted;
        }

        public override void Render(Graphics g, Rectangle r)
        {
            DrawBackground(g, r);

            string text = GetText();

            if (string.IsNullOrEmpty(text)) return;

            Color color = ColorOf(text);

            g.SmoothingMode = SmoothingMode.AntiAlias;

            int height = Math.Min(r.Height - Palette.S(6), Palette.S(22)), dot = Palette.S(7);
            int width = Math.Min(r.Width - Palette.S(8), (int)Math.Ceiling(g.MeasureString(text, BadgeFont).Width) + Palette.S(30));

            if (width < Palette.S(30) || height < Palette.S(10)) return;

            Rectangle pill = new Rectangle(r.X + Palette.S(4), r.Y + (r.Height - height) / 2, width, height);

            using (GraphicsPath path = Palette.RoundRect(pill, height / 2f))
            {
                using (var fill = new SolidBrush(Color.FromArgb(34, color))) g.FillPath(fill, path);
                using (var border = new Pen(Color.FromArgb(140, color))) g.DrawPath(border, path);
            }

            using (var brush = new SolidBrush(color))
                g.FillEllipse(brush, pill.X + Palette.S(9), pill.Y + (pill.Height - dot) / 2f, dot, dot);

            // GDI+ text here: TextRenderer output is lost in the list's buffered owner-draw surface
            using (var brush = new SolidBrush(color))
            using (var format = new StringFormat(StringFormatFlags.NoWrap) { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                g.DrawString(text.TrimStart('●', '✓', '✗', ' '), BadgeFont, brush, new RectangleF(pill.X + Palette.S(20), pill.Y, pill.Width - Palette.S(24), pill.Height), format);
            }
        }
    }
}
