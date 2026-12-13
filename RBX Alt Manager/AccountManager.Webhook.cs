using RBX_Alt_Manager.Classes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RBX_Alt_Manager
{
    // แจ้งเตือนเข้าห้อง Discord ผ่าน Webhook: บัญชีหลุดแล้วเข้าใหม่, เปิดเกมไม่ได้, เริ่ม/หยุด และสรุปสถานะทุกบัญชีตามเวลาที่ตั้ง
    // ข้อความของรอบตรวจสอบเดียวกันจะถูกรวมเป็นข้อความเดียว จะได้ไม่โดน Discord จำกัดจำนวนครั้ง
    public partial class AccountManager
    {
        private CardPanel WebhookCard;
        private TextBox WebhookBox;
        private Button WebhookTestButton;
        private CheckBox WebhookEventsCheck;

        private readonly List<string> WebhookQueue = new List<string>();
        private readonly Dictionary<long, string> WebhookLastError = new Dictionary<long, string>();
        private DateTime WebhookLastSummary = DateTime.MinValue;

        private static readonly HttpClient WebhookClient = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        private static readonly Regex WebhookPattern = new Regex(@"^https://(ptb\.|canary\.)?(discord|discordapp)\.com/api/webhooks/\d+/[\w-]+/?$", RegexOptions.IgnoreCase);

        private static string WebhookUrl => General.Exists("WebhookUrl") ? General.Get("WebhookUrl").Trim() : string.Empty;

        private static bool WebhookReady => WebhookPattern.IsMatch(WebhookUrl);

        private void BuildWebhookCard()
        {
            WebhookCard = new CardPanel { Title = "แจ้งเตือน Discord (Webhook)", Subtitle = "ส่งข้อความเข้าห้อง Discord เมื่อบัญชีหลุดแล้วเข้าใหม่ เปิดเกมไม่ได้ และสรุปสถานะทุกบัญชีตามเวลาที่ตั้ง", Parent = SettingsPage };

            WebhookBox = new TextBox { Name = "WebhookBox", Parent = WebhookCard, Font = Palette.F(10f), BackColor = Palette.Input, ForeColor = Palette.Text, BorderStyle = BorderStyle.FixedSingle, Text = WebhookUrl };
            WebhookBox.TextChanged += (s, e) => { General.Set("WebhookUrl", WebhookBox.Text.Trim()); IniSettings.Save("RAMSettings.ini"); };

            WebhookTestButton = new Button { Name = "WebhookTestButton", Parent = WebhookCard };
            WebhookTestButton.Click += WebhookTest_Click;
            ButtonSkin.Apply(WebhookTestButton, ButtonLook.Ghost, "ทดสอบส่ง");

            AddSetting(WebhookCard, "WebhookSummaryMinutes", 30, 0, 1440); // SettingInputs[7]

            WebhookEventsCheck = new CheckBox { Name = "WebhookEventsCheck", Parent = WebhookCard, AutoSize = true, Font = Palette.F(9.25f), BackColor = Color.Transparent, ForeColor = Palette.Text, Text = "แจ้งทันทีเมื่อหลุด เข้าใหม่ หรือเปิดเกมไม่ได้", Checked = !General.Exists("WebhookEvents") || General.Get<bool>("WebhookEvents") };
            WebhookEventsCheck.CheckedChanged += (s, e) => { General.Set("WebhookEvents", WebhookEventsCheck.Checked ? "true" : "false"); IniSettings.Save("RAMSettings.ini"); };

            ModernSkin.Apply(WebhookBox);
            ModernSkin.Apply(WebhookEventsCheck);

            SaveTooltip.SetToolTip(WebhookBox, "วางลิงก์ Webhook ของห้อง Discord\nสร้างได้ที่: ตั้งค่าห้อง > การเชื่อมต่อ (Integrations) > Webhooks > สร้าง Webhook > คัดลอก URL\nลิงก์นี้ใครได้ไปก็ส่งข้อความเข้าห้องได้ อย่าแจกให้คนอื่น");
            SaveTooltip.SetToolTip(SettingInputs[7], "ส่งสรุปสถานะทุกบัญชี (ในเกมหรือไม่ แรมเท่าไร) ทุกกี่นาที\nใส่ 0 = ไม่ส่งสรุป");
            SaveTooltip.SetToolTip(WebhookTestButton, "ส่งข้อความทดสอบเข้าห้อง เพื่อเช็กว่าลิงก์ใช้ได้");
        }

        private void LayoutWebhookCard(int Top, int Width, int Inner, int Gap, int Column, int BoxH, Font Caption)
        {
            int urlY = S(80), rowY = urlY + BoxH + S(16);

            WebhookCard.SetBounds(S(22), Top, Width, rowY + S(20) + BoxH + S(20));
            WebhookCard.Captions.Clear();
            WebhookCard.Captions.Add(new Caption { Text = "ลิงก์ Webhook", Location = new Point(Inner, S(60)), Font = Caption, Color = Palette.Muted });
            WebhookCard.Captions.Add(new Caption { Text = "ส่งสรุปสถานะทุก (นาที, 0 = ไม่ส่ง)", Location = new Point(Inner, rowY), Font = Caption, Color = Palette.Muted });

            WebhookTestButton.SetBounds(Width - Inner - S(110), urlY + (BoxH - S(34)) / 2, S(110), S(34));
            WebhookBox.SetBounds(Inner, urlY + (BoxH - WebhookBox.Height) / 2, WebhookTestButton.Left - Inner - Gap, WebhookBox.Height);

            SettingInputs[7].SetBounds(Inner, rowY + S(20), Column, BoxH);
            WebhookEventsCheck.Location = new Point(Inner + Column + Gap, rowY + S(20) + (BoxH - WebhookEventsCheck.Height) / 2);
            WebhookCard.Invalidate();
        }

        private async void WebhookTest_Click(object sender, EventArgs e)
        {
            if (!WebhookReady)
            {
                MessageBox.Show(this, "ลิงก์ไม่ถูกต้อง\n\nต้องขึ้นต้นด้วย https://discord.com/api/webhooks/...", "ShiroNeko Rejoin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            WebhookTestButton.Enabled = false;
            string error = await PostWebhook($"✅ ทดสอบจาก ShiroNeko Rejoin ({Environment.MachineName}) ลิงก์นี้ใช้ได้");
            WebhookTestButton.Enabled = true;

            if (error == null)
                MessageBox.Show(this, "ส่งสำเร็จ ดูในห้อง Discord ได้เลย", "ShiroNeko Rejoin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(this, "ส่งไม่สำเร็จ: " + error, "ShiroNeko Rejoin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>เก็บข้อความเหตุการณ์ไว้ส่งรวมตอนจบรอบตรวจสอบ</summary>
        private void WebhookNotify(string Line, bool Always = false)
        {
            if (!WebhookReady || (!Always && WebhookEventsCheck != null && !WebhookEventsCheck.Checked)) return;

            WebhookQueue.Add($"`{DateTime.Now:HH:mm}` {Line}");
        }

        /// <summary>แจ้งว่าเปิดเกมไม่ได้ แต่ส่งซ้ำเฉพาะเมื่อสาเหตุเปลี่ยน (คุกกี้หมดอายุจะไม่ส่งทุกรอบ)</summary>
        private void WebhookNotifyError(Account Account, string Reason)
        {
            if (WebhookLastError.TryGetValue(Account.UserID, out string last) && last == Reason) return;

            WebhookLastError[Account.UserID] = Reason;
            WebhookNotify($"❌ **{Account.Username}** เปิดเกมไม่ได้: {Reason}");
        }

        /// <summary>ใส่สรุปสถานะทุกบัญชีลงคิว เมื่อครบเวลาที่ตั้ง</summary>
        private void WebhookSummaryIfDue(Dictionary<long, long> RamById)
        {
            int minutes = Setting("WebhookSummaryMinutes", 30, 0);

            if (minutes <= 0 || !WebhookReady || (DateTime.Now - WebhookLastSummary).TotalMinutes < minutes) return;

            WebhookLastSummary = DateTime.Now;

            List<Account> accounts = AccountsList.Where(a => RejoinIds.Contains(a.UserID)).ToList();
            int inGame = accounts.Count(a => RejoinStatus.TryGetValue(a.UserID, out string s) && s.StartsWith("●"));

            StringBuilder text = new StringBuilder($"📊 **สรุปสถานะ** {DateTime.Now:HH:mm} • ในเกม {inGame}/{accounts.Count} บัญชี\n");

            foreach (Account account in accounts)
            {
                string status = RejoinStatus.TryGetValue(account.UserID, out string s) ? s : "-";
                string ram = RamById.TryGetValue(account.UserID, out long bytes) ? $" • {bytes / 1073741824.0:0.0} GB" : string.Empty;

                text.Append($"{(status.StartsWith("●") ? "🟢" : "🔴")} {account.Username} — {status}{ram}\n");
            }

            WebhookQueue.Add(text.ToString().TrimEnd());
        }

        /// <summary>ส่งทุกข้อความในคิวออกไป (ไม่รอผล)</summary>
        private void WebhookFlush()
        {
            if (WebhookQueue.Count == 0) return;

            string all = string.Join("\n", WebhookQueue);
            WebhookQueue.Clear();

            _ = PostWebhook(all);
        }

        /// <summary>ส่งข้อความเข้า Webhook ตัดเป็นชิ้นไม่เกิน 1900 ตัวอักษร (Discord รับได้ 2000) คืน null ถ้าสำเร็จ หรือข้อความ error</summary>
        private static async Task<string> PostWebhook(string Content)
        {
            string url = WebhookUrl;

            if (!WebhookPattern.IsMatch(url)) return "ลิงก์ไม่ถูกต้อง";

            try
            {
                foreach (string part in SplitMessage(Content, 1900))
                {
                    string json = JsonConvert.SerializeObject(new { username = "ShiroNeko Rejoin", content = part });

                    using (StringContent body = new StringContent(json, Encoding.UTF8, "application/json"))
                    using (HttpResponseMessage response = await WebhookClient.PostAsync(url, body))
                    {
                        if ((int)response.StatusCode == 429) // โดนจำกัด รอแล้วส่งอีกครั้ง
                        {
                            await Task.Delay(3000);

                            using (StringContent again = new StringContent(json, Encoding.UTF8, "application/json"))
                            using (HttpResponseMessage retry = await WebhookClient.PostAsync(url, again))
                                if (!retry.IsSuccessStatusCode) return $"HTTP {(int)retry.StatusCode}";
                        }
                        else if (!response.IsSuccessStatusCode)
                        {
                            Program.Logger.Error($"Webhook: HTTP {(int)response.StatusCode}");
                            return (int)response.StatusCode == 404 ? "ไม่พบ Webhook นี้ (อาจถูกลบไปแล้ว)" : $"HTTP {(int)response.StatusCode}";
                        }
                    }
                }

                return null;
            }
            catch (Exception x)
            {
                Program.Logger.Error($"Webhook: {x.Message}");
                return x.Message;
            }
        }

        private static IEnumerable<string> SplitMessage(string Text, int Max)
        {
            while (Text.Length > Max)
            {
                int cut = Text.LastIndexOf('\n', Max);
                if (cut <= 0) cut = Max;

                yield return Text.Substring(0, cut);
                Text = Text.Substring(cut).TrimStart('\n');
            }

            if (Text.Length > 0) yield return Text;
        }
    }
}
