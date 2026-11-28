// MainWindow 的运行时 XAML 外壳、记录页、关于页及拼接常量（保持 C# 5 const string 编译期常量）。

namespace Codepass
{
    sealed partial class MainWindow
    {
        const string UiShellHeaderXaml = @"
  <!-- 圆角外壳 -->
  <Border x:Name='shell' Margin='6' CornerRadius='8' Background='#F3F3F3'
          BorderBrush='#0F000000' BorderThickness='1'>

    <Grid>
      <Grid.RowDefinitions>
        <RowDefinition Height='58'/>
        <RowDefinition Height='*'/>
        <RowDefinition Height='Auto'/>
      </Grid.RowDefinitions>

      <!-- 顶栏: 标题(可拖动) + 窗口按钮 -->
      <Border x:Name='dragBar' Grid.Row='0' Background='Transparent'
              BorderBrush='#0F000000' BorderThickness='0,0,0,1'>
        <Grid>
          <Grid.ColumnDefinitions>
            <ColumnDefinition Width='*'/>
            <ColumnDefinition Width='Auto'/>
          </Grid.ColumnDefinitions>

          <StackPanel Grid.Column='0' Orientation='Horizontal' VerticalAlignment='Center' Height='58' Margin='18,0,0,0'>
            <Image x:Name='imgAppLogo' Width='24' Height='24' Stretch='Uniform' VerticalAlignment='Center' Margin='0,0,8,0'/>
            <TextBlock Text='codepass' FontSize='14' FontWeight='SemiBold' Foreground='#E4000000' VerticalAlignment='Center' Margin='0,1,0,0'/>
          </StackPanel>

          <StackPanel Grid.Column='1' Orientation='Horizontal' VerticalAlignment='Center' Margin='6,0,8,0'>
            <Button x:Name='btnMin' Style='{StaticResource CaptionBtn}' Content='&#xE921;' AutomationProperties.Name='最小化'/>
            <Button x:Name='btnMax' Style='{StaticResource CaptionBtn}' Content='&#xE922;' AutomationProperties.Name='最大化或还原'/>
            <Button x:Name='btnClose' Style='{StaticResource CloseBtn}' Content='&#xE8BB;' AutomationProperties.Name='隐藏到托盘'/>
          </StackPanel>
        </Grid>
      </Border>

      <!-- 内容区 -->
      <Grid x:Name='businessContent' Grid.Row='1'>
        <Grid.ColumnDefinitions>
          <ColumnDefinition x:Name='navWidth' Width='178'/>
          <ColumnDefinition Width='*'/>
        </Grid.ColumnDefinitions>

        <Border x:Name='navRail' Grid.Column='0' Background='#F3F3F3' BorderBrush='#0F000000' BorderThickness='0,0,1,0' Padding='8,18'>
          <StackPanel>
            <Button x:Name='navHistory' Style='{StaticResource SideNavBtn}' Uid='&#xE81C;' Content='记录'/>
            <Button x:Name='navGeneral' Style='{StaticResource SideNavBtn}' Uid='&#xE8BD;' Content='短信设置'/>
            <Button x:Name='navEmail' Style='{StaticResource SideNavBtn}' Uid='&#xE715;' Content='邮箱设置'/>
            <Button x:Name='navSecurity' Style='{StaticResource SideNavBtn}' Uid='&#xE72E;' Content='隐私设置'/>
            <Button x:Name='navAbout' Style='{StaticResource SideNavBtn}' Uid='&#xE946;' Content='关于'/>
          </StackPanel>
        </Border>";

        const string UiPagesXaml = @"
        <!-- 记录页 -->
        <Grid x:Name='pageLog' Grid.Column='1'>
          <Grid.RowDefinitions>
            <RowDefinition Height='*'/>
            <RowDefinition Height='Auto'/>
          </Grid.RowDefinitions>

          <Border x:Name='historyRecordCard' Grid.Row='0' Style='{StaticResource RecordCard}'>
            <Grid>
              <Grid.RowDefinitions>
                <RowDefinition Height='Auto'/>
                <RowDefinition Height='Auto'/>
                <RowDefinition Height='Auto'/>
                <RowDefinition Height='Auto'/>
                <RowDefinition Height='*'/>
              </Grid.RowDefinitions>

