using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;

namespace Codepass
{
    sealed class PasswordSettingsDialog : Window
    {
        readonly PasswordBox oldPassword, newPassword, confirmation;
        readonly TextBlock error;
        readonly Config config;
        readonly string path;
        readonly bool disable;
        readonly List<PasswordRevealer> revealers = new List<PasswordRevealer>();

        internal PasswordSettingsDialog(Window owner, Config config, string path, bool disable)
        {
            this.config = config;
            this.path = path;
            this.disable = disable;
            Owner = owner;
            Title = disable ? "关闭密码锁" : config.LockEnabled ? "修改密码" : "设置密码锁";
            Width = 420;
            SizeToContent = SizeToContent.Height;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Foreground = SystemColors.WindowTextBrush;
            FontFamily = owner.FontFamily;
            FontSize = 14;

            Grid shellLayout = DialogChrome.BuildDialogShell(this, Title, false, delegate { DialogResult = false; });

            StackPanel panel = new StackPanel { Margin = new Thickness(24, 0, 24, 22) };
            panel.Children.Add(new TextBlock { Text = Title, FontSize = 20, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 14) });
            oldPassword = Field(panel, "当前密码", config.LockEnabled);
            newPassword = Field(panel, "新密码（至少 4 个字符）", !disable);
            confirmation = Field(panel, "再次输入新密码", !disable);
            error = new TextBlock { Foreground = Brushes.Firebrick, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 8) };
            panel.Children.Add(error);
            WrapPanel actions = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right };
            Button cancel = new Button { Content = "取消", MinWidth = 92, Height = 32, IsCancel = true, Margin = new Thickness(0, 0, 8, 0) };
            Button save = new Button { Content = disable ? "关闭密码锁" : "保存密码", MinWidth = 108, Height = 32, IsDefault = true };
            Style secondary = Res("SecondaryBtn");
            if (secondary != null) cancel.Style = secondary;
            Style primary = Res("PrimaryBtn");
            if (primary != null) save.Style = primary;
            save.Click += delegate { Confirm(); };
            actions.Children.Add(cancel);
            actions.Children.Add(save);
            panel.Children.Add(actions);
            Grid.SetRow(panel, 1);
            shellLayout.Children.Add(panel);

            Loaded += delegate { DisplayMotion.Reveal(this, shellLayout); if (config.LockEnabled) oldPassword.Focus(); else newPassword.Focus(); };
            Closed += delegate { oldPassword.Clear(); newPassword.Clear(); confirmation.Clear(); foreach (PasswordRevealer revealer in revealers) revealer.Clear(); };
        }

        Style Res(string key)
        {
            FrameworkElement root = Owner == null ? null : Owner.Content as FrameworkElement;
            return root == null ? null : root.TryFindResource(key) as Style;
        }

        PasswordBox Field(Panel panel, string label, bool visible)
        {
            TextBlock name = new TextBlock { Text = label, Margin = new Thickness(0, 12, 0, 6), Visibility = visible ? Visibility.Visible : Visibility.Collapsed };
            panel.Children.Add(name);
            PasswordBox masked = new PasswordBox();
            AutomationProperties.SetName(masked, label);
            Style addonStyle = Res("InputAddon");
            if (addonStyle == null)
            {
                masked.Height = 32;
                masked.Padding = new Thickness(6);
                masked.Visibility = name.Visibility;
                panel.Children.Add(masked);
                return masked;
            }
            masked.Style = Res("InnerPassword");
            TextBox plain = new TextBox { Style = Res("InnerInput"), Visibility = Visibility.Collapsed };
            Button toggle = new Button { Style = Res("InlineIconBtn") };
            Border addon = new Border { Style = addonStyle, HorizontalAlignment = HorizontalAlignment.Stretch, Visibility = name.Visibility };
            Grid inner = new Grid();
            inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            inner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid holder = new Grid();
            holder.Children.Add(masked);
            holder.Children.Add(plain);
            inner.Children.Add(holder);
            Grid.SetColumn(toggle, 1);
            inner.Children.Add(toggle);
            addon.Child = inner;
            panel.Children.Add(addon);
            revealers.Add(new PasswordRevealer(masked, plain, toggle));
            return masked;
        }

        internal static string Validate(bool locked, bool oldValid, bool disable, string password, string confirm)
        {
            if (locked && !oldValid) return "当前密码不正确";
            if (!disable && (password ?? "").Length < 4) return "新密码至少需要 4 个字符";
            if (!disable && password != confirm) return "两次输入的新密码不一致";
            return null;
        }

        void Confirm()
        {
            string problem = Validate(config.LockEnabled, !config.LockEnabled || config.VerifyPassword(oldPassword.Password), disable, newPassword.Password, confirmation.Password);
            if (problem != null) { error.Text = problem; return; }
            try
            {
                lock (Config.SaveGate)
                {
                    Config next = new Config(); next.CopyFrom(config);
                    if (disable) next.ClearPassword(); else next.SetPassword(newPassword.Password);
                    next.Save(path); config.CopyFrom(next);
                }
                DialogResult = true;
            }
            catch { error.Text = "保存失败，原密码锁保持不变。请检查目录权限后重试。"; }
        }
    }
}
