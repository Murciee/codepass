using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Codepass
{
    /// <summary>短信与公网转发页面组件：统一管理短信连接、ntfy 中转、关键词标签与过滤规则。</summary>
    sealed class SmsSettingsPage
    {
        readonly FrameworkElement root;
        readonly Config cfg;
        readonly Border[] cards;
        readonly TextBox txtPort, txtPcIp, txtNtfyServer, txtNtfyTopic, txtMin, txtMax, txtClear;
        readonly TextBox txtSmsMaxLength, txtFilterKeywords, txtFilterRegex, txtAcceptKeywords;
        readonly CheckBox chkTip, chkStartup;
        readonly Button btnDetect, btnTestPc, btnTestNtfy;
        readonly TextBlock lblPcStatus;
        readonly SecretField fldToken, fldNtfyToken;
        readonly KeywordTagBar acceptTagBar;
        bool loading;
        string autoPcIp = "";

        internal event Action<SettingsSection> SaveRequested;
        internal event Action<string> ToastRequested;
        internal event Action InvalidateNetworkRequested;
        internal event Action<Button> DetectIpRequested;
        internal event Action TestPcRequested;
        internal event Action TestNtfyRequested;
        internal event Action GenerateConfigRequested;
        internal event Action WebhookRequested;
        internal event Action SimulateRequested;

        internal SmsSettingsPage(FrameworkElement root, Config cfg)
        {
            this.root = root;
            this.cfg = cfg;
            cards = new Border[] { Find<Border>("cardGeneral"), Find<Border>("cardNetwork"), Find<Border>("cardNtfy"), Find<Border>("cardSmsFilters") };
            txtPort = Find<TextBox>("txtPort");
            txtPcIp = Find<TextBox>("txtPcIp");
            txtNtfyServer = Find<TextBox>("txtNtfyServer");
            txtNtfyTopic = Find<TextBox>("txtNtfyTopic");
            txtMin = Find<TextBox>("txtMin");
            txtMax = Find<TextBox>("txtMax");
            txtClear = Find<TextBox>("txtClear");
            txtSmsMaxLength = Find<TextBox>("txtSmsMaxLength");
            txtFilterKeywords = Find<TextBox>("txtFilterKeywords");
            txtFilterRegex = Find<TextBox>("txtFilterRegex");
            txtAcceptKeywords = Find<TextBox>("txtAcceptKeywords");
            chkTip = Find<CheckBox>("chkTip");
            chkStartup = Find<CheckBox>("chkStartup");
            btnDetect = Find<Button>("btnDetect");
            btnTestPc = Find<Button>("btnTestPc");
            btnTestNtfy = Find<Button>("btnTestNtfy");
            lblPcStatus = Find<TextBlock>("lblPcStatus");

            Style passwordStyle = root.Resources["InnerPassword"] as Style;
            Style inputStyle = root.Resources["InnerInput"] as Style;
            Style iconStyle = root.Resources["InlineIconBtn"] as Style;
            fldToken = new SecretField(passwordStyle, inputStyle, iconStyle);
            fldNtfyToken = new SecretField(passwordStyle, inputStyle, iconStyle);
            AttachSecret(Find<StackPanel>("tokenHost"), fldToken, "局域网接收必填");
            AttachSecret(Find<StackPanel>("ntfyTokenHost"), fldNtfyToken, "私有服务器可选");

            acceptTagBar = new KeywordTagBar(txtAcceptKeywords, Find<WrapPanel>("acceptKeywordTags"),
                Find<TextBox>("txtAcceptKeywordAdd"), Find<Button>("btnAcceptKeywordAdd"),
                delegate(string input, out string normalized, out string error)
                {
                    normalized = input;
                    return CodeExtractor.ValidateKeywordLines(input, "接收关键字", out error);
                },
                delegate { Save(SettingsSection.SmsRules); },
                Toast);

            Find<Button>("btnAcceptKeywordDefault").Click += delegate
            {
                if (CodepassDialog.Show(Window.GetWindow(root), "恢复默认接收关键字（留空表示全部收取）？", "确认",
                    MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK) return;
                txtAcceptKeywords.Text = Config.DefaultSmsAcceptKeywords;
                Save(SettingsSection.SmsRules);
            };
            btnDetect.Click += delegate(object sender, RoutedEventArgs e) { if (DetectIpRequested != null) DetectIpRequested(sender as Button); };
            btnTestPc.Click += delegate { if (TestPcRequested != null) TestPcRequested(); };
            btnTestNtfy.Click += delegate { if (TestNtfyRequested != null) TestNtfyRequested(); };
            Find<Button>("btnGen").Click += delegate { if (GenerateConfigRequested != null) GenerateConfigRequested(); };
            Find<Button>("btnWebhook").Click += delegate { if (WebhookRequested != null) WebhookRequested(); };
            Find<Button>("btnTestSms").Click += delegate { if (SimulateRequested != null) SimulateRequested(); };

            WireAutoApply();
        }

        internal Border Anchor { get { return cards[0]; } }
        internal SecretField TokenField { get { return fldToken; } }
        internal SecretField NtfyTokenField { get { return fldNtfyToken; } }
        internal Button TestPcButton { get { return btnTestPc; } }
        internal Button TestNtfyButton { get { return btnTestNtfy; } }
        internal string AutoPcIp { get { return autoPcIp; } }

        T Find<T>(string name) where T : FrameworkElement
        {
            T control = root.FindName(name) as T;
            if (control == null) throw new InvalidOperationException("短信设置页缺少控件：" + name);
            return control;
        }

        static void AttachSecret(StackPanel host, SecretField field, string hint)
        {
            field.Attach(host);
            host.ToolTip = hint;
        }

        void WireAutoApply()
        {
            TextBox[] boxes = { txtPort, txtPcIp, txtMin, txtMax, txtClear, txtSmsMaxLength,
                txtNtfyServer, txtNtfyTopic, txtFilterKeywords, txtFilterRegex, txtAcceptKeywords };
            foreach (TextBox tb in boxes)
            {
                tb.LostFocus += delegate(object sender, RoutedEventArgs e) { Save(SectionFor((FrameworkElement)sender)); };
                tb.KeyDown += delegate(object sender, KeyEventArgs e)
                {
                    if (e.Key == Key.Return && sender != txtFilterKeywords && sender != txtFilterRegex && sender != txtAcceptKeywords)
                        Save(SectionFor((FrameworkElement)sender));
                };
            }
            foreach (TextBox box in new TextBox[] { txtPort, txtPcIp, txtNtfyServer, txtNtfyTopic })
                box.TextChanged += delegate { if (!loading && InvalidateNetworkRequested != null) InvalidateNetworkRequested(); };
            txtPcIp.TextChanged += delegate { if (!loading) autoPcIp = ""; };
            chkTip.Click += delegate { Save(SettingsSection.SmsRules); };
            chkStartup.Click += delegate { Save(SettingsSection.Sms); };
            fldToken.Changed += delegate { if (!loading && InvalidateNetworkRequested != null) InvalidateNetworkRequested(); };
            fldNtfyToken.Changed += delegate { if (!loading && InvalidateNetworkRequested != null) InvalidateNetworkRequested(); };
            fldToken.Committed += delegate { Save(SettingsSection.Sms); };
            fldNtfyToken.Committed += delegate { Save(SettingsSection.Ntfy); };
        }

        internal void SetVisible(bool visible)
        {
            Visibility state = visible ? Visibility.Visible : Visibility.Collapsed;
            foreach (Border card in cards) card.Visibility = state;
        }

        internal void AttachMultilineScrolling(MouseWheelEventHandler handler)
        {
            foreach (TextBox box in new TextBox[] { txtFilterKeywords, txtFilterRegex, txtAcceptKeywords })
                box.PreviewMouseWheel += handler;
        }

        internal void Load()
        {
            loading = true;
            try
            {
                txtPort.Text = cfg.Port.ToString();
                fldToken.Text = cfg.Token;
                autoPcIp = cfg.PcIp.Length == 0 ? Program.DetectLocalIp() : "";
                if (autoPcIp == "127.0.0.1") autoPcIp = "";
                txtPcIp.Text = cfg.PcIp.Length > 0 ? cfg.PcIp : autoPcIp;
                txtNtfyServer.Text = cfg.NtfyServer;
                txtNtfyTopic.Text = cfg.NtfyTopic;
                fldNtfyToken.Text = cfg.NtfyToken;
                txtMin.Text = cfg.MinLen.ToString();
                txtMax.Text = cfg.MaxLen.ToString();
                txtSmsMaxLength.Text = cfg.SmsMaxLength.ToString();
                txtClear.Text = cfg.AutoClearSeconds.ToString();
                txtFilterKeywords.Text = cfg.FilterKeywords;
                txtFilterRegex.Text = cfg.FilterRegex;
                txtAcceptKeywords.Text = cfg.SmsAcceptKeywords;
                chkTip.IsChecked = cfg.ShowTip;
                chkStartup.IsChecked = cfg.StartWithWindows;
            }
            finally { loading = false; }
            acceptTagBar.Render();
        }

        internal void AddAcceptKeywords()
        {
            acceptTagBar.Add();
        }

        internal void SetDetectedIp(string ip)
        {
            autoPcIp = "";
            txtPcIp.Text = ip;
            txtPcIp.CaretIndex = ip.Length;
            Save(SettingsSection.Sms);
        }

        internal SettingsSection SectionFor(FrameworkElement control)
        {
            if (control == txtPort || control == txtPcIp || control == chkStartup) return SettingsSection.Sms;
            if (control == txtNtfyServer || control == txtNtfyTopic) return SettingsSection.Ntfy;
            if (control == txtMin || control == txtMax || control == txtClear || control == txtSmsMaxLength
                || control == txtFilterKeywords || control == txtFilterRegex || control == txtAcceptKeywords || control == chkTip)
                return SettingsSection.SmsRules;
            return (SettingsSection)0;
        }

        internal bool ReadDraft(SettingsSection section, Config draft,
            Func<FrameworkElement, string, bool> invalid,
            Func<string, bool> isUsableIp)
        {
            if ((section & SettingsSection.Sms) != 0)
            {
                int port;
                if (!ConfigSettings.Get("port").TryNumber(txtPort.Text, out port))
                    return invalid(txtPort, ConfigSettings.Get("port").NumberError("监听端口"));
                draft.Port = port;
                draft.PcIp = txtPcIp.Text.Trim();
                if (cfg.PcIp.Length == 0 && draft.PcIp == autoPcIp) draft.PcIp = "";
                if (draft.PcIp.Length > 0 && !isUsableIp(draft.PcIp))
                    return invalid(txtPcIp, "请输入有效的电脑 IPv4 地址");
                draft.Token = fldToken.Text.Trim();
                draft.StartWithWindows = chkStartup.IsChecked == true;
            }
            if ((section & SettingsSection.SmsRules) != 0)
            {
                int minLen, maxLen, smsMax, clearSec;
                if (!ReadNum(txtMin, "最短验证码长度", "min_len", invalid, out minLen)
                    || !ReadNum(txtMax, "最长验证码长度", "max_len", invalid, out maxLen)
                    || !ReadNum(txtSmsMaxLength, "短信长度上限", "sms_max_length", invalid, out smsMax)
                    || !ReadNum(txtClear, "剪贴板清理秒数", "auto_clear_seconds", invalid, out clearSec))
                    return false;
                if (maxLen < minLen) return invalid(txtMax, "最长验证码长度不能小于最短长度");
                draft.MinLen = minLen; draft.MaxLen = maxLen; draft.SmsMaxLength = smsMax; draft.AutoClearSeconds = clearSec;
                draft.FilterKeywords = txtFilterKeywords.Text;
                draft.FilterRegex = txtFilterRegex.Text;
                draft.SmsAcceptKeywords = txtAcceptKeywords.Text;
                string error;
                if (!CodeExtractor.ValidateFilters(draft.FilterKeywords, draft.FilterRegex, out error)) return invalid(txtFilterRegex, error);
                if (!CodeExtractor.ValidateKeywordLines(draft.SmsAcceptKeywords, "接收关键字", out error)) return invalid(txtAcceptKeywords, error);
                draft.ShowTip = chkTip.IsChecked == true;
            }
            if ((section & SettingsSection.Ntfy) != 0)
            {
                draft.NtfyServer = txtNtfyServer.Text.Trim().TrimEnd('/');
                draft.NtfyTopic = txtNtfyTopic.Text.Trim();
                draft.NtfyToken = fldNtfyToken.Text.Trim();
                Uri uri;
                if ((draft.NtfyTopic.Length > 0 || draft.NtfyServer.Length > 0)
                    && (!Uri.TryCreate(draft.NtfyServer, UriKind.Absolute, out uri) || uri.Scheme != Uri.UriSchemeHttps || uri.UserInfo.Length > 0))
                    return invalid(txtNtfyServer, "ntfy 服务器必须是有效的 HTTPS 地址");
            }
            return true;
        }

        static bool ReadNum(TextBox box, string label, string key, Func<FrameworkElement, string, bool> invalid, out int value)
        {
            SettingDefinition definition = ConfigSettings.Get(key);
            return definition.TryNumber(box.Text, out value) || invalid(box, definition.NumberError(label));
        }

        internal void UpdatePcReceiverStatus()
        {
            ConnectionState state = RuntimeStatus.Http;
            string bound = Program.Http == null || Program.Http.BoundEndpoint == null ? "" : Program.Http.BoundEndpoint;
            bool unreachable = state == ConnectionState.Ready && bound.StartsWith("127.0.0.1", StringComparison.Ordinal)
                && cfg.Token.Length > 0 && cfg.PcIp.Trim().Length > 0;
            lblPcStatus.Text = unreachable ? "接收服务：仅本机监听，手机无法连接"
                : "接收服务：" + RuntimeStatus.ConnectionText(state)
                    + (state == ConnectionState.Ready && bound.Length > 0 ? " · " + bound : "");
            if (unreachable || state == ConnectionState.Retrying || state == ConnectionState.Failed) lblPcStatus.Foreground = Brushes.Firebrick;
            else lblPcStatus.ClearValue(TextBlock.ForegroundProperty);
        }

        void Save(SettingsSection section) { if (!loading && SaveRequested != null) SaveRequested(section); }
        void Toast(string text) { if (ToastRequested != null) ToastRequested(text); }
    }
}
