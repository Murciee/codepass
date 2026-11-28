// MainWindow 的样式与画刷资源（从原 MainWindow.Xaml.cs 拆分）。

namespace Codepass
{
    sealed partial class MainWindow
    {
        const string UiStylesXaml = @"
<Grid xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
      xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
      xmlns:local='clr-namespace:Codepass;assembly=codepass'
      xmlns:sys='clr-namespace:System;assembly=mscorlib'
      Background='#F3F3F3'>
  <Grid.Resources>
    <sys:Double x:Key='SettingsInputWidth'>180</sys:Double>
    <sys:Double x:Key='SettingsGroupInputWidth'>284</sys:Double>

    <!-- Fluent 2 elevation borders (Light). -->
    <LinearGradientBrush x:Key='ControlElevationBorder' MappingMode='Absolute' StartPoint='0,0' EndPoint='0,3'>
      <LinearGradientBrush.RelativeTransform>
        <ScaleTransform ScaleY='-1' CenterY='0.5'/>
      </LinearGradientBrush.RelativeTransform>
      <GradientStop Offset='0.33' Color='#29000000'/>
      <GradientStop Offset='1.0' Color='#0F000000'/>
    </LinearGradientBrush>

    <LinearGradientBrush x:Key='AccentElevationBorder' MappingMode='Absolute' StartPoint='0,0' EndPoint='0,3'>
      <LinearGradientBrush.RelativeTransform>
        <ScaleTransform ScaleY='-1' CenterY='0.5'/>
      </LinearGradientBrush.RelativeTransform>
      <GradientStop Offset='0.33' Color='#66000000'/>
      <GradientStop Offset='1.0' Color='#14FFFFFF'/>
    </LinearGradientBrush>

    <LinearGradientBrush x:Key='TextControlElevationBorder' MappingMode='Absolute' StartPoint='0,0' EndPoint='0,2'>
      <LinearGradientBrush.RelativeTransform>
        <ScaleTransform ScaleY='-1' CenterY='0.5'/>
      </LinearGradientBrush.RelativeTransform>
      <GradientStop Offset='0.5' Color='#72000000'/>
      <GradientStop Offset='1.0' Color='#0F000000'/>
    </LinearGradientBrush>

    <LinearGradientBrush x:Key='CircleElevationBorder' MappingMode='RelativeToBoundingBox'
                         StartPoint='0,0' EndPoint='0,1'>
      <GradientStop Offset='0.5' Color='#0F000000'/>
      <GradientStop Offset='0.7' Color='#29000000'/>
    </LinearGradientBrush>

    <SolidColorBrush x:Key='TextPrimary' Color='#E4000000'/>
    <SolidColorBrush x:Key='TextSecondary' Color='#9E000000'/>
    <SolidColorBrush x:Key='TextTertiary' Color='#72000000'/>
    <SolidColorBrush x:Key='CardFill' Color='#B3FFFFFF'/>
    <SolidColorBrush x:Key='StrokeDefault' Color='#0F000000'/>
    <SolidColorBrush x:Key='ControlFill' Color='#B3FFFFFF'/>
    <SolidColorBrush x:Key='SubtleHover' Color='#09000000'/>
    <SolidColorBrush x:Key='AccentFill' Color='#0078D4'/>

