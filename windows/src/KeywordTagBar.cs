using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Codepass
{
    /// <summary>关键词标签栏：统一处理去重渲染、逐条移除与折叠输入框追加。</summary>
    sealed class KeywordTagBar
    {
        internal delegate bool Validator(string input, out string normalized, out string error);

        readonly TextBox sourceBox, addBox;
        readonly WrapPanel tagsPanel;
        readonly Validator validator;
        readonly Action onCommit;
        readonly Action<string> onError;
        readonly Action onRendered;
        readonly Brush chipBg = DialogChrome.Brush(0xE8, 0xF2, 0xFC);
        readonly Brush accent = SystemParameters.HighContrast ? SystemColors.WindowTextBrush : DialogChrome.Brush(0x00, 0x78, 0xD4);
        readonly Brush faint = SystemParameters.HighContrast ? SystemColors.WindowTextBrush : DialogChrome.Brush(0x61, 0x61, 0x61);

        internal KeywordTagBar(TextBox sourceBox, WrapPanel tagsPanel, TextBox addBox, Button addButton,
            Validator validator, Action onCommit, Action<string> onError, Action onRendered = null)
        {
            this.sourceBox = sourceBox;
            this.tagsPanel = tagsPanel;
            this.addBox = addBox;
            this.validator = validator;
            this.onCommit = onCommit;
            this.onError = onError;
            this.onRendered = onRendered;

            if (sourceBox != null) sourceBox.TextChanged += delegate { Render(); };
            if (addButton != null) addButton.Click += delegate { Add(); };
            if (addBox != null)
            {
                addBox.KeyDown += delegate(object sender, KeyEventArgs e)
                {
                    if (e.Key == Key.Return) { Add(); e.Handled = true; }
                    else if (e.Key == Key.Escape) { addBox.Clear(); addBox.Visibility = Visibility.Collapsed; e.Handled = true; }
                };
                addBox.LostKeyboardFocus += delegate
                {
                    if (addBox.Text.Length == 0) addBox.Visibility = Visibility.Collapsed;
                };
            }
        }

        internal static List<string> ParseList(string text)
        {
            List<string> list = new List<string>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string line in (text ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
            {
                string value = line.Trim();
                if (value.Length > 0 && seen.Add(value)) list.Add(value);
            }
            return list;
        }

        internal void Render()
        {
            if (tagsPanel == null || sourceBox == null) return;
            tagsPanel.Children.Clear();
            foreach (string keyword in ParseList(sourceBox.Text))
            {
                string value = keyword;
                Border chip = new Border
                {
                    Background = chipBg,
                    CornerRadius = new CornerRadius(12),
                    Padding = new Thickness(10, 2, 6, 2),
                    Margin = new Thickness(0, 0, 6, 6)
                };
                StackPanel content = new StackPanel { Orientation = Orientation.Horizontal };
                content.Children.Add(new TextBlock
                {
                    Text = value,
                    Foreground = accent,
                    FontSize = 13,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    MaxWidth = 250,
                    ToolTip = value
                });
                Button remove = new Button
                {
                    Content = "×",
                    Width = 24,
                    Height = 24,
                    FontSize = 16,
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Foreground = faint,
                    Cursor = Cursors.Hand,
                    ToolTip = "移除关键字",
                    Margin = new Thickness(4, 0, 0, 0)
                };
                AutomationProperties.SetName(remove, "移除关键字 " + value);
                remove.Click += delegate
                {
                    List<string> words = ParseList(sourceBox.Text);
                    words.Remove(value);
                    sourceBox.Text = string.Join("\n", words.ToArray());
                    if (onCommit != null) onCommit();
                };
                content.Children.Add(remove);
                chip.Child = content;
                tagsPanel.Children.Add(chip);
            }
            if (onRendered != null) onRendered();
        }

        internal void Add()
        {
            if (addBox == null || sourceBox == null) return;
            if (addBox.Visibility != Visibility.Visible)
            {
                addBox.Visibility = Visibility.Visible;
                addBox.Focus();
                return;
            }
            string merged = string.Join("\n", ParseList(sourceBox.Text + "\n" + addBox.Text).ToArray());
            string normalized = merged;
            string error;
            if (validator != null && !validator(merged, out normalized, out error))
            {
                if (onError != null) onError(error);
                return;
            }
            sourceBox.Text = normalized;
            addBox.Clear();
            if (onCommit != null) onCommit();
        }
    }
}
