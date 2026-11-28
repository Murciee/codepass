// MainWindow 设置页 XAML 片段（短信、公网中转、邮箱、隐私与密码锁）。

namespace Codepass
{
    sealed partial class MainWindow
    {
        const string UiSettingsXaml = @"
        <!-- 设置页 -->
        <Grid x:Name='pageSet' Grid.Column='1' Visibility='Collapsed'>
          <ScrollViewer x:Name='settingsScroll' VerticalScrollBarVisibility='Auto'>
            <StackPanel MaxWidth='560' HorizontalAlignment='Center' Margin='0,20,0,22'>

              <Border Background='#FFF4CE' CornerRadius='6' Padding='10' Margin='0,0,0,12' x:Name='storageErrorBanner' Visibility='Collapsed'>
                <StackPanel>
                  <TextBlock x:Name='lblStorageError' TextWrapping='Wrap' Foreground='#8A4B08' FontSize='12'/>
                  <Button x:Name='btnStorageRetry' Style='{StaticResource SecondaryBtn}' Content='重试保存与邮件检查' HorizontalAlignment='Left' Margin='0,8,0,0'/>
                </StackPanel>
              </Border>

              <!-- 分组：电脑端接收 -->
              <Border x:Name='cardGeneral' Style='{StaticResource SettingsGroup}'>
                <StackPanel>
                  <TextBlock Style='{StaticResource SettingsGroupTitle}' Text='电脑端接收'/>
                  <TextBlock Style='{StaticResource SettingsGroupDescription}' Text='局域网接收需设置访问令牌；未设置时只监听本机，改端口或令牌后重启。'/>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='监听端口'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='1～65535'/>
                      </StackPanel>
                      <TextBox x:Name='txtPort' Grid.Row='0' Grid.Column='1' Style='{StaticResource Input}' Width='72' HorizontalAlignment='Right'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='访问令牌'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='局域网请求的校验口令；留空表示不校验'/>
                      </StackPanel>
                      <StackPanel x:Name='tokenHost' Grid.Row='0' Grid.Column='1' HorizontalAlignment='Right' VerticalAlignment='Center'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}' Tag='SettingsToggle'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='静默启动'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='随 Windows 静默启动 codepass（驻留托盘）'/>
                      </StackPanel>
                      <CheckBox x:Name='chkStartup' Grid.Row='0' Grid.Column='1' HorizontalAlignment='Right' VerticalAlignment='Center' AutomationProperties.Name='静默启动'/>
                    </Grid>
                  </Border>
                </StackPanel>
              </Border>