    <!-- WinUI focus rect: 2px FocusStrokeColorOuter (#E4000000), no glow. -->
    <Style x:Key='KeyboardFocus' TargetType='Control'>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='Control'>
            <Border BorderBrush='#E4000000' BorderThickness='2' CornerRadius='6' Margin='-3'/>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style TargetType='CheckBox'>
      <Setter Property='Cursor' Value='Hand'/>
      <Setter Property='Foreground' Value='#E4000000'/>
      <Setter Property='FocusVisualStyle' Value='{StaticResource KeyboardFocus}'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='CheckBox'>
            <Grid>
              <Grid.ColumnDefinitions>
                <ColumnDefinition Width='*'/>
                <ColumnDefinition Width='Auto'/>
              </Grid.ColumnDefinitions>
              <ContentPresenter Grid.Column='0' VerticalAlignment='Center'/>
              <Grid Grid.Column='1' Width='40' Height='20' VerticalAlignment='Center' Margin='10,0,0,0'>
                <Rectangle x:Name='TrackOff' Width='40' Height='20' RadiusX='10' RadiusY='10'
                           Fill='#06000000' Stroke='#72000000' StrokeThickness='1'/>
                <Rectangle x:Name='TrackOn' Width='40' Height='20' RadiusX='10' RadiusY='10'
                           Fill='#0078D4' Opacity='0'/>
                <Grid x:Name='KnobHost' Width='20' Height='20' HorizontalAlignment='Left'>
                  <Grid.RenderTransform>
                    <TranslateTransform x:Name='KnobShift' X='0'/>
                  </Grid.RenderTransform>
                  <Ellipse x:Name='Knob' Width='12' Height='12' Fill='#9E000000'
                           Stroke='{StaticResource CircleElevationBorder}' StrokeThickness='1'
                           HorizontalAlignment='Center' VerticalAlignment='Center'
                           RenderTransformOrigin='0.5,0.5'>
                    <Ellipse.RenderTransform>
                      <ScaleTransform x:Name='KnobScale' ScaleX='1' ScaleY='1'/>
                    </Ellipse.RenderTransform>
                    <Ellipse.Effect>
                      <DropShadowEffect BlurRadius='3' ShadowDepth='1' Direction='270'
                                        Opacity='0.25' Color='#000000'/>
                    </Ellipse.Effect>
                  </Ellipse>
                </Grid>
              </Grid>
            </Grid>
            <ControlTemplate.Triggers>
              <Trigger Property='IsMouseOver' Value='True'>
                <Setter TargetName='TrackOff' Property='Fill' Value='#0F000000'/>
                <Setter TargetName='TrackOn' Property='Fill' Value='#1984D7'/>
                <Trigger.EnterActions>
                  <BeginStoryboard>
                    <Storyboard>
                      <DoubleAnimationUsingKeyFrames Storyboard.TargetName='KnobScale'
                                                     Storyboard.TargetProperty='ScaleX'>
                        <DiscreteDoubleKeyFrame KeyTime='0' Value='1'/>
                        <SplineDoubleKeyFrame KeyTime='0:0:0.083' KeySpline='0,0,0,1' Value='1.1667'/>
                      </DoubleAnimationUsingKeyFrames>
                      <DoubleAnimationUsingKeyFrames Storyboard.TargetName='KnobScale'
                                                     Storyboard.TargetProperty='ScaleY'>
                        <DiscreteDoubleKeyFrame KeyTime='0' Value='1'/>
                        <SplineDoubleKeyFrame KeyTime='0:0:0.083' KeySpline='0,0,0,1' Value='1.1667'/>
                      </DoubleAnimationUsingKeyFrames>
                    </Storyboard>
                  </BeginStoryboard>
                </Trigger.EnterActions>
                <Trigger.ExitActions>
                  <BeginStoryboard>
                    <Storyboard>
                      <DoubleAnimationUsingKeyFrames Storyboard.TargetName='KnobScale'
                                                     Storyboard.TargetProperty='ScaleX'>
                        <SplineDoubleKeyFrame KeyTime='0:0:0.083' KeySpline='0,0,0,1' Value='1'/>
                      </DoubleAnimationUsingKeyFrames>
                      <DoubleAnimationUsingKeyFrames Storyboard.TargetName='KnobScale'
                                                     Storyboard.TargetProperty='ScaleY'>
                        <SplineDoubleKeyFrame KeyTime='0:0:0.083' KeySpline='0,0,0,1' Value='1'/>
                      </DoubleAnimationUsingKeyFrames>
                    </Storyboard>
                  </BeginStoryboard>
                </Trigger.ExitActions>
              </Trigger>
              <Trigger Property='IsPressed' Value='True'>
                <Setter TargetName='TrackOff' Property='Fill' Value='#18000000'/>
                <Setter TargetName='TrackOn' Property='Fill' Value='#3090DA'/>
                <Trigger.EnterActions>
                  <BeginStoryboard>
                    <Storyboard>
                      <DoubleAnimationUsingKeyFrames Storyboard.TargetName='KnobScale'
                                                     Storyboard.TargetProperty='ScaleX'>
                        <DiscreteDoubleKeyFrame KeyTime='0' Value='1.1667'/>
                        <SplineDoubleKeyFrame KeyTime='0:0:0.083' KeySpline='0,0,0,1' Value='1.4167'/>
                      </DoubleAnimationUsingKeyFrames>
                      <DoubleAnimationUsingKeyFrames Storyboard.TargetName='KnobScale'
                                                     Storyboard.TargetProperty='ScaleY'>
                        <DiscreteDoubleKeyFrame KeyTime='0' Value='1.1667'/>
                        <SplineDoubleKeyFrame KeyTime='0:0:0.083' KeySpline='0,0,0,1' Value='1.4167'/>
                      </DoubleAnimationUsingKeyFrames>
                    </Storyboard>
                  </BeginStoryboard>
                </Trigger.EnterActions>
                <Trigger.ExitActions>
                  <BeginStoryboard>
                    <Storyboard>
                      <DoubleAnimationUsingKeyFrames Storyboard.TargetName='KnobScale'
                                                     Storyboard.TargetProperty='ScaleX'>
                        <SplineDoubleKeyFrame KeyTime='0:0:0.083' KeySpline='0,0,0,1' Value='1.1667'/>
                      </DoubleAnimationUsingKeyFrames>
                      <DoubleAnimationUsingKeyFrames Storyboard.TargetName='KnobScale'
                                                     Storyboard.TargetProperty='ScaleY'>
                        <SplineDoubleKeyFrame KeyTime='0:0:0.083' KeySpline='0,0,0,1' Value='1.1667'/>
                      </DoubleAnimationUsingKeyFrames>
                    </Storyboard>
                  </BeginStoryboard>
                </Trigger.ExitActions>
              </Trigger>
              <Trigger Property='IsChecked' Value='True'>
                <Setter TargetName='TrackOn' Property='Opacity' Value='1'/>
                <Setter TargetName='Knob' Property='Fill' Value='#FFFFFF'/>
              </Trigger>
              <Trigger Property='IsEnabled' Value='False'>
                <Setter TargetName='TrackOff' Property='Fill' Value='#00FFFFFF'/>
                <Setter TargetName='Knob' Property='Fill' Value='#5C000000'/>
                <Setter Property='Opacity' Value='0.6'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style TargetType='ScrollViewer'>
      <Setter Property='PanningMode' Value='VerticalOnly'/>
      <Setter Property='HorizontalScrollBarVisibility' Value='Disabled'/>
    </Style>

    <Style TargetType='Expander'>
      <Setter Property='Foreground' Value='#6B7280'/>
      <Setter Property='Background' Value='Transparent'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='Expander'>
            <StackPanel>
              <ToggleButton x:Name='ExpanderBtn' Cursor='Hand' FocusVisualStyle='{StaticResource KeyboardFocus}'
                            IsChecked='{Binding IsExpanded, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}'>
                <ToggleButton.Template>
                  <ControlTemplate TargetType='ToggleButton'>
                    <Border x:Name='Bd' Background='Transparent' CornerRadius='4' Padding='2,4'>
                      <StackPanel Orientation='Horizontal'>
                        <TextBlock x:Name='Chevron' Text='&#xE70D;' FontFamily='Segoe Fluent Icons, Segoe MDL2 Assets'
                                   FontSize='11' Foreground='#6B7280' VerticalAlignment='Center' Margin='0,0,6,0'/>
                        <ContentPresenter ContentSource='Content' VerticalAlignment='Center'/>
                      </StackPanel>
                    </Border>
                    <ControlTemplate.Triggers>
                      <Trigger Property='IsMouseOver' Value='True'>
                        <Setter TargetName='Bd' Property='Background' Value='#09000000'/>
                      </Trigger>
                      <Trigger Property='IsChecked' Value='True'>
                        <Setter TargetName='Chevron' Property='Text' Value='&#xE70E;'/>
                      </Trigger>
                    </ControlTemplate.Triggers>
                  </ControlTemplate>
                </ToggleButton.Template>
                <ContentPresenter ContentSource='Header'/>
              </ToggleButton>
              <ContentPresenter x:Name='ExpandSite' Visibility='Collapsed' ContentSource='Content'/>
            </StackPanel>
            <ControlTemplate.Triggers>
              <Trigger Property='IsExpanded' Value='True'>
                <Setter TargetName='ExpandSite' Property='Visibility' Value='Visible'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='Card' TargetType='Border'>
      <Setter Property='Background' Value='#B3FFFFFF'/>
      <Setter Property='BorderBrush' Value='#0F000000'/>
      <Setter Property='BorderThickness' Value='1'/>
      <Setter Property='CornerRadius' Value='8'/>
      <Setter Property='Padding' Value='20,18,20,14'/>
      <Setter Property='Margin' Value='0,0,0,14'/>
    </Style>

    <Style x:Key='SettingsCard' TargetType='Border'>
      <Setter Property='Background' Value='#B3FFFFFF'/>
      <Setter Property='BorderBrush' Value='#0F000000'/>
      <Setter Property='BorderThickness' Value='1'/>
      <Setter Property='CornerRadius' Value='4'/>
      <Setter Property='Padding' Value='20,16,20,16'/>
      <Setter Property='Margin' Value='0,0,0,4'/>
      <Setter Property='MinHeight' Value='64'/>
      <Style.Triggers>
        <Trigger Property='IsMouseOver' Value='True'>
          <Setter Property='Background' Value='#E6FFFFFF'/>
          <Setter Property='BorderBrush' Value='#1F000000'/>
        </Trigger>
      </Style.Triggers>
    </Style>

    <Style x:Key='SettingsCardHeader' TargetType='TextBlock'>
      <Setter Property='FontSize' Value='14'/>
      <Setter Property='Foreground' Value='#E4000000'/>
      <Setter Property='TextWrapping' Value='Wrap'/>
      <Setter Property='VerticalAlignment' Value='Center'/>
    </Style>

    <Style x:Key='SettingsCardDescription' TargetType='TextBlock'>
      <Setter Property='FontSize' Value='12'/>
      <Setter Property='Foreground' Value='#6B7280'/>
      <Setter Property='TextWrapping' Value='Wrap'/>
      <Setter Property='Margin' Value='0,3,0,0'/>
      <Style.Triggers>
        <Trigger Property='Text' Value=''>
          <Setter Property='Visibility' Value='Collapsed'/>
          <Setter Property='Margin' Value='0'/>
        </Trigger>
      </Style.Triggers>
    </Style>

    <Style x:Key='InputAddon' TargetType='Border'>
      <Setter Property='Background' Value='#B3FFFFFF'/>
      <Setter Property='BorderBrush' Value='{StaticResource TextControlElevationBorder}'/>
      <Setter Property='BorderThickness' Value='1'/>
      <Setter Property='CornerRadius' Value='4'/>
      <Setter Property='Height' Value='32'/>
      <Style.Triggers>
        <Trigger Property='IsMouseOver' Value='True'>
          <Setter Property='Background' Value='#80F9F9F9'/>
        </Trigger>
        <Trigger Property='IsKeyboardFocusWithin' Value='True'>
          <Setter Property='Background' Value='#FFFFFF'/>
          <Setter Property='BorderBrush' Value='#0078D4'/>
        </Trigger>
      </Style.Triggers>
    </Style>

    <Style x:Key='InnerInput' TargetType='TextBox'>
      <Setter Property='Background' Value='Transparent'/>
      <Setter Property='BorderThickness' Value='0'/>
      <Setter Property='Padding' Value='7,0,6,0'/>
      <Setter Property='FontSize' Value='14'/>
      <Setter Property='Foreground' Value='#E4000000'/>
      <Setter Property='CaretBrush' Value='#E4000000'/>
      <Setter Property='VerticalContentAlignment' Value='Center'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='TextBox'>
            <Grid>
              <Border x:Name='Bd' Background='Transparent' BorderThickness='0'/>
              <Border x:Name='Underline' Height='2' VerticalAlignment='Bottom' Margin='1,0,1,0'
                      Background='#00000000' CornerRadius='0,0,3,3' RenderTransformOrigin='0,0.5'>
                <Border.RenderTransform>
                  <ScaleTransform x:Name='UnderlineScale' ScaleX='0'/>
                </Border.RenderTransform>
              </Border>
              <ScrollViewer x:Name='PART_ContentHost' Focusable='False' Margin='{TemplateBinding Padding}'
                            VerticalScrollBarVisibility='{TemplateBinding VerticalScrollBarVisibility}'
                            HorizontalScrollBarVisibility='{TemplateBinding HorizontalScrollBarVisibility}'
                            VerticalAlignment='Stretch'/>
            </Grid>
            <ControlTemplate.Triggers>
              <Trigger Property='IsEnabled' Value='False'>
                <Setter Property='Foreground' Value='#5C000000'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='InnerPassword' TargetType='PasswordBox'>
      <Setter Property='Background' Value='Transparent'/>
      <Setter Property='BorderThickness' Value='0'/>
      <Setter Property='Padding' Value='7,0,6,0'/>
      <Setter Property='FontSize' Value='14'/>
      <Setter Property='Foreground' Value='#E4000000'/>
      <Setter Property='CaretBrush' Value='#E4000000'/>
      <Setter Property='VerticalContentAlignment' Value='Center'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='PasswordBox'>
            <Grid>
              <Border x:Name='Bd' Background='Transparent' BorderThickness='0'/>
              <ScrollViewer x:Name='PART_ContentHost' Focusable='False' Margin='{TemplateBinding Padding}'
                            VerticalAlignment='Center'/>
            </Grid>
            <ControlTemplate.Triggers>
              <Trigger Property='IsEnabled' Value='False'>
                <Setter Property='Foreground' Value='#5C000000'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='InputSuffix' TargetType='TextBlock'>
      <Setter Property='FontSize' Value='12.5'/>
      <Setter Property='Foreground' Value='#6B7280'/>
      <Setter Property='VerticalAlignment' Value='Center'/>
      <Setter Property='Margin' Value='4,0,9,0'/>
      <Setter Property='IsHitTestVisible' Value='False'/>
    </Style>

    <Style x:Key='InlineIconBtn' TargetType='Button'>
      <Setter Property='FontFamily' Value='Segoe Fluent Icons, Segoe MDL2 Assets'/>
      <Setter Property='FontSize' Value='14'/>
      <Setter Property='Foreground' Value='#6B7280'/>
      <Setter Property='Cursor' Value='Hand'/>
      <Setter Property='Width' Value='30'/>
      <Setter Property='FocusVisualStyle' Value='{StaticResource KeyboardFocus}'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='Button'>
            <Border x:Name='Bd' Background='Transparent' CornerRadius='3' Margin='2'>
              <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property='IsMouseOver' Value='True'>
                <Setter TargetName='Bd' Property='Background' Value='#14000000'/>
                <Setter Property='Foreground' Value='#E4000000'/>
              </Trigger>
              <Trigger Property='IsPressed' Value='True'>
                <Setter TargetName='Bd' Property='Background' Value='#24000000'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='SettingsGroup' TargetType='Border'>
      <Setter Property='Background' Value='Transparent'/>
      <Setter Property='BorderThickness' Value='0'/>
      <Setter Property='Padding' Value='0'/>
      <Setter Property='Margin' Value='0,0,0,18'/>
    </Style>

    <Style x:Key='SettingsGroupTitle' TargetType='TextBlock'>
      <Setter Property='FontSize' Value='14'/>
      <Setter Property='FontWeight' Value='SemiBold'/>
      <Setter Property='Foreground' Value='#E4000000'/>
      <Setter Property='Margin' Value='20,0,0,8'/>
    </Style>

    <Style x:Key='SettingsGroupDescription' BasedOn='{StaticResource SettingsCardDescription}' TargetType='TextBlock'>
      <Setter Property='Margin' Value='20,0,0,10'/>
    </Style>

    <Style x:Key='SettingsCardLink' TargetType='Button'>
      <Setter Property='Cursor' Value='Hand'/>
      <Setter Property='FocusVisualStyle' Value='{StaticResource KeyboardFocus}'/>
      <Setter Property='HorizontalContentAlignment' Value='Stretch'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='Button'>
            <Grid>
              <Border x:Name='Fill' Background='#B3FFFFFF' BorderBrush='#0F000000' BorderThickness='1' CornerRadius='4'/>
              <ContentPresenter Margin='16,14,34,14' VerticalAlignment='Center' HorizontalAlignment='Stretch'/>
              <TextBlock x:Name='Chevron' Text='&#xE76C;' FontFamily='Segoe Fluent Icons, Segoe MDL2 Assets' FontSize='12'
                         Foreground='#9E000000' HorizontalAlignment='Right' VerticalAlignment='Center' Margin='0,0,14,0'/>
            </Grid>
            <ControlTemplate.Triggers>
              <Trigger Property='IsMouseOver' Value='True'>
                <Setter TargetName='Fill' Property='Background' Value='#E6FFFFFF'/>
                <Setter TargetName='Fill' Property='BorderBrush' Value='#1F000000'/>
              </Trigger>
              <Trigger Property='IsPressed' Value='True'>
                <Setter TargetName='Fill' Property='Background' Value='#CCF9F9F9'/>
                <Setter TargetName='Chevron' Property='Foreground' Value='#E4000000'/>
              </Trigger>
              <Trigger Property='IsEnabled' Value='False'>
                <Setter TargetName='Fill' Property='Background' Value='#4DF9F9F9'/>
                <Setter TargetName='Chevron' Property='Visibility' Value='Collapsed'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='FieldLinkBtn' TargetType='Button'>
      <Setter Property='Foreground' Value='#0078D4'/>
      <Setter Property='FontSize' Value='12'/>
      <Setter Property='Cursor' Value='Hand'/>
      <Setter Property='Padding' Value='0'/>
      <Setter Property='FocusVisualStyle' Value='{StaticResource KeyboardFocus}'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='Button'>
            <Border x:Name='Bd' Background='Transparent' Padding='1,0,1,0'>
              <StackPanel Orientation='Horizontal'>
                <TextBlock Text='&#xE71B;' FontFamily='Segoe Fluent Icons, Segoe MDL2 Assets' FontSize='12'
                           VerticalAlignment='Center' Margin='0,0,4,0'/>
                <ContentPresenter VerticalAlignment='Center'/>
              </StackPanel>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property='IsMouseOver' Value='True'>
                <Setter Property='Foreground' Value='#005A9E'/>
              </Trigger>
              <Trigger Property='IsPressed' Value='True'>
                <Setter Property='Foreground' Value='#003D69'/>
              </Trigger>
              <Trigger Property='IsEnabled' Value='False'>
                <Setter Property='Foreground' Value='#5C000000'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='RecordCard' BasedOn='{StaticResource Card}' TargetType='Border'>
      <Setter Property='Padding' Value='18,18,18,12'/>
      <Setter Property='Margin' Value='22,18,22,14'/>
    </Style>

    <Style x:Key='CardTitle' TargetType='TextBlock'>
      <Setter Property='FontSize' Value='14'/>
      <Setter Property='FontWeight' Value='SemiBold'/>
      <Setter Property='Foreground' Value='#E4000000'/>
      <Setter Property='Margin' Value='0,0,0,10'/>
    </Style>

    <Style x:Key='Input' TargetType='TextBox'>
      <Setter Property='Height' Value='32'/>
      <Setter Property='Padding' Value='6,0,7,0'/>
      <Setter Property='FontSize' Value='14'/>
      <Setter Property='Foreground' Value='#E4000000'/>
      <Setter Property='CaretBrush' Value='#E4000000'/>
      <Setter Property='VerticalContentAlignment' Value='Center'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='TextBox'>
            <Grid>
              <Border x:Name='Bd' Background='#B3FFFFFF' BorderBrush='{StaticResource TextControlElevationBorder}'
                      BorderThickness='1' CornerRadius='4'/>
              <Border x:Name='Underline' Height='2' VerticalAlignment='Bottom' Margin='1,0,1,0'
                      Background='#0078D4' CornerRadius='0,0,3,3' RenderTransformOrigin='0,0.5'>
                <Border.RenderTransform>
                  <ScaleTransform x:Name='UnderlineScale' ScaleX='0'/>
                </Border.RenderTransform>
              </Border>
              <ScrollViewer x:Name='PART_ContentHost' Focusable='False' Margin='{TemplateBinding Padding}'
                            VerticalScrollBarVisibility='{TemplateBinding VerticalScrollBarVisibility}'
                            HorizontalScrollBarVisibility='{TemplateBinding HorizontalScrollBarVisibility}'
                            VerticalAlignment='Stretch'/>
            </Grid>
            <ControlTemplate.Triggers>
              <Trigger Property='IsMouseOver' Value='True'>
                <Setter TargetName='Bd' Property='Background' Value='#80F9F9F9'/>
              </Trigger>
              <Trigger Property='IsKeyboardFocusWithin' Value='True'>
                <Setter TargetName='Bd' Property='Background' Value='#FFFFFF'/>
                <Trigger.EnterActions>
                  <BeginStoryboard>
                    <Storyboard>
                      <DoubleAnimationUsingKeyFrames Storyboard.TargetName='UnderlineScale'
                                                     Storyboard.TargetProperty='ScaleX'>
                        <DiscreteDoubleKeyFrame KeyTime='0' Value='0'/>
                        <SplineDoubleKeyFrame KeyTime='0:0:0.167' KeySpline='0,0,0,1' Value='1'/>
                      </DoubleAnimationUsingKeyFrames>
                    </Storyboard>
                  </BeginStoryboard>
                </Trigger.EnterActions>
                <Trigger.ExitActions>
                  <BeginStoryboard>
                    <Storyboard>
                      <DoubleAnimationUsingKeyFrames Storyboard.TargetName='UnderlineScale'
                                                     Storyboard.TargetProperty='ScaleX'>
                        <DiscreteDoubleKeyFrame KeyTime='0' Value='1'/>
                        <SplineDoubleKeyFrame KeyTime='0:0:0.083' KeySpline='0,0,0,1' Value='0'/>
                      </DoubleAnimationUsingKeyFrames>
                    </Storyboard>
                  </BeginStoryboard>
                </Trigger.ExitActions>
              </Trigger>
              <Trigger Property='IsEnabled' Value='False'>
                <Setter TargetName='Bd' Property='Background' Value='#4DF9F9F9'/>
                <Setter Property='Foreground' Value='#5C000000'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='FlyoutMenu' TargetType='ContextMenu'>
      <Setter Property='Foreground' Value='#E4000000'/>
      <Setter Property='OverridesDefaultStyle' Value='True'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='ContextMenu'>
            <Grid>
              <Border Background='#F9F9F9' BorderBrush='#0F000000' BorderThickness='1' CornerRadius='8' MinWidth='160'>
                <Border.Effect>
                  <DropShadowEffect BlurRadius='16' ShadowDepth='2' Direction='270' Opacity='0.18' Color='#000000'/>
                </Border.Effect>
              </Border>
              <Border Background='#F9F9F9' BorderBrush='#0F000000' BorderThickness='1'
                      CornerRadius='8' Padding='4' MinWidth='160'>
                <ItemsPresenter/>
              </Border>
            </Grid>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='FlyoutItem' TargetType='MenuItem'>
      <Setter Property='Padding' Value='11,7'/>
      <Setter Property='FontSize' Value='14'/>
      <Setter Property='Foreground' Value='#E4000000'/>
      <Setter Property='Cursor' Value='Hand'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='MenuItem'>
            <Border x:Name='Bd' Background='Transparent' CornerRadius='4'>
              <ContentPresenter ContentSource='Header' Margin='{TemplateBinding Padding}' VerticalAlignment='Center'/>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property='IsHighlighted' Value='True'>
                <Setter TargetName='Bd' Property='Background' Value='#0F000000'/>
              </Trigger>
              <Trigger Property='IsEnabled' Value='False'>
                <Setter Property='Foreground' Value='#5C000000'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='PrimaryBtn' TargetType='Button'>
      <Setter Property='Height' Value='32'/>
      <Setter Property='FontSize' Value='14'/>
      <Setter Property='Padding' Value='11,5,11,6'/>
      <Setter Property='Foreground' Value='#FFFFFF'/>
      <Setter Property='Cursor' Value='Hand'/>
      <Setter Property='FocusVisualStyle' Value='{StaticResource KeyboardFocus}'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='Button'>
            <Grid>
              <Border x:Name='Fill' Background='#0067C0' CornerRadius='4'/>
              <Border x:Name='Stroke' BorderBrush='{StaticResource AccentElevationBorder}'
                      BorderThickness='1' CornerRadius='4'/>
              <ContentPresenter Margin='{TemplateBinding Padding}' HorizontalAlignment='Center' VerticalAlignment='Center'/>
            </Grid>
            <ControlTemplate.Triggers>
              <Trigger Property='IsMouseOver' Value='True'>
                <Trigger.EnterActions>
                  <BeginStoryboard>
                    <Storyboard>
                      <DoubleAnimationUsingKeyFrames Storyboard.TargetName='Fill'
                                                     Storyboard.TargetProperty='Opacity'>
                        <DiscreteDoubleKeyFrame KeyTime='0' Value='1'/>
                        <SplineDoubleKeyFrame KeyTime='0:0:0.083' KeySpline='0,0,0,1' Value='0.9'/>
                      </DoubleAnimationUsingKeyFrames>
                    </Storyboard>
                  </BeginStoryboard>
                </Trigger.EnterActions>
                <Trigger.ExitActions>
                  <BeginStoryboard>
                    <Storyboard>
                      <DoubleAnimationUsingKeyFrames Storyboard.TargetName='Fill'
                                                     Storyboard.TargetProperty='Opacity'>
                        <SplineDoubleKeyFrame KeyTime='0:0:0.083' KeySpline='0,0,0,1' Value='1'/>
                      </DoubleAnimationUsingKeyFrames>
                    </Storyboard>
                  </BeginStoryboard>
                </Trigger.ExitActions>
              </Trigger>
              <Trigger Property='IsPressed' Value='True'>
                <Setter TargetName='Stroke' Property='BorderBrush' Value='#00FFFFFF'/>
                <Setter Property='Foreground' Value='#B3FFFFFF'/>
                <Trigger.EnterActions>
                  <BeginStoryboard>
                    <Storyboard>
                      <DoubleAnimationUsingKeyFrames Storyboard.TargetName='Fill'
                                                     Storyboard.TargetProperty='Opacity'>
                        <DiscreteDoubleKeyFrame KeyTime='0' Value='1'/>
                        <SplineDoubleKeyFrame KeyTime='0:0:0.083' KeySpline='0,0,0,1' Value='0.8'/>
                      </DoubleAnimationUsingKeyFrames>
                    </Storyboard>
                  </BeginStoryboard>
                </Trigger.EnterActions>
                <Trigger.ExitActions>
                  <BeginStoryboard>
                    <Storyboard>
                      <DoubleAnimationUsingKeyFrames Storyboard.TargetName='Fill'
                                                     Storyboard.TargetProperty='Opacity'>
                        <SplineDoubleKeyFrame KeyTime='0:0:0.083' KeySpline='0,0,0,1' Value='0.9'/>
                      </DoubleAnimationUsingKeyFrames>
                    </Storyboard>
                  </BeginStoryboard>
                </Trigger.ExitActions>
              </Trigger>
              <Trigger Property='IsEnabled' Value='False'>
                <Setter TargetName='Fill' Property='Background' Value='#37000000'/>
                <Setter TargetName='Stroke' Property='BorderBrush' Value='#00FFFFFF'/>
                <Setter Property='Foreground' Value='#87FFFFFF'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='SecondaryBtn' TargetType='Button'>
      <Setter Property='Height' Value='32'/>
      <Setter Property='FontSize' Value='14'/>
      <Setter Property='Padding' Value='11,5,11,6'/>
      <Setter Property='Foreground' Value='#E4000000'/>
      <Setter Property='Cursor' Value='Hand'/>
      <Setter Property='FocusVisualStyle' Value='{StaticResource KeyboardFocus}'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='Button'>
            <Grid>
              <Border x:Name='Fill' Background='Transparent' CornerRadius='4'/>
              <Border x:Name='Stroke' BorderBrush='#E5E5E5'
                      BorderThickness='1' CornerRadius='4'/>
              <ContentPresenter Margin='{TemplateBinding Padding}' HorizontalAlignment='Center' VerticalAlignment='Center'/>
            </Grid>
            <ControlTemplate.Triggers>
              <Trigger Property='IsMouseOver' Value='True'>
                <Setter TargetName='Fill' Property='Background' Value='#F5F5F5'/>
              </Trigger>
              <Trigger Property='IsPressed' Value='True'>
                <Setter TargetName='Fill' Property='Background' Value='#EBEBEB'/>
                <Setter TargetName='Stroke' Property='BorderBrush' Value='#0F000000'/>
                <Setter Property='Foreground' Value='#9E000000'/>
              </Trigger>
              <Trigger Property='IsEnabled' Value='False'>
                <Setter TargetName='Fill' Property='Background' Value='#4DF9F9F9'/>
                <Setter Property='Foreground' Value='#5C000000'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='PrivacyCombo' TargetType='ComboBox'>
      <Setter Property='Foreground' Value='#E4000000'/>
      <Setter Property='Background' Value='#B3FFFFFF'/>
      <Setter Property='BorderBrush' Value='{StaticResource ControlElevationBorder}'/>
      <Setter Property='BorderThickness' Value='1'/>
      <Setter Property='Padding' Value='7,0,30,0'/>
      <Setter Property='Cursor' Value='Hand'/>
      <Setter Property='FocusVisualStyle' Value='{StaticResource KeyboardFocus}'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='ComboBox'>
            <Grid>
              <ToggleButton x:Name='Toggle' Focusable='False' Background='Transparent' BorderThickness='0'
                            IsChecked='{Binding IsDropDownOpen, RelativeSource={RelativeSource TemplatedParent}, Mode=TwoWay}'
                            ClickMode='Press'>
                <ToggleButton.Template>
                  <ControlTemplate TargetType='ToggleButton'>
                    <ContentPresenter/>
                  </ControlTemplate>
                </ToggleButton.Template>
                <Border x:Name='Box' Background='{TemplateBinding Background}'
                        BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}'
                        CornerRadius='4'>
                  <Grid>
                    <ContentPresenter Margin='{TemplateBinding Padding}' VerticalAlignment='Center'
                                      Content='{TemplateBinding SelectionBoxItem}'
                                      ContentTemplate='{TemplateBinding SelectionBoxItemTemplate}'
                                      ContentStringFormat='{TemplateBinding SelectionBoxItemStringFormat}'/>
                    <TextBlock Text='&#xE70D;' FontFamily='Segoe Fluent Icons, Segoe MDL2 Assets' FontSize='11'
                               Foreground='#9E000000' HorizontalAlignment='Right' VerticalAlignment='Center'
                               Margin='0,0,10,0' IsHitTestVisible='False'/>
                  </Grid>
                </Border>
              </ToggleButton>
              <Popup x:Name='PART_Popup' AllowsTransparency='True' Focusable='False'
                     Placement='Bottom' PlacementTarget='{Binding RelativeSource={RelativeSource TemplatedParent}}'
                     IsOpen='{TemplateBinding IsDropDownOpen}' PopupAnimation='Fade'>
                <Grid>
                  <Border Background='#F9F9F9' BorderBrush='#0F000000' BorderThickness='1' CornerRadius='8'
                          MinWidth='{Binding ActualWidth, RelativeSource={RelativeSource TemplatedParent}}'>
                    <Border.Effect>
                      <DropShadowEffect BlurRadius='16' ShadowDepth='2' Direction='270' Opacity='0.18' Color='#000000'/>
                    </Border.Effect>
                  </Border>
                  <Border Background='#F9F9F9' BorderBrush='#0F000000' BorderThickness='1'
                          CornerRadius='8' Padding='4' MinWidth='{Binding ActualWidth, RelativeSource={RelativeSource TemplatedParent}}'>
                    <ScrollViewer MaxHeight='240' HorizontalScrollBarVisibility='Disabled' VerticalScrollBarVisibility='Auto'>
                      <ItemsPresenter/>
                    </ScrollViewer>
                  </Border>
                </Grid>
              </Popup>
            </Grid>
            <ControlTemplate.Triggers>
              <Trigger SourceName='Toggle' Property='IsMouseOver' Value='True'>
                <Setter TargetName='Box' Property='Background' Value='#80F9F9F9'/>
              </Trigger>
              <Trigger Property='IsEnabled' Value='False'>
                <Setter TargetName='Box' Property='Background' Value='#4DF9F9F9'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='PrivacyItem' TargetType='ComboBoxItem'>
      <Setter Property='Foreground' Value='#E4000000'/>
      <Setter Property='Padding' Value='12,5,11,7'/>
      <Setter Property='MinHeight' Value='32'/>
      <Setter Property='HorizontalContentAlignment' Value='Stretch'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='ComboBoxItem'>
            <Grid>
              <Border x:Name='ItemBorder' Background='Transparent' CornerRadius='4'
                      Padding='{TemplateBinding Padding}'>
                <ContentPresenter VerticalAlignment='Center'/>
              </Border>
              <Border x:Name='Pill' Width='3' Height='16' CornerRadius='2' Background='#0078D4'
                      HorizontalAlignment='Left' VerticalAlignment='Center' Margin='3,0,0,0' Opacity='0'/>
            </Grid>
            <ControlTemplate.Triggers>
              <Trigger Property='IsMouseOver' Value='True'>
                <Setter TargetName='ItemBorder' Property='Background' Value='#09000000'/>
              </Trigger>
              <Trigger Property='IsSelected' Value='True'>
                <Setter TargetName='ItemBorder' Property='Background' Value='#06000000'/>
                <Setter TargetName='Pill' Property='Opacity' Value='1'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='SideNavBtn' TargetType='Button'>
      <Setter Property='Height' Value='44'/>
      <Setter Property='HorizontalContentAlignment' Value='Left'/>
      <Setter Property='Padding' Value='14,0'/>
      <Setter Property='Margin' Value='0,3'/>
      <Setter Property='FontSize' Value='15'/>
      <Setter Property='Foreground' Value='#E4000000'/>
      <Setter Property='Cursor' Value='Hand'/>
      <Setter Property='FocusVisualStyle' Value='{StaticResource KeyboardFocus}'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='Button'>
            <Grid>
              <Border x:Name='Bd' Background='Transparent' CornerRadius='4'/>
              <Border x:Name='Pill' Width='3' Height='16' CornerRadius='2' Background='#0078D4'
                      HorizontalAlignment='Left' VerticalAlignment='Center' Margin='3,0,0,0' Opacity='0'/>
              <StackPanel Orientation='Horizontal' Margin='{TemplateBinding Padding}' VerticalAlignment='Center'>
                <TextBlock x:Name='NavIcon' Text='{TemplateBinding Uid}'
                           FontFamily='Segoe Fluent Icons, Segoe MDL2 Assets' FontSize='15'
                           Margin='0,0,10,0' VerticalAlignment='Center'/>
                <ContentPresenter VerticalAlignment='Center'/>
              </StackPanel>
            </Grid>
            <ControlTemplate.Triggers>
              <Trigger SourceName='NavIcon' Property='Text' Value=''>
                <Setter TargetName='NavIcon' Property='Visibility' Value='Collapsed'/>
                <Setter TargetName='Pill' Property='Visibility' Value='Collapsed'/>
              </Trigger>
              <Trigger Property='IsMouseOver' Value='True'>
                <Setter TargetName='Bd' Property='Background' Value='#09000000'/>
              </Trigger>
              <Trigger Property='Tag' Value='On'>
                <Setter TargetName='Bd' Property='Background' Value='#0F000000'/>
                <Setter TargetName='Pill' Property='Opacity' Value='1'/>
                <Setter Property='FontWeight' Value='SemiBold'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='HistoryTab' TargetType='Button' BasedOn='{StaticResource SideNavBtn}'>
      <Setter Property='Height' Value='36'/>
      <Setter Property='FontSize' Value='14'/>
      <Setter Property='Padding' Value='12,0'/>
      <Setter Property='Margin' Value='0,0,8,12'/>
      <Style.Triggers>
        <Trigger Property='Tag' Value='On'>
          <Setter Property='Foreground' Value='#0078D4'/>
        </Trigger>
      </Style.Triggers>
    </Style>

