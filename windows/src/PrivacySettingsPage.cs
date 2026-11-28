using System;
using System.Windows;
using System.Windows.Controls;

namespace Codepass
{
    /// <summary>隐私与密码锁页面组件。</summary>
    sealed class PrivacySettingsPage
    {
        readonly FrameworkElement root;
        readonly Config cfg;
        readonly Border[] cards;
        readonly ComboBox cmbPrivacy, cmbEmailPrivacy;
        readonly CheckBox chkAutoLock;
        readonly Button btnSecurity, btnDisableLock, btnLock;
        bool loading;

        internal event Action<SettingsSection> SaveRequested;
        internal event Action ConfigureSecurityRequested;
        internal event Action DisableLockRequested;
        internal event Action LockRequested;

        internal PrivacySettingsPage(FrameworkElement root, Config cfg)
        {
            this.root = root;
            this.cfg = cfg;
            cards = new Border[] { Find<Border>("cardNotify"), Find<Border>("cardSecurity") };
            cmbPrivacy = Find<ComboBox>("cmbPrivacy");
            cmbEmailPrivacy = Find<ComboBox>("cmbEmailPrivacy");
            chkAutoLock = Find<CheckBox>("chkAutoLock");
            btnSecurity = Find<Button>("btnSecurity");
            btnDisableLock = Find<Button>("btnDisableLock");
            btnLock = Find<Button>("btnLock");

            cmbPrivacy.SelectionChanged += delegate { Save(SettingsSection.Privacy); };
            cmbEmailPrivacy.SelectionChanged += delegate { Save(SettingsSection.Privacy); };
            chkAutoLock.Click += delegate { Save(SettingsSection.Privacy); };
            btnSecurity.Click += delegate { if (ConfigureSecurityRequested != null) ConfigureSecurityRequested(); };
            btnDisableLock.Click += delegate { if (DisableLockRequested != null) DisableLockRequested(); };
            btnLock.Click += delegate { if (LockRequested != null) LockRequested(); };
        }

        internal Border Anchor { get { return cards[0]; } }

        T Find<T>(string name) where T : FrameworkElement
        {
            T control = root.FindName(name) as T;
            if (control == null) throw new InvalidOperationException("隐私设置页缺少控件：" + name);
            return control;
        }

        internal void SetVisible(bool visible)
        {
            Visibility state = visible ? Visibility.Visible : Visibility.Collapsed;
            foreach (Border card in cards) card.Visibility = state;
        }

        internal void Load()
        {
            loading = true;
            try
            {
                cmbPrivacy.SelectedIndex = cfg.PrivacyMode < 0 || cfg.PrivacyMode > 2 ? 0 : cfg.PrivacyMode;
                cmbEmailPrivacy.SelectedIndex = cfg.EmailPrivacyMode;
                RefreshControls();
            }
            finally { loading = false; }
        }

        internal void RefreshControls()
        {
            btnSecurity.Content = cfg.LockEnabled ? "修改密码" : "设置密码锁";
            btnDisableLock.Visibility = cfg.LockEnabled ? Visibility.Visible : Visibility.Collapsed;
            chkAutoLock.IsChecked = cfg.AutoLockEnabled;
            chkAutoLock.IsEnabled = cfg.LockEnabled;
            btnLock.Visibility = cfg.LockEnabled ? Visibility.Visible : Visibility.Collapsed;
        }

        internal bool ReadDraft(SettingsSection section, Config draft)
        {
            if ((section & SettingsSection.Privacy) != 0)
            {
                draft.PrivacyMode = cmbPrivacy.SelectedIndex;
                draft.EmailPrivacyMode = cmbEmailPrivacy.SelectedIndex;
                draft.AutoLockEnabled = chkAutoLock.IsChecked == true;
            }
            return true;
        }

        internal SettingsSection SectionFor(FrameworkElement control)
        {
            if (control == cmbPrivacy || control == cmbEmailPrivacy || control == chkAutoLock) return SettingsSection.Privacy;
            return (SettingsSection)0;
        }

        void Save(SettingsSection section) { if (!loading && SaveRequested != null) SaveRequested(section); }
    }
}