              <!-- 分组：手机连接与验证码处理 -->
              <Border x:Name='cardNetwork' Style='{StaticResource SettingsGroup}'>
                <StackPanel>
                  <TextBlock Style='{StaticResource SettingsGroupTitle}' Text='手机连接'/>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='电脑 IPv4 地址'/>
                        <StackPanel Orientation='Horizontal' Margin='0,4,0,0'>
                          <Button x:Name='btnDetect' Style='{StaticResource FieldLinkBtn}' Content='检测本机地址' AutomationProperties.Name='检测本机地址'/>
                          <Button x:Name='btnTestPc' Style='{StaticResource FieldLinkBtn}' Content='测试连通性' Margin='14,0,0,0'/>
                        </StackPanel>
                        <TextBlock x:Name='lblPcStatus' Style='{StaticResource SettingsCardDescription}' Margin='0,4,0,0'/>
                      </StackPanel>
                      <TextBox x:Name='txtPcIp' Grid.Row='0' Grid.Column='1' Style='{StaticResource Input}' Width='132' HorizontalAlignment='Right'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='验证码长度'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='1～32；不在此范围的数字不算验证码'/>
                      </StackPanel>
                      <Grid x:Name='codeLengthRow' Grid.Row='0' Grid.Column='1' HorizontalAlignment='Right'>
                        <StackPanel Orientation='Horizontal'>
                          <TextBox x:Name='txtMin' Style='{StaticResource Input}' Width='46' HorizontalAlignment='Center' AutomationProperties.Name='最短验证码长度'/>
                          <TextBlock Text='~' Foreground='#6B7280' FontSize='13' VerticalAlignment='Center' Margin='8,0,8,0'/>
                          <TextBox x:Name='txtMax' Style='{StaticResource Input}' Width='46' HorizontalAlignment='Center' AutomationProperties.Name='最长验证码长度'/>
                        </StackPanel>
                      </Grid>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='自动清除剪贴板'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='0 表示不清除'/>
                      </StackPanel>
                      <Border Grid.Row='0' Grid.Column='1' Style='{StaticResource InputAddon}' Width='92' HorizontalAlignment='Right'>
                        <Grid>
                          <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                          <TextBox x:Name='txtClear' Grid.Column='0' Style='{StaticResource InnerInput}'/>
                          <TextBlock Grid.Column='1' Style='{StaticResource InputSuffix}' Text='秒'/>
                        </Grid>
                      </Border>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}' Tag='SettingsToggle'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='桌面通知'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='收到验证码后显示通知'/>
                      </StackPanel>
                      <CheckBox x:Name='chkTip' Grid.Row='0' Grid.Column='1' HorizontalAlignment='Right' VerticalAlignment='Center' AutomationProperties.Name='桌面通知'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='手机脚本接入'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='复制配置给手机脚本，或查看 Webhook 接入说明'/>
                      </StackPanel>
                      <StackPanel Grid.Row='0' Grid.Column='1' Orientation='Horizontal' HorizontalAlignment='Right' VerticalAlignment='Center'>
                        <Button x:Name='btnGen' Style='{StaticResource SecondaryBtn}' Content='复制配置'/>
                        <Button x:Name='btnWebhook' Style='{StaticResource SecondaryBtn}' Content='Webhook 接入' Margin='8,0,0,0'/>
                      </StackPanel>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='测试信息'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='模拟一条短信，验证记录、复制与通知'/>
                      </StackPanel>
                      <Button x:Name='btnTestSms' Grid.Row='0' Grid.Column='1' Style='{StaticResource SecondaryBtn}' Content='模拟收到短信' HorizontalAlignment='Right' VerticalAlignment='Center'/>
                    </Grid>
                  </Border>
                </StackPanel>
              </Border>

              <!-- 分组：公网中转 -->
              <Border x:Name='cardNtfy' Style='{StaticResource SettingsGroup}'>
                <StackPanel>
                  <TextBlock Style='{StaticResource SettingsGroupTitle}' Text='公网中转'/>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='服务器地址'/>
                        <StackPanel Orientation='Horizontal' Margin='0,3,0,0'>
                          <TextBlock Style='{StaticResource SettingsCardDescription}' Margin='0' VerticalAlignment='Center' Text='必须是 HTTPS 地址 ·'/>
                          <Button x:Name='btnTestNtfy' Style='{StaticResource FieldLinkBtn}' Content='测试连通性' Margin='3,0,0,0'/>
                        </StackPanel>
                      </StackPanel>
                      <TextBox x:Name='txtNtfyServer' Grid.Row='0' Grid.Column='1' Style='{StaticResource Input}' Width='{DynamicResource SettingsInputWidth}' HorizontalAlignment='Right'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='主题名称'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='留空表示停用'/>
                      </StackPanel>
                      <TextBox x:Name='txtNtfyTopic' Grid.Row='0' Grid.Column='1' Style='{StaticResource Input}' Width='{DynamicResource SettingsInputWidth}' HorizontalAlignment='Right'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='访问令牌'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='ntfy 服务的令牌；留空表示不需要'/>
                      </StackPanel>
                      <StackPanel x:Name='ntfyTokenHost' Grid.Row='0' Grid.Column='1' HorizontalAlignment='Right' VerticalAlignment='Center'/>
                    </Grid>
                  </Border>
                </StackPanel>
              </Border>

              <!-- 分组：短信过滤规则 -->
              <Border x:Name='cardSmsFilters' Style='{StaticResource SettingsGroup}'>
                <StackPanel>
                  <TextBlock Style='{StaticResource SettingsGroupTitle}' Text='短信过滤'/>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCardStacked'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='接收关键字'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='短信包含任一关键字才会收取；留空表示全部收取；点 × 移除。'/>
                        <WrapPanel x:Name='acceptKeywordTags' Margin='0,8,0,0'/>
                      </StackPanel>
                      <Grid Tag='FieldActions' Grid.Row='1' Grid.Column='0' HorizontalAlignment='Right'>
                        <Grid.ColumnDefinitions><ColumnDefinition Width='Auto'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
                        <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                        <TextBox x:Name='txtAcceptKeywordAdd' Style='{StaticResource Input}' Width='160' Visibility='Collapsed' ToolTip='输入关键字，按回车添加；支持粘贴多行'/>
                        <WrapPanel Grid.Column='1'>
                          <Button x:Name='btnAcceptKeywordAdd' Style='{StaticResource SecondaryBtn}' Content='添加'/>
                          <Button x:Name='btnAcceptKeywordDefault' Style='{StaticResource SecondaryBtn}' Content='恢复默认' Margin='8,0,0,0'/>
                        </WrapPanel>
                      </Grid>
                      <StackPanel Grid.Row='2' Grid.Column='0' Margin='0,6,0,0'>
                        <Expander Header='批量编辑（每行一个关键字）' FontSize='12.5'>
                          <TextBox x:Name='txtAcceptKeywords' Style='{StaticResource Input}' Margin='0,6,0,0'
                                   Height='Auto' MinHeight='32' MaxHeight='96' Padding='6,3,7,3'
                                   AcceptsReturn='True' TextWrapping='Wrap' VerticalScrollBarVisibility='Auto'/>
                        </Expander>
                      </StackPanel>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='短信长度上限'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='1～10000；推荐 500。超过上限整条忽略，不记入历史、不提示、不复制，空格和换行也计入'/>
                      </StackPanel>
                      <Border Grid.Row='0' Grid.Column='1' Style='{StaticResource InputAddon}' Width='118' HorizontalAlignment='Right'>
                        <Grid>
                          <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                          <TextBox x:Name='txtSmsMaxLength' Grid.Column='0' Style='{StaticResource InnerInput}'/>
                          <TextBlock Grid.Column='1' Style='{StaticResource InputSuffix}' Text='字符'/>
                        </Grid>
                      </Border>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCardStacked'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='过滤关键字'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='每行一个关键字，短信包含任一关键字时直接忽略；留空表示不启用'/>
                      </StackPanel>
                      <TextBox x:Name='txtFilterKeywords' Grid.Row='1' Grid.Column='0' Style='{StaticResource Input}'
                               Height='Auto' MinHeight='32' MaxHeight='96' Padding='6,3,7,3'
                               AcceptsReturn='True' TextWrapping='Wrap' VerticalScrollBarVisibility='Auto'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCardStacked'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='过滤正则'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='每行一条 .NET 正则表达式，任一匹配时直接忽略；留空表示不启用'/>
                      </StackPanel>
                      <TextBox x:Name='txtFilterRegex' Grid.Row='1' Grid.Column='0' Style='{StaticResource Input}'
                               Height='Auto' MinHeight='32' MaxHeight='96' Padding='6,3,7,3'
                               AcceptsReturn='True' TextWrapping='Wrap' VerticalScrollBarVisibility='Auto'/>
                    </Grid>
                  </Border>
                </StackPanel>
              </Border>

              <!-- 分组：邮箱连接 -->
              <Border x:Name='cardEmail' Style='{StaticResource SettingsGroup}'>
                <StackPanel>
                  <TextBlock Style='{StaticResource SettingsGroupTitle}' Text='邮箱连接'/>
                  <TextBlock Style='{StaticResource SettingsGroupDescription}' Text='连接需测试并保存；接收规则自动保存。'/>

                  <Border Style='{StaticResource SettingsCard}' Tag='SettingsToggle'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='启用邮箱接收'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='接收邮箱里的验证码邮件'/>
                        <StackPanel x:Name='emailRuntimeActions' Orientation='Horizontal' Margin='0,4,0,0' Visibility='Collapsed'>
                          <Button x:Name='btnEmailCheckNow' Style='{StaticResource FieldLinkBtn}' Content='立即检查并复查近 30 分钟'/>
                        </StackPanel>
                        <TextBlock x:Name='lblEmailRuntime' Style='{StaticResource SettingsCardDescription}' Margin='0,4,0,0'/>
                      </StackPanel>
                      <CheckBox x:Name='chkEmail' Grid.Row='0' Grid.Column='1' HorizontalAlignment='Right' VerticalAlignment='Center' AutomationProperties.Name='启用邮箱接收'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='邮箱服务'/>
                        <TextBlock x:Name='emailProviderHint' Style='{StaticResource SettingsCardDescription}'/>
                      </StackPanel>
                      <ComboBox x:Name='cmbEmailProvider' Grid.Row='0' Grid.Column='1' Height='32' FontSize='14' Width='130' HorizontalAlignment='Right' VerticalAlignment='Center'
                                Style='{StaticResource PrivacyCombo}' ItemContainerStyle='{StaticResource PrivacyItem}'>
                        <ComboBoxItem Content='QQ 邮箱'/>
                        <ComboBoxItem Content='163 邮箱'/>
                        <ComboBoxItem Content='126 邮箱'/>
                        <ComboBoxItem Content='Gmail'/>
                        <ComboBoxItem Content='Outlook'/>
                        <ComboBoxItem Content='自定义'/>
                      </ComboBox>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='服务器地址'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='自定义服务时填写 IMAP 服务器；SSL 加密，端口 993'/>
                      </StackPanel>
                      <TextBox x:Name='txtEmailServer' Grid.Row='0' Grid.Column='1' Style='{StaticResource Input}' Width='{DynamicResource SettingsInputWidth}' HorizontalAlignment='Right' AutomationProperties.Name='IMAP 服务器地址'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='邮箱账号'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='完整邮箱地址'/>
                      </StackPanel>
                      <TextBox x:Name='txtEmailAccount' Grid.Row='0' Grid.Column='1' Style='{StaticResource Input}' Width='{DynamicResource SettingsInputWidth}' HorizontalAlignment='Right'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='授权码 / 应用密码'/>
                        <TextBlock x:Name='emailAuthHint' Style='{StaticResource SettingsCardDescription}'/>
                      </StackPanel>
                      <StackPanel x:Name='emailAuthHost' Grid.Row='0' Grid.Column='1' HorizontalAlignment='Right' VerticalAlignment='Center'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='测试信息'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='模拟一封验证码邮件，验证记录、复制与通知'/>
                      </StackPanel>
                      <Button x:Name='btnTestEmail' Grid.Row='0' Grid.Column='1' Style='{StaticResource SecondaryBtn}' Content='模拟收到邮件' HorizontalAlignment='Right' VerticalAlignment='Center'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='连接检查'/>
                        <TextBlock x:Name='lblEmailTestResult' Style='{StaticResource SettingsCardDescription}'/>
                      </StackPanel>
                      <StackPanel Grid.Row='0' Grid.Column='1' Orientation='Horizontal' HorizontalAlignment='Right' VerticalAlignment='Center'>
                        <Button x:Name='btnEmailTest' Style='{StaticResource SecondaryBtn}' Content='测试邮箱连接'/>
                        <Button x:Name='btnEmailSave' Style='{StaticResource PrimaryBtn}' Content='保存连接' Margin='8,0,0,0'/>
                      </StackPanel>
                    </Grid>
                  </Border>

                  <Button x:Name='btnEmailAuthHelp' Style='{StaticResource SettingsCardLink}' Content='打开 Google 应用密码设置' Margin='0,0,0,4' Visibility='Collapsed'/>
                  <Button x:Name='btnEmailGuide' Style='{StaticResource SettingsCardLink}' Content='Gmail 设置教程' Visibility='Collapsed'/>
                </StackPanel>
              </Border>

              <!-- 分组：邮件接收规则 -->
              <Border x:Name='cardEmailFilters' Style='{StaticResource SettingsGroup}'>
                <StackPanel>
                  <TextBlock Style='{StaticResource SettingsGroupTitle}' Text='接收规则'/>
                  <TextBlock Style='{StaticResource SettingsGroupDescription}' Text='匹配任一关键词；留空不接收。'/>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCardStacked'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='主题关键词'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='邮箱主题包含任一关键词才接收；点 × 移除。'/>
                        <WrapPanel x:Name='emailKeywordTags' Margin='0,8,0,0'/>
                      </StackPanel>
                      <Grid Tag='FieldActions' Grid.Row='1' Grid.Column='0' HorizontalAlignment='Right'>
                        <Grid.ColumnDefinitions><ColumnDefinition Width='Auto'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
                        <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                        <TextBox x:Name='txtEmailKeywordAdd' Style='{StaticResource Input}' Width='160' Visibility='Collapsed' ToolTip='输入关键词，按回车添加；支持粘贴多行'/>
                        <WrapPanel Grid.Column='1'>
                          <Button x:Name='btnEmailKeywordAdd' Style='{StaticResource SecondaryBtn}' Content='添加'/>
                          <Button x:Name='btnEmailKeywordDefault' Style='{StaticResource SecondaryBtn}' Content='恢复默认' Margin='8,0,0,0'/>
                        </WrapPanel>
                      </Grid>
                      <StackPanel Grid.Row='2' Grid.Column='0' Margin='0,6,0,0'>
                        <Expander Header='批量编辑（每行一个关键词）' FontSize='12.5'>
                          <TextBox x:Name='txtEmailKeywords' Style='{StaticResource Input}' Margin='0,6,0,0'
                                   Height='Auto' MinHeight='32' MaxHeight='96' Padding='6,3,7,3'
                                   AcceptsReturn='True' TextWrapping='Wrap' VerticalScrollBarVisibility='Auto'/>
                        </Expander>
                        <Expander Header='测试主题匹配' FontSize='12.5' Margin='0,6,0,0'>
                          <StackPanel>
                            <TextBox x:Name='txtEmailSubjectPreview' Style='{StaticResource Input}' Margin='0,6,0,0' ToolTip='输入示例邮件主题，只在本机预览规则'/>
                            <TextBlock x:Name='lblEmailPreviewResult' Style='{StaticResource Hint}' Margin='0,5,0,0' Text='输入主题查看是否会被接收'/>
                          </StackPanel>
                        </Expander>
                      </StackPanel>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCardStacked'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='发件人白名单'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='每行一个邮箱或域名；留空不限'/>
                      </StackPanel>
                      <TextBox x:Name='txtEmailSenders' Grid.Row='1' Grid.Column='0' Style='{StaticResource Input}'
                               Height='Auto' MinHeight='32' MaxHeight='96' Padding='6,3,7,3'
                               AcceptsReturn='True' TextWrapping='Wrap' VerticalScrollBarVisibility='Auto'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}' Tag='SettingsToggle'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='到达提示'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='收到验证码邮件后弹出桌面通知'/>
                      </StackPanel>
                      <CheckBox x:Name='chkEmailNotify' Grid.Row='0' Grid.Column='1' HorizontalAlignment='Right' VerticalAlignment='Center' AutomationProperties.Name='到达提示'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}' Tag='SettingsToggle'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='自动复制'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='识别到验证码后直接写入剪贴板'/>
                      </StackPanel>
                      <CheckBox x:Name='chkEmailAutoCopy' Grid.Row='0' Grid.Column='1' HorizontalAlignment='Right' VerticalAlignment='Center' AutomationProperties.Name='自动复制'/>
                    </Grid>
                  </Border>
                </StackPanel>
              </Border>

              <!-- 分组：邮箱高级设置 -->
              <Border x:Name='cardQqPopup' Style='{StaticResource SettingsGroup}'>
                <StackPanel x:Name='emailAdvanced'>
                  <TextBlock Style='{StaticResource SettingsGroupTitle}' Text='高级设置'/>
                  <TextBlock Style='{StaticResource SettingsGroupDescription}' Text='默认只存发件人与验证码，记录加密保存。'/>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='检查间隔'/>
                        <TextBlock x:Name='emailPollHint' Style='{StaticResource SettingsCardDescription}'/>
                      </StackPanel>
                      <Border Grid.Row='0' Grid.Column='1' Style='{StaticResource InputAddon}' Width='92' HorizontalAlignment='Right'>
                        <Grid>
                          <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                          <TextBox x:Name='txtEmailPoll' Grid.Column='0' Style='{StaticResource InnerInput}'/>
                          <TextBlock Grid.Column='1' Style='{StaticResource InputSuffix}' Text='秒'/>
                        </Grid>
                      </Border>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}' Tag='SettingsToggle'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='同时检查垃圾 / 广告文件夹'/>
                      </StackPanel>
                      <CheckBox x:Name='chkEmailJunk' Grid.Row='0' Grid.Column='1' HorizontalAlignment='Right' VerticalAlignment='Center' AutomationProperties.Name='同时检查垃圾 / 广告文件夹'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}' Tag='SettingsToggle'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='在记录中保存邮件正文'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='正文最多保存 20000 字符；加密记录仅限当前 Windows 账户读取'/>
                      </StackPanel>
                      <CheckBox x:Name='chkEmailSaveBody' Grid.Row='0' Grid.Column='1' HorizontalAlignment='Right' VerticalAlignment='Center' AutomationProperties.Name='在记录中保存邮件正文'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}' Tag='SettingsToggle'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='QQ 弹窗联动'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='仅用 QQ 提醒标题触发邮箱检查，不读取聊天内容'/>
                        <TextBlock x:Name='lblQqStatus' Style='{StaticResource SettingsCardDescription}'/>
                      </StackPanel>
                      <CheckBox x:Name='chkQqPopup' Grid.Row='0' Grid.Column='1' HorizontalAlignment='Right' VerticalAlignment='Center'
                                AutomationProperties.Name='QQ 弹窗联动' ToolTip='仅用 QQ 提醒标题触发邮箱检查，不读取聊天内容。' ToolTipService.ShowOnDisabled='True'/>
                    </Grid>
                  </Border>
                </StackPanel>
              </Border>

              <!-- 分组：通知隐私 -->
              <Border x:Name='cardNotify' Style='{StaticResource SettingsGroup}' Visibility='Collapsed'>
                <StackPanel>
                  <TextBlock Style='{StaticResource SettingsGroupTitle}' Text='通知隐私'/>
                  <TextBlock Style='{StaticResource SettingsGroupDescription}' Text='两种通道分别设置，默认只提示收到；不影响剪贴板与记录原文。'/>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='短信通知内容'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='短信桌面通知里显示到什么程度'/>
                      </StackPanel>
                      <ComboBox x:Name='cmbPrivacy' Grid.Row='0' Grid.Column='1' Height='32' FontSize='14' Width='{DynamicResource SettingsInputWidth}' HorizontalAlignment='Right' VerticalAlignment='Center'
                                Style='{StaticResource PrivacyCombo}' ItemContainerStyle='{StaticResource PrivacyItem}'>
                        <ComboBoxItem Content='只提示收到'/>
                        <ComboBoxItem Content='验证码打码'/>
                        <ComboBoxItem Content='完整显示'/>
                      </ComboBox>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='邮件通知内容'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='邮件桌面通知里显示到什么程度'/>
                      </StackPanel>
                      <ComboBox x:Name='cmbEmailPrivacy' Grid.Row='0' Grid.Column='1' Height='32' FontSize='14' Width='{DynamicResource SettingsInputWidth}' HorizontalAlignment='Right' VerticalAlignment='Center'
                                Style='{StaticResource PrivacyCombo}' ItemContainerStyle='{StaticResource PrivacyItem}'>
                        <ComboBoxItem Content='只提示收到'/>
                        <ComboBoxItem Content='验证码打码'/>
                        <ComboBoxItem Content='完整显示'/>
                      </ComboBox>
                    </Grid>
                  </Border>
                </StackPanel>
              </Border>

              <!-- 分组：程序密码锁 -->
              <Border x:Name='cardSecurity' Style='{StaticResource SettingsGroup}'>
                <StackPanel>
                  <TextBlock Style='{StaticResource SettingsGroupTitle}' Text='密码锁'/>

                  <Border Style='{StaticResource SettingsCard}' Tag='SettingsToggle'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='启用自动锁定'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='启动、重开窗口、最小化时需解锁'/>
                      </StackPanel>
                      <CheckBox x:Name='chkAutoLock' Grid.Row='0' Grid.Column='1' HorizontalAlignment='Right' VerticalAlignment='Center'
                                AutomationProperties.Name='启用自动锁定'/>
                    </Grid>
                  </Border>

                  <Border Style='{StaticResource SettingsCard}'>
                    <Grid Tag='SettingsCard'>
                      <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>
                      <StackPanel Grid.Row='0' Grid.Column='0' Margin='0,0,16,0' VerticalAlignment='Center'>
                        <TextBlock Style='{StaticResource SettingsCardHeader}' Text='密码锁保护'/>
                        <TextBlock Style='{StaticResource SettingsCardDescription}' Text='密码锁保护界面；历史由当前 Windows 用户加密，与密码锁独立，配置和日志仍需妥善保护。自动锁定默认关闭，也可手动立即锁定。'/>
                      </StackPanel>
                      <StackPanel Grid.Row='0' Grid.Column='1' Orientation='Horizontal' HorizontalAlignment='Right' VerticalAlignment='Center'>
                        <Button x:Name='btnSecurity' Style='{StaticResource SecondaryBtn}' Content='设置密码锁'/>
                        <Button x:Name='btnDisableLock' Style='{StaticResource SecondaryBtn}' Content='关闭密码锁' Margin='8,0,0,0'/>
                        <Button x:Name='btnLock' Style='{StaticResource SecondaryBtn}' Content='立即锁定' Margin='8,0,0,0'/>
                      </StackPanel>
                    </Grid>
                  </Border>
                </StackPanel>
              </Border>

            </StackPanel>
          </ScrollViewer>
        </Grid>";
    }
}