              <StackPanel Grid.Row='0'>
                <TextBlock x:Name='historyTitle' Style='{StaticResource CardTitle}' Text='验证码记录'/>
                <Border x:Name='latestCard' Background='#E8F2FC' CornerRadius='6' Padding='12' Margin='0,0,0,8'>
                  <Grid>
                    <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                    <StackPanel>
                      <TextBlock x:Name='lblLatestCode' Text='等待验证码' FontSize='24' FontWeight='SemiBold' Foreground='#005A9E'/>
                      <TextBlock x:Name='lblLatestMeta' Style='{StaticResource Hint}' TextWrapping='Wrap' Text='收到新验证码后可在这里复制'/>
                    </StackPanel>
                    <Button x:Name='btnCopyLatest' Grid.Column='1' Style='{StaticResource PrimaryBtn}' Content='复制最新' VerticalAlignment='Center' Margin='12,0,0,0'/>
                  </Grid>
                </Border>
                <Button x:Name='btnNewRecords' Style='{StaticResource SecondaryBtn}' Content='有新记录，返回顶部' HorizontalAlignment='Left' Visibility='Collapsed' Margin='0,0,0,8'/>
              </StackPanel>

              <WrapPanel Grid.Row='1'>
                <Button x:Name='tabAllHistory' Style='{StaticResource HistoryTab}' Content='全部 (0)'/>
                <Button x:Name='tabSmsHistory' Style='{StaticResource HistoryTab}' Content='短信 (0)'/>
                <Button x:Name='tabEmailHistory' Style='{StaticResource HistoryTab}' Content='邮件 (0)'/>
              </WrapPanel>
              <StackPanel x:Name='historySearchPanel' Grid.Row='2' Margin='0,8,0,10'>
                <TextBlock x:Name='historySearchHint' Style='{StaticResource Hint}' Text='搜索记录 · Ctrl+F · 空格分隔多个词' TextWrapping='Wrap' Margin='0,0,0,6'/>
                <Grid>
                  <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                  <TextBox x:Name='txtHistorySearch' Style='{StaticResource Input}' ToolTip='搜索服务名、发件人、验证码或已保存原文；多个词以空格分隔' AutomationProperties.Name='搜索验证码记录' MaxLength='256'/>
                  <Button x:Name='btnHistoryReset' Grid.Column='1' Style='{StaticResource SecondaryBtn}' Content='重置筛选' Margin='8,0,0,0'/>
                </Grid>
              </StackPanel>

              <Grid x:Name='historyHeaders' Grid.Row='3' Height='30'>
                <Grid.ColumnDefinitions>
                  <ColumnDefinition Width='112'/>
                  <ColumnDefinition Width='1.35*'/>
                  <ColumnDefinition Width='100'/>
                  <ColumnDefinition Width='1.65*'/>
                  <ColumnDefinition Width='72'/>
                </Grid.ColumnDefinitions>
                <TextBlock Grid.Column='0' Style='{StaticResource TableHeader}' Text='时间'/>
                <TextBlock Grid.Column='1' Style='{StaticResource TableHeader}' Text='发件人'/>
                <TextBlock Grid.Column='2' Style='{StaticResource TableHeader}' Text='验证码'/>
                <TextBlock Grid.Column='3' Style='{StaticResource TableHeader}' Text='原文'/>
              </Grid>

              <Border Grid.Row='4' BorderBrush='#0F000000' BorderThickness='0,1,0,0'>
                <Grid>
                  <local:HistoryListBox x:Name='listHost' Margin='0,4,0,0' BorderThickness='0' Background='Transparent'
                                        ScrollViewer.VerticalScrollBarVisibility='Auto' ScrollViewer.HorizontalScrollBarVisibility='Disabled'
                                        ScrollViewer.CanContentScroll='True' VirtualizingPanel.IsVirtualizing='True'
                                        VirtualizingPanel.VirtualizationMode='Recycling' HorizontalContentAlignment='Stretch'
                                        SelectionMode='Single'>
                    <ListBox.ItemsPanel>
                      <ItemsPanelTemplate><VirtualizingStackPanel/></ItemsPanelTemplate>
                    </ListBox.ItemsPanel>
                    <ListBox.ItemContainerStyle>
                      <Style TargetType='ListBoxItem'>
                        <Setter Property='Padding' Value='0'/>
                        <Setter Property='Margin' Value='0'/>
                        <Setter Property='BorderThickness' Value='0'/>
                        <Setter Property='Background' Value='Transparent'/>
                        <Setter Property='HorizontalContentAlignment' Value='Stretch'/>
                        <Setter Property='Focusable' Value='False'/>
                      </Style>
                    </ListBox.ItemContainerStyle>
                    <ListBox.ItemTemplate>
                      <DataTemplate>
                        <local:HistoryRowControl Owner='{Binding RelativeSource={RelativeSource AncestorType=ListBox}, Path=Tag}' Item='{Binding}'/>
                      </DataTemplate>
                    </ListBox.ItemTemplate>
                  </local:HistoryListBox>
                  <TextBlock x:Name='lblHistoryEmpty' Style='{StaticResource Hint}' HorizontalAlignment='Center'
                             VerticalAlignment='Center' Text='暂无短信验证码记录' IsHitTestVisible='False' Visibility='Collapsed'/>
                </Grid>
              </Border>
            </Grid>
          </Border>

