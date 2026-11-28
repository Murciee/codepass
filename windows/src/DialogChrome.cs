using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shell;

namespace Codepass
{
    /// <summary>弹窗与子窗口的统一 Fluent 外壳、圆角阴影与通用按钮/输入框模板。</summary>
    static class DialogChrome
    {
        internal static SolidColorBrush Brush(byte r, byte g, byte b)
        {
            SolidColorBrush brush = new SolidColorBrush(Color.FromRgb(r, g, b));
            brush.Freeze();
            return brush;
        }

        internal static Button CloseButton()
        {
            Button button = new Button
            {
                Width = 34,
                Height = 30,
                Padding = new Thickness(0),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                FocusVisualStyle = null,
                Cursor = Cursors.Hand,
                Template = CreateBareButtonTemplate()
            };
            Border border = new Border { CornerRadius = new CornerRadius(4) };
            border.Child = new TextBlock
            {
                Text = "×",
                FontSize = 18,
                Foreground = Brush(0x1C, 0x1C, 0x1C),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            button.Content = border;
            return button;
        }

        internal static Grid BuildDialogShell(Window dialog, string title, bool showTitleText, Action onClose)
        {
            Border shadow = new Border
            {
                Margin = new Thickness(12),
                Background = Brush(0xF3, 0xF3, 0xF3),
                CornerRadius = new CornerRadius(8),
                IsHitTestVisible = false,
                Effect = new DropShadowEffect
                {
                    BlurRadius = 18,
                    ShadowDepth = 0,
                    Opacity = 0.12,
                    Color = Color.FromRgb(0x1A, 0x1A, 0x1A)
                }
            };
            Border shell = new Border
            {
                Margin = new Thickness(12),
                Background = Brush(0xF3, 0xF3, 0xF3),
                BorderBrush = Brush(0xEB, 0xEB, 0xEB),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8)
            };
            Grid layout = new Grid();
            layout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(46) });
            layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Grid titleBar = new Grid { Margin = new Thickness(18, 0, 8, 0) };
            titleBar.MouseLeftButtonDown += delegate(object sender, MouseButtonEventArgs e)
            {
                if (e.ButtonState == MouseButtonState.Pressed) { try { dialog.DragMove(); } catch { } }
            };
            if (showTitleText)
            {
                titleBar.Children.Add(new TextBlock
                {
                    Text = title ?? "",
                    FontSize = 14.5,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = Brush(0x1C, 0x1C, 0x1C),
                    VerticalAlignment = VerticalAlignment.Center
                });
            }
            Button close = CloseButton();
            close.HorizontalAlignment = HorizontalAlignment.Right;
            close.VerticalAlignment = VerticalAlignment.Center;
            close.Click += delegate { if (onClose != null) onClose(); };
            titleBar.Children.Add(close);
            Grid.SetRow(titleBar, 0);
            layout.Children.Add(titleBar);

