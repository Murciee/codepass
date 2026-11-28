using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Codepass
{
    sealed class CodepassDialog : Window
    {
        readonly MessageBoxButton buttonSet;
        MessageBoxResult result = MessageBoxResult.Cancel;
        readonly Grid dialogLayout;
        readonly StackPanel messageBody;

        public static MessageBoxResult Show(Window owner, string message, string title,
            MessageBoxButton buttons, MessageBoxImage image)
        {
            CodepassDialog dialog = new CodepassDialog(owner, message, title, buttons, image);
            dialog.ShowDialog();
            return dialog.result;
        }

        CodepassDialog(Window owner, string message, string title,
            MessageBoxButton buttons, MessageBoxImage image)
        {
            buttonSet = buttons;
            Owner = owner;
            Title = title;
            Width = 470;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = owner == null ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            FontFamily = new FontFamily("Microsoft YaHei UI, Segoe UI");
            FontSize = 13.5;
            if (owner != null) Icon = owner.Icon;

            Grid layout = DialogChrome.BuildDialogShell(this, title, true, delegate { Finish(MessageBoxResult.Cancel); });
            dialogLayout = layout;

            StackPanel body = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(24, 8, 24, 20) };
            messageBody = body;
            body.Children.Add(MakeBadge(image));
            body.Children.Add(new TextBlock
            {
                Text = message ?? "",
                TextWrapping = TextWrapping.Wrap,
                Foreground = DialogChrome.Brush(0x1C, 0x1C, 0x1C),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(14, 0, 0, 0),
                MaxWidth = 352
            });
            Grid.SetRow(body, 1);
            layout.Children.Add(body);

            StackPanel buttonsPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(24, 0, 24, 22)
            };
            AddButtons(buttonsPanel, buttons);
            Grid.SetRow(buttonsPanel, 2);
            layout.Children.Add(buttonsPanel);

            Loaded += delegate { DisplayMotion.Reveal(this, layout); };
            PreviewKeyDown += OnPreviewKeyDown;
        }

        internal static CodepassDialog CreateWebhookGuide(Window owner, string endpoint)
        {
            CodepassDialog dialog = new CodepassDialog(owner, "", "Webhook 接入", MessageBoxButton.OK, MessageBoxImage.Information);
            dialog.Width = Math.Min(620, Math.Max(320, SystemParameters.WorkArea.Width - 32));
            dialog.MaxHeight = Math.Max(280, SystemParameters.WorkArea.Height - 32);
            dialog.dialogLayout.RowDefinitions[1].Height = new GridLength(1, GridUnitType.Star);
            dialog.dialogLayout.Children.Remove(dialog.messageBody);

            StackPanel content = new StackPanel();
            content.Children.Add(new TextBlock
            {
                Text = "在手机转发应用中填写以下内容",
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 16)
            });
            Grid details = new Grid();
            details.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(78) });
            details.ColumnDefinitions.Add(new ColumnDefinition());
            AddGuideRow(details, "网络", "手机和电脑需处于可互通网络", false);
            AddGuideRow(details, "请求方式", "POST", false);
            AddGuideRow(details, "请求地址", endpoint, true);
            AddGuideRow(details, "请求头", "X-Token：填写短信设置中的访问令牌", false);
            AddGuideRow(details, "请求正文", "使用完整短信原文", false);
            content.Children.Add(details);
            content.Children.Add(new TextBlock { Text = "接入验证", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 12, 0, 6) });
            content.Children.Add(new TextBlock
            {
                Text = "从手机发送一条测试短信，再回到记录页确认接收与复制结果。",
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 22
            });
            content.Children.Add(new TextBlock
            {
                Text = "电脑连通性测试通过，只代表电脑接收服务可访问；还需要验证手机实际发送。",
                Foreground = SystemParameters.HighContrast ? SystemColors.WindowTextBrush : DialogChrome.Brush(0x61, 0x61, 0x61),
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 22,
                Margin = new Thickness(0, 12, 0, 0)
            });
            ScrollViewer scroll = new ScrollViewer
            {
                Content = content,
                Margin = new Thickness(24, 8, 24, 20),
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                MaxHeight = Math.Max(160, dialog.MaxHeight - 150)
            };
            Grid.SetRow(scroll, 1);
            dialog.dialogLayout.Children.Add(scroll);
            return dialog;
        }

        static void AddGuideRow(Grid grid, string label, string value, bool address)
        {
            int row = grid.RowDefinitions.Count;
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            TextBlock name = new TextBlock
            {
                Text = label,
                Margin = new Thickness(0, 6, 12, 14),
                Foreground = SystemParameters.HighContrast ? SystemColors.WindowTextBrush : DialogChrome.Brush(0x61, 0x61, 0x61)
            };
            Grid.SetRow(name, row);
            grid.Children.Add(name);
            FrameworkElement detail;
            if (address)
            {
                TextBox box = new TextBox
                {
                    Name = "webhookEndpoint",
                    Text = value,
                    IsReadOnly = true,
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(8, 6, 8, 6),
                    TextWrapping = TextWrapping.NoWrap,
                    HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                    FontFamily = new FontFamily("Consolas"),
                    FontSize = 13
                };
                System.Windows.Automation.AutomationProperties.SetName(box, "Webhook 请求地址");
                detail = box;
            }
            else detail = new TextBlock { Text = value, TextWrapping = TextWrapping.Wrap, LineHeight = 22, Margin = new Thickness(0, 3, 0, 0) };
            detail.Margin = new Thickness(0, detail.Margin.Top, 0, 12);
            Grid.SetRow(detail, row);
            Grid.SetColumn(detail, 1);
            grid.Children.Add(detail);
        }

        Border MakeBadge(MessageBoxImage image)
        {
            string glyph = "i";
            Brush background = DialogChrome.Brush(0x00, 0x78, 0xD4);
            if (image == MessageBoxImage.Warning) { glyph = "!"; background = DialogChrome.Brush(0xC8, 0x6A, 0x00); }
            else if (image == MessageBoxImage.Error) { glyph = "×"; background = DialogChrome.Brush(0xC4, 0x2B, 0x1C); }
            else if (image == MessageBoxImage.Question) { glyph = "?"; }

            Border badge = new Border
            {
                Width = 30,
                Height = 30,
                CornerRadius = new CornerRadius(15),
                Background = background,
                VerticalAlignment = VerticalAlignment.Center
            };
            badge.Child = new TextBlock
            {
                Text = glyph,
                Foreground = Brushes.White,
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                TextAlignment = TextAlignment.Center
            };
            return badge;
        }

        void AddButtons(StackPanel panel, MessageBoxButton buttons)
        {
            if (buttons == MessageBoxButton.OK || buttons == MessageBoxButton.OKCancel)
                AddButton(panel, "确定", MessageBoxResult.OK, true);
            else
            {
                AddButton(panel, "是", MessageBoxResult.Yes, true);
                AddButton(panel, "否", MessageBoxResult.No, false);
            }
            if (buttons == MessageBoxButton.OKCancel || buttons == MessageBoxButton.YesNoCancel)
                AddButton(panel, "取消", MessageBoxResult.Cancel, false);
        }

        void AddButton(StackPanel panel, string text, MessageBoxResult value, bool primary)
        {
            Button button = DialogChrome.MakeRoundedButton(text, primary);
            button.IsDefault = primary;
            button.IsCancel = value == MessageBoxResult.Cancel;
            button.Margin = new Thickness(8, 0, 0, 0);
            button.Click += delegate { Finish(value); };
            panel.Children.Add(button);
        }

        void Finish(MessageBoxResult value)
        {
            result = value;
            DialogResult = true;
        }

        void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape) { Finish(MessageBoxResult.Cancel); e.Handled = true; }
            else if (e.Key == Key.Enter)
            {
                Button focused = Keyboard.FocusedElement as Button;
                if (focused != null) { focused.RaiseEvent(new RoutedEventArgs(Button.ClickEvent, focused)); e.Handled = true; return; }
                Finish(buttonSet == MessageBoxButton.OK || buttonSet == MessageBoxButton.OKCancel ? MessageBoxResult.OK : MessageBoxResult.Yes);
                e.Handled = true;
            }
        }
    }
}