          <Border x:Name='historyFooter' Grid.Row='1' Background='Transparent' BorderBrush='#0F000000' BorderThickness='0,1,0,0' Padding='22,12'>
            <StackPanel>
              <StackPanel x:Name='historySettings'>
                <WrapPanel Margin='0,0,0,6'>
                  <TextBlock Text='自动清除超过' Style='{StaticResource Hint}' Margin='0,0,8,0'/>
                  <TextBox x:Name='txtHistoryRetention' Style='{StaticResource Input}' Width='72' MaxLength='5' AutomationProperties.Name='记录自动清除分钟数'/>
                  <TextBlock Text='分钟前收到的记录' Style='{StaticResource Hint}' Margin='8,0,0,0'/>
                </WrapPanel>
                <TextBlock x:Name='historyRetentionHint' Text='保留时间不代表验证码有效期；0 停用时间清理，仍最多 100 条。不删除邮箱邮件。' Style='{StaticResource Hint}' TextWrapping='Wrap' Margin='0,0,0,8'/>
              </StackPanel>
              <Grid>
                <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                <WrapPanel Grid.Column='0' VerticalAlignment='Center'>
                  <TextBlock x:Name='historyKeyboardHint' Style='{StaticResource Hint}' Text='Tab 选择操作 · Enter 执行' Margin='0,0,14,0'/>
                  <TextBlock x:Name='lblCount' Style='{StaticResource Hint}' Text='共 0 条'/>
                </WrapPanel>
                <Button x:Name='btnClear' Grid.Column='1' Style='{StaticResource SecondaryBtn}' Content='清空全部记录' HorizontalAlignment='Right' VerticalAlignment='Center'/>
              </Grid>
            </StackPanel>
          </Border>
        </Grid>

        <!-- 关于页（与设置页统一 MaxWidth 560 居中版心与 SettingsCard 卡片） -->
        <Grid x:Name='pageAbout' Grid.Column='1' Visibility='Collapsed'>
          <ScrollViewer VerticalScrollBarVisibility='Auto'>
            <StackPanel MaxWidth='560' HorizontalAlignment='Center' Margin='0,20,0,22'>

              <Border Style='{StaticResource SettingsGroup}'>
                <StackPanel>
                  <TextBlock Style='{StaticResource SettingsGroupTitle}' Text='版本与更新'/>
                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock x:Name='lblAboutVersion' Style='{StaticResource SettingsCardHeader}' Text='codepass'/>
                        <TextBlock x:Name='lblUpdateStatus' Style='{StaticResource SettingsCardDescription}'
                                   Text='检查新版后可自动下载安装，替换程序并重启；配置和记录保留。'/>
                      </StackPanel>
                      <StackPanel Grid.Row='0' Grid.Column='1' Orientation='Horizontal' HorizontalAlignment='Right' VerticalAlignment='Center'>
                        <Button x:Name='btnGithub' Style='{StaticResource SecondaryBtn}' Content='GitHub 主页'/>
                        <Button x:Name='btnUpdate' Style='{StaticResource SecondaryBtn}' Content='检查更新' Margin='8,0,0,0'/>
                      </StackPanel>
                    </Grid>
                  </Border>
                </StackPanel>
              </Border>