            shell.Child = layout;
            Grid host = new Grid();
            host.Children.Add(shadow);
            host.Children.Add(shell);
            dialog.Content = host;
            return layout;
        }

        internal static void ApplyResizableToolWindow(Window dialog, Grid layout, Window owner, string title, string subtitle, Action onClose)
        {
            dialog.Owner = owner;
            dialog.Title = title;
            dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            dialog.ShowInTaskbar = false;
            dialog.ResizeMode = ResizeMode.CanResize;
            dialog.WindowStyle = WindowStyle.None;
            dialog.AllowsTransparency = false;
            dialog.Background = Brush(0xF3, 0xF3, 0xF3);
            if (owner != null) { dialog.FontFamily = owner.FontFamily; dialog.Icon = owner.Icon; }

            WindowChrome chrome = new WindowChrome
            {
                CaptionHeight = 0,
                ResizeBorderThickness = new Thickness(8),
                CornerRadius = new CornerRadius(8),
                GlassFrameThickness = new Thickness(0)
            };
            WindowChrome.SetWindowChrome(dialog, chrome);
            dialog.SourceInitialized += delegate
            {
                WindowShape.Apply(dialog);
                WindowShape.ApplyModernFrame(dialog);
                WindowShape.ApplyMica(dialog, layout);
            };
            dialog.SizeChanged += delegate { WindowShape.Apply(dialog); };
            dialog.StateChanged += delegate { WindowShape.Apply(dialog); };

            Grid titleBar = new Grid { Background = Brushes.Transparent, Margin = new Thickness(20, 14, 10, 10) };
            titleBar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            titleBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            titleBar.MouseLeftButtonDown += delegate(object sender, MouseButtonEventArgs e)
            {
                if (e.ClickCount == 2)
                {
                    dialog.WindowState = dialog.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
                    return;
                }
                if (e.ButtonState == MouseButtonState.Pressed) { try { dialog.DragMove(); } catch { } }
            };

            StackPanel heading = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            heading.Children.Add(new TextBlock
            {
                Text = title ?? "",
                FontSize = 15,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brush(0x1C, 0x1C, 0x1C)
            });
            if (!string.IsNullOrEmpty(subtitle))
            {
                heading.Children.Add(new TextBlock
                {
                    Text = subtitle,
                    FontSize = 12,
                    Foreground = Brush(0x61, 0x61, 0x61),
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 3, 12, 0)
                });
            }
            titleBar.Children.Add(heading);

            Button close = CloseButton();
            FrameworkElement ownerRoot = owner == null ? null : owner.Content as FrameworkElement;
            Style closeStyle = ownerRoot == null ? null : ownerRoot.TryFindResource("CloseBtn") as Style;
            if (closeStyle != null) { close.Style = closeStyle; close.Content = "\uE8BB"; }
            close.VerticalAlignment = VerticalAlignment.Top;
            close.Click += delegate { if (onClose != null) onClose(); };
            Grid.SetColumn(close, 1);
            titleBar.Children.Add(close);

            Grid.SetRow(titleBar, 0);
            layout.Children.Add(titleBar);
        }

        internal static Button MakeRoundedButton(string text, bool primary)
        {
            Button button = new Button
            {
                Width = primary ? 88 : 78,
                Height = 32,
                Padding = new Thickness(0),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                FocusVisualStyle = null,
                Cursor = Cursors.Hand,
                Template = CreateBareButtonTemplate()
            };
            Border border = new Border
            {
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(18, 0, 18, 0)
            };
            Brush normalBackground = primary ? Brush(0x00, 0x78, 0xD4) : Brushes.White;
            Brush hoverBackground = primary ? Brush(0x1A, 0x84, 0xD5) : Brush(0xF6, 0xF6, 0xF6);
            Brush pressedBackground = primary ? Brush(0x33, 0x93, 0xDA) : Brush(0xED, 0xED, 0xED);
            Brush normalBorder = primary ? Brushes.Transparent : Brush(0xEB, 0xEB, 0xEB);
            border.Background = normalBackground;
            border.BorderBrush = normalBorder;
            border.BorderThickness = primary ? new Thickness(0) : new Thickness(1);
            border.Child = new TextBlock
            {
                Text = text,
                FontSize = 13.5,
                Foreground = primary ? Brushes.White : Brush(0x1C, 0x1C, 0x1C),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            button.Content = border;
            button.MouseEnter += delegate { border.Background = hoverBackground; border.BorderBrush = normalBorder; };
            button.MouseLeave += delegate { border.Background = normalBackground; border.BorderBrush = normalBorder; };
            button.PreviewMouseLeftButtonDown += delegate { border.Background = pressedBackground; border.BorderBrush = normalBorder; };
            button.PreviewMouseLeftButtonUp += delegate { border.Background = button.IsMouseOver ? hoverBackground : normalBackground; border.BorderBrush = normalBorder; };
            return button;
        }

        internal static ControlTemplate CreateBareButtonTemplate()
        {
            ControlTemplate template = new ControlTemplate(typeof(Button));
            FrameworkElementFactory root = new FrameworkElementFactory(typeof(Border));
            root.SetValue(Border.BackgroundProperty, Brushes.Transparent);
            root.SetValue(Border.BorderThicknessProperty, new Thickness(0));
            FrameworkElementFactory content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.ContentSourceProperty, "Content");
            content.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
            content.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch);
            root.AppendChild(content);
            template.VisualTree = root;
            return template;
        }

        internal static ControlTemplate CreatePasswordTemplate()
        {
            return CreateFieldTemplate(typeof(PasswordBox));
        }

        internal static ControlTemplate CreateFieldTemplate(Type targetType)
        {
            ControlTemplate template = new ControlTemplate(targetType);
            FrameworkElementFactory border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.BackgroundProperty, Brush(0xFB, 0xFB, 0xFB));
            border.SetValue(Border.BorderBrushProperty, Brush(0xEB, 0xEB, 0xEB));
            border.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(4));
            FrameworkElementFactory host = new FrameworkElementFactory(typeof(ScrollViewer));
            host.Name = "PART_ContentHost";
            host.SetValue(ScrollViewer.FocusableProperty, false);
            host.SetValue(FrameworkElement.MarginProperty, new Thickness(6, 0, 7, 0));
            host.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(host);
            template.VisualTree = border;
            return template;
        }
    }
}