    <Style x:Key='CaptionBtn' TargetType='Button'>
      <Setter Property='Width' Value='42'/>
      <Setter Property='Height' Value='30'/>
      <Setter Property='FontFamily' Value='Segoe Fluent Icons, Segoe MDL2 Assets'/>
      <Setter Property='FontSize' Value='10'/>
      <Setter Property='Foreground' Value='#E4000000'/>
      <Setter Property='Cursor' Value='Hand'/>
      <Setter Property='FocusVisualStyle' Value='{x:Null}'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='Button'>
            <Border x:Name='Bd' Background='Transparent' CornerRadius='4'>
              <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property='IsMouseOver' Value='True'>
                <Setter TargetName='Bd' Property='Background' Value='#09000000'/>
              </Trigger>
              <Trigger Property='IsPressed' Value='True'>
                <Setter TargetName='Bd' Property='Background' Value='#0F000000'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='CloseBtn' TargetType='Button'>
      <Setter Property='Width' Value='42'/>
      <Setter Property='Height' Value='30'/>
      <Setter Property='FontFamily' Value='Segoe Fluent Icons, Segoe MDL2 Assets'/>
      <Setter Property='FontSize' Value='10'/>
      <Setter Property='Foreground' Value='#E4000000'/>
      <Setter Property='Cursor' Value='Hand'/>
      <Setter Property='FocusVisualStyle' Value='{x:Null}'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='Button'>
            <Border x:Name='Bd' Background='Transparent' CornerRadius='4'>
              <ContentPresenter x:Name='Cp' HorizontalAlignment='Center' VerticalAlignment='Center'/>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property='IsMouseOver' Value='True'>
                <Setter TargetName='Bd' Property='Background' Value='#E81123'/>
                <Setter TargetName='Cp' Property='TextElement.Foreground' Value='#FFFFFF'/>
              </Trigger>
              <Trigger Property='IsPressed' Value='True'>
                <Setter TargetName='Bd' Property='Background' Value='#C50F1F'/>
                <Setter TargetName='Cp' Property='TextElement.Foreground' Value='#FFFFFF'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='Hint' TargetType='TextBlock'>
      <Setter Property='FontSize' Value='12'/>
      <Setter Property='Foreground' Value='#6B7280'/>
      <Setter Property='VerticalAlignment' Value='Center'/>
    </Style>

    <Style x:Key='TableHeader' TargetType='TextBlock'>
      <Setter Property='FontSize' Value='12.5'/>
      <Setter Property='Foreground' Value='#9E000000'/>
      <Setter Property='HorizontalAlignment' Value='Center'/>
      <Setter Property='TextAlignment' Value='Center'/>
      <Setter Property='VerticalAlignment' Value='Center'/>
    </Style>
  </Grid.Resources>";
    }
}
