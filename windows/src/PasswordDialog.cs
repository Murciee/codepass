using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MessageBox = Codepass.CodepassDialog;

namespace Codepass
{
    sealed class PasswordDialog : Window
    {
        readonly PasswordBox box;
        readonly PasswordRevealer revealer;
        readonly Func<string, string> validator;

        public string Password { get { return box == null ? "" : box.Password; } }

        public PasswordDialog(Window owner, string title, string hint, Func<string, string> validator)
        {
            this.validator = validator;
            Owner = owner;
            Title = title;
            Width = 390;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            FontFamily = new FontFamily("Microsoft YaHei UI, Segoe UI");
            FontSize = 13.5;
            if (owner != null) Icon = owner.Icon;

            Grid layout = DialogChrome.BuildDialogShell(this, title, true, delegate { DialogResult = false; });

            StackPanel panel = new StackPanel { Margin = new Thickness(24, 8, 24, 0) };
            panel.Children.Add(new TextBlock { Text = hint, Foreground = DialogChrome.Brush(0x61, 0x61, 0x61) });

            FrameworkElement ownerRoot = owner == null ? null : owner.Content as FrameworkElement;
            Style addonStyle = ownerRoot == null ? null : ownerRoot.TryFindResource("InputAddon") as Style;
            StackPanel field = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 14, 0, 0) };

            box = new PasswordBox();
            TextBox plain = new TextBox();
            Button toggle = new Button();
            if (addonStyle != null)
            {
                box.Style = ownerRoot.TryFindResource("InnerPassword") as Style;
                plain.Style = ownerRoot.TryFindResource("InnerInput") as Style;
                toggle.Style = ownerRoot.TryFindResource("InlineIconBtn") as Style;
                Border addon = new Border { Style = addonStyle, Width = 300, HorizontalAlignment = HorizontalAlignment.Left };
                Grid inner = new Grid();
                inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                inner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                Grid holder = new Grid();
                holder.Children.Add(box);
                holder.Children.Add(plain);
                inner.Children.Add(holder);
                Grid.SetColumn(toggle, 1);
                inner.Children.Add(toggle);
                addon.Child = inner;
                field.Children.Add(addon);
            }
            else
            {
                box.Template = DialogChrome.CreatePasswordTemplate();
                box.Height = 32; box.Width = 240; box.VerticalContentAlignment = VerticalAlignment.Center;
                plain.Template = DialogChrome.CreateFieldTemplate(typeof(TextBox));
                plain.Height = 32; plain.Width = 240; plain.VerticalContentAlignment = VerticalAlignment.Center;
                toggle.Style = ownerRoot == null ? null : ownerRoot.TryFindResource("SecondaryBtn") as Style;
                toggle.Width = 68; toggle.Margin = new Thickness(8, 0, 0, 0); toggle.VerticalAlignment = VerticalAlignment.Center;
                field.Children.Add(box); field.Children.Add(plain); field.Children.Add(toggle);
            }
            plain.Visibility = Visibility.Collapsed;
            revealer = new PasswordRevealer(box, plain, toggle);

            panel.Children.Add(field);
            Grid.SetRow(panel, 1);
            layout.Children.Add(panel);

            StackPanel buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(24, 14, 24, 22)
            };
            Button cancel = DialogChrome.MakeRoundedButton("取消", false);
            cancel.Margin = new Thickness(8, 0, 0, 0);
            cancel.Click += delegate { DialogResult = false; };
            buttons.Children.Add(cancel);
            Button ok = DialogChrome.MakeRoundedButton("确定", true);
            ok.Margin = new Thickness(8, 0, 0, 0);
            ok.Click += delegate { TryConfirm(); };
            buttons.Children.Add(ok);
            Grid.SetRow(buttons, 2);
            layout.Children.Add(buttons);

            KeyEventHandler onKey = delegate(object sender, KeyEventArgs e)
            {
                if (e.Key == Key.Enter) { TryConfirm(); e.Handled = true; }
                else if (e.Key == Key.Escape) { DialogResult = false; e.Handled = true; }
            };
            box.KeyDown += onKey;
            plain.KeyDown += onKey;
            Loaded += delegate { DisplayMotion.Reveal(this, layout); box.Focus(); };
        }

        void TryConfirm()
        {
            string error = validator == null ? null : validator(box.Password);
            if (!String.IsNullOrEmpty(error))
            {
                revealer.Clear();
                MessageBox.Show(this, error, "安全性", MessageBoxButton.OK, MessageBoxImage.Warning);
                box.Focus();
                return;
            }
            DialogResult = true;
        }

        internal void ClearInput()
        {
            if (revealer != null) revealer.Clear();
        }
    }
}