              <Border Style='{StaticResource SettingsGroup}'>
                <StackPanel>
                  <TextBlock Style='{StaticResource SettingsGroupTitle}' Text='设置迁移'/>
                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='导入与导出配置'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='用于换机迁移与备份；排障请用下方的脱敏诊断。'/>
                      </StackPanel>
                      <StackPanel Grid.Row='0' Grid.Column='1' Orientation='Horizontal' HorizontalAlignment='Right' VerticalAlignment='Center'>
                        <Button x:Name='btnImport' Style='{StaticResource SecondaryBtn}' Content='导入设置'/>
                        <Button x:Name='btnExport' Style='{StaticResource SecondaryBtn}' Content='导出设置' Margin='8,0,0,0'/>
                      </StackPanel>
                    </Grid>
                  </Border>
                </StackPanel>
              </Border>

              <Border Style='{StaticResource SettingsGroup}'>
                <StackPanel>
                  <TextBlock Style='{StaticResource SettingsGroupTitle}' Text='排障与诊断'/>
                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='脱敏诊断报告'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='预览并导出版本、功能开关、数量与归类状态；不含验证码、正文、账号、令牌或原始日志。'/>
                      </StackPanel>
                      <Button x:Name='btnDiagnostics' Grid.Row='0' Grid.Column='1' Style='{StaticResource SecondaryBtn}' Content='预览脱敏诊断' HorizontalAlignment='Right' VerticalAlignment='Center'/>
                    </Grid>
                  </Border>
                </StackPanel>
              </Border>

            </StackPanel>
          </ScrollViewer>
        </Grid>

      </Grid>

      <Border x:Name='settingsFeedbackHost' Grid.Row='2' Padding='18,7' BorderBrush='#0F000000' BorderThickness='0,1,0,0'>
        <TextBlock x:Name='lblSettingsFeedback' Text='就绪 · 关闭窗口后继续在托盘接收' Style='{StaticResource Hint}' TextWrapping='Wrap'/>
      </Border>

      <Border x:Name='lockOverlay' KeyboardNavigation.TabNavigation='Cycle' KeyboardNavigation.ControlTabNavigation='Cycle' Grid.Column='0' Grid.ColumnSpan='2' Grid.Row='0' Grid.RowSpan='3' Background='#F3F3F3' CornerRadius='8' Panel.ZIndex='100' Visibility='Collapsed'>
        <StackPanel Width='360' HorizontalAlignment='Center' VerticalAlignment='Center'>
          <TextBlock Text='程序已锁定' FontSize='20' FontWeight='SemiBold' Foreground='#E4000000' HorizontalAlignment='Center'/>
          <TextBlock Text='请输入密码后继续使用' Style='{StaticResource Hint}' HorizontalAlignment='Center' Margin='0,10,0,16'/>
          <Border Style='{StaticResource InputAddon}' Width='300' HorizontalAlignment='Center'>
            <Grid>
              <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
              <Grid Grid.Column='0'>
                <PasswordBox x:Name='txtUnlockPassword' Style='{StaticResource InnerPassword}'/>
                <TextBox x:Name='txtUnlockPlain' Style='{StaticResource InnerInput}' Visibility='Collapsed'/>
              </Grid>
              <Button x:Name='btnUnlockEye' Grid.Column='1' Style='{StaticResource InlineIconBtn}' AutomationProperties.Name='显示或隐藏密码'/>
            </Grid>
          </Border>
          <Button x:Name='btnUnlock' Style='{StaticResource PrimaryBtn}' Content='解锁' Margin='0,14,0,0'/>
          <TextBlock x:Name='lblUnlockError' Foreground='#C42B1C' FontSize='12' TextAlignment='Center' Margin='0,10,0,0'/>
        </StackPanel>
      </Border>

      <!-- 轻提示 (toast) -->
      <Border x:Name='toastBox' Grid.Column='0' Grid.ColumnSpan='2' Grid.Row='0' Grid.RowSpan='2' Panel.ZIndex='120'
              HorizontalAlignment='Center' VerticalAlignment='Bottom' Margin='0,0,0,92'
              Background='#E6253047' CornerRadius='14' Padding='18,9' Visibility='Collapsed'
              IsHitTestVisible='False'>
        <TextBlock x:Name='toastText' Foreground='#FFFFFF' FontSize='13'/>
      </Border>
    </Grid>
  </Border>
</Grid>";

        const string UiXaml = UiStylesXaml + UiShellHeaderXaml + UiSettingsXaml + UiPagesXaml;
    }
}
