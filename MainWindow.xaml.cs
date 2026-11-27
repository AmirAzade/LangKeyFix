using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Navigation;
using LangKeyFix.Models;
using LangKeyFix.Services;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using Color = System.Windows.Media.Color;

namespace LangKeyFix;

public partial class MainWindow : Window
{
    private readonly AppSettings _settings;
    private readonly Func<AppSettings, List<string>> _applySettingsCallback;

    private HotkeyBinding _lastWordBinding = new();
    private HotkeyBinding _lastLineBinding = new();
    private HotkeyBinding _allTextBinding = new();
    private bool _isLoadingUi;

    public bool AllowClose { get; set; }

    public MainWindow(AppSettings settings, Func<AppSettings, List<string>> applySettingsCallback)
    {
        InitializeComponent();
        _settings = settings;
        _applySettingsCallback = applySettingsCallback;

        LoadSettingsToUi();
        ApplyLocalization();
    }

    public void RefreshEnabledState(bool isEnabled)
    {
        _isLoadingUi = true;
        EnabledCheckBox.IsChecked = isEnabled;
        UpdateEnabledText();
        _isLoadingUi = false;
    }

    private void LoadSettingsToUi()
    {
        _isLoadingUi = true;

        _lastWordBinding = _settings.FixLastWordHotkey.Clone();
        _lastLineBinding = _settings.FixLastLineHotkey.Clone();
        _allTextBinding = _settings.FixAllTextHotkey.Clone();

        EnabledCheckBox.IsChecked = _settings.IsEnabled;
        AutoSwitchLayoutCheckBox.IsChecked = _settings.AutoSwitchKeyboardLayout;
        IgnoreCapsLockCheckBox.IsChecked = _settings.IgnoreCapsLock;
        ShowToastCheckBox.IsChecked = _settings.ShowToastOnFix;
        StartMinimizedCheckBox.IsChecked = _settings.StartMinimized;
        RunOnStartupCheckBox.IsChecked = _settings.RunOnStartup;

        LastWordHotkeyBox.Text = _lastWordBinding.ToString();
        LastLineHotkeyBox.Text = _lastLineBinding.ToString();
        AllTextHotkeyBox.Text = _allTextBinding.ToString();

        SelectComboByTag(DirectionComboBox, _settings.Direction.ToString());
        SelectComboByTag(PersianLayoutComboBox, _settings.PersianLayout.ToString());

        CancelButton.Visibility = Visibility.Collapsed;
        _isLoadingUi = false;
    }

    private void MarkDirty()
    {
        if (_isLoadingUi) return;
        CancelButton.Visibility = Visibility.Visible;
        StatusTextBlock.Visibility = Visibility.Collapsed;
    }

    private void ApplyLocalization()
    {
        Strings.CurrentLanguage = _settings.Language;

        // Keep Window FlowDirection LeftToRight so Windows titlebar buttons stay on the right;
        // apply RTL/LTR only to the inner content panel.
        RootContentPanel.FlowDirection = _settings.Language == UiLanguage.Fa
            ? System.Windows.FlowDirection.RightToLeft
            : System.Windows.FlowDirection.LeftToRight;

        Title = "LangKeyFix Settings";
        HeaderTitleText.Text = Strings.AppHeaderTitle;
        HeaderSubtitleText.Text = Strings.AppHeaderSubtitle;
        UpdateEnabledText();

        ShortcutsTitleText.Text = Strings.ShortcutsSectionTitle;
        ShortcutsHintText.Text = Strings.ShortcutsSectionHint;
        LastWordLabelText.Text = Strings.LastWordLabel;
        LastLineLabelText.Text = Strings.LastLineLabel;
        AllTextLabelText.Text = Strings.AllTextLabel;

        ClearLastWordBtn.Content = Strings.ClearButton;
        ClearLastLineBtn.Content = Strings.ClearButton;
        ClearAllTextBtn.Content = Strings.ClearButton;

        LastWordHotkeyBox.Text = _lastWordBinding.ToString();
        LastLineHotkeyBox.Text = _lastLineBinding.ToString();
        AllTextHotkeyBox.Text = _allTextBinding.ToString();

        LanguageSectionTitleText.Text = Strings.LanguageSectionTitle;
        DirectionLabelText.Text = Strings.DirectionLabel;
        DirAutoItem.Content = Strings.DirectionAuto;
        DirEnToFaItem.Content = Strings.DirectionEnToFa;
        DirFaToEnItem.Content = Strings.DirectionFaToEn;

        LayoutLabelText.Text = Strings.LayoutLabel;
        LayoutAutoItem.Content = Strings.LayoutAuto;
        LayoutLegacyItem.Content = Strings.LayoutLegacy;
        LayoutStandardItem.Content = Strings.LayoutStandard;

        AutoSwitchLayoutCheckBox.Content = Strings.AutoSwitchLayout;
        IgnoreCapsLockCheckBox.Content = Strings.IgnoreCapsLock;
        ShowToastCheckBox.Content = Strings.ShowToastOnFix;
        StartMinimizedCheckBox.Content = Strings.StartMinimized;
        RunOnStartupCheckBox.Content = Strings.RunOnStartup;

        SaveButton.Content = Strings.SaveAndApply;
        CancelButton.Content = Strings.CancelChanges;
        HideButton.Content = Strings.MinimizeToTray;
        ResetButton.Content = Strings.ResetDefaults;

        UpdateLanguageButtons();
    }

    private void UpdateLanguageButtons()
    {
        bool isFa = _settings.Language == UiLanguage.Fa;
        Brush activeBg = new SolidColorBrush(Color.FromRgb(37, 99, 235));
        Brush inactiveBg = Brushes.Transparent;
        Brush activeFg = Brushes.White;
        Brush inactiveFg = new SolidColorBrush(Color.FromRgb(148, 163, 184));

        LangFaButton.Background = isFa ? activeBg : inactiveBg;
        LangFaButton.Foreground = isFa ? activeFg : inactiveFg;
        LangEnButton.Background = !isFa ? activeBg : inactiveBg;
        LangEnButton.Foreground = !isFa ? activeFg : inactiveFg;
    }

    private void UpdateEnabledText()
    {
        if (EnabledStateText == null || EnabledCheckBox == null) return;
        EnabledStateText.Text = EnabledCheckBox.IsChecked == true
            ? Strings.ActiveLabel
            : Strings.InactiveLabel;
    }

    private void EnabledCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        UpdateEnabledText();
        MarkDirty();
    }

    private void SettingControl_Changed(object sender, RoutedEventArgs e)
    {
        MarkDirty();
    }

    private void LangFa_Click(object sender, RoutedEventArgs e)
    {
        if (_settings.Language == UiLanguage.Fa) return;
        _settings.Language = UiLanguage.Fa;
        _settings.Save();
        ApplyLocalization();
        _applySettingsCallback(_settings);
    }

    private void LangEn_Click(object sender, RoutedEventArgs e)
    {
        if (_settings.Language == UiLanguage.En) return;
        _settings.Language = UiLanguage.En;
        _settings.Save();
        ApplyLocalization();
        _applySettingsCallback(_settings);
    }

    private static void SelectComboByTag(System.Windows.Controls.ComboBox combo, string tag)
    {
        foreach (ComboBoxItem item in combo.Items)
        {
            if (item.Tag?.ToString() == tag)
            {
                combo.SelectedItem = item;
                return;
            }
        }
        if (combo.Items.Count > 0) combo.SelectedIndex = 0;
    }

    private void HotkeyBox_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        e.Handled = true;
        if (sender is not System.Windows.Controls.TextBox box) return;

        Key key = e.Key == Key.System ? e.SystemKey : e.Key;

        if (key is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt
            or Key.LeftShift or Key.RightShift or Key.LWin or Key.RWin)
        {
            return;
        }

        var binding = new HotkeyBinding(Keyboard.Modifiers, key);

        if (box == LastWordHotkeyBox) _lastWordBinding = binding;
        else if (box == LastLineHotkeyBox) _lastLineBinding = binding;
        else if (box == AllTextHotkeyBox) _allTextBinding = binding;

        box.Text = binding.ToString();
        MarkDirty();
    }

    private void ClearLastWord_Click(object sender, RoutedEventArgs e)
    {
        _lastWordBinding = new HotkeyBinding(ModifierKeys.None, Key.None);
        LastWordHotkeyBox.Text = _lastWordBinding.ToString();
        MarkDirty();
    }

    private void ClearLastLine_Click(object sender, RoutedEventArgs e)
    {
        _lastLineBinding = new HotkeyBinding(ModifierKeys.None, Key.None);
        LastLineHotkeyBox.Text = _lastLineBinding.ToString();
        MarkDirty();
    }

    private void ClearAllText_Click(object sender, RoutedEventArgs e)
    {
        _allTextBinding = new HotkeyBinding(ModifierKeys.None, Key.None);
        AllTextHotkeyBox.Text = _allTextBinding.ToString();
        MarkDirty();
    }

    private void SaveAndApply_Click(object sender, RoutedEventArgs e)
    {
        _settings.IsEnabled = EnabledCheckBox.IsChecked == true;
        _settings.AutoSwitchKeyboardLayout = AutoSwitchLayoutCheckBox.IsChecked == true;
        _settings.IgnoreCapsLock = IgnoreCapsLockCheckBox.IsChecked == true;
        _settings.ShowToastOnFix = ShowToastCheckBox.IsChecked == true;
        _settings.StartMinimized = StartMinimizedCheckBox.IsChecked == true;
        _settings.RunOnStartup = RunOnStartupCheckBox.IsChecked == true;

        _settings.FixLastWordHotkey = _lastWordBinding.Clone();
        _settings.FixLastLineHotkey = _lastLineBinding.Clone();
        _settings.FixAllTextHotkey = _allTextBinding.Clone();

        _settings.Direction = GetSelectedDirection();
        _settings.PersianLayout = GetSelectedPersianLayout();

        _settings.Save();
        StartupManager.SetRunOnStartup(_settings.RunOnStartup);

        CancelButton.Visibility = Visibility.Collapsed;

        var errors = _applySettingsCallback(_settings);
        StatusTextBlock.Visibility = Visibility.Visible;
        if (errors.Count == 0)
        {
            StatusTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(22, 163, 74));
            StatusTextBlock.Text = Strings.SavedSuccess;
        }
        else
        {
            StatusTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(220, 38, 38));
            StatusTextBlock.Text = string.Join("\n", errors);
        }
    }

    private void CancelChanges_Click(object sender, RoutedEventArgs e)
    {
        LoadSettingsToUi();
        UpdateEnabledText();
        StatusTextBlock.Visibility = Visibility.Visible;
        StatusTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(71, 85, 105));
        StatusTextBlock.Text = Strings.ChangesCanceled;
    }

    private void HideToTray_Click(object sender, RoutedEventArgs e)
    {
        Hide();
    }

    private void ResetDefaults_Click(object sender, RoutedEventArgs e)
    {
        var defaults = new AppSettings { Language = _settings.Language };
        _isLoadingUi = true;

        _lastWordBinding = defaults.FixLastWordHotkey.Clone();
        _lastLineBinding = defaults.FixLastLineHotkey.Clone();
        _allTextBinding = defaults.FixAllTextHotkey.Clone();

        EnabledCheckBox.IsChecked = defaults.IsEnabled;
        AutoSwitchLayoutCheckBox.IsChecked = defaults.AutoSwitchKeyboardLayout;
        IgnoreCapsLockCheckBox.IsChecked = defaults.IgnoreCapsLock;
        ShowToastCheckBox.IsChecked = defaults.ShowToastOnFix;
        StartMinimizedCheckBox.IsChecked = defaults.StartMinimized;
        RunOnStartupCheckBox.IsChecked = defaults.RunOnStartup;

        LastWordHotkeyBox.Text = _lastWordBinding.ToString();
        LastLineHotkeyBox.Text = _lastLineBinding.ToString();
        AllTextHotkeyBox.Text = _allTextBinding.ToString();

        SelectComboByTag(DirectionComboBox, defaults.Direction.ToString());
        SelectComboByTag(PersianLayoutComboBox, defaults.PersianLayout.ToString());

        UpdateEnabledText();
        _isLoadingUi = false;
        MarkDirty();

        StatusTextBlock.Visibility = Visibility.Visible;
        StatusTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(71, 85, 105));
        StatusTextBlock.Text = Strings.DefaultsRestored;
    }

    private void GitHubLink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        }
        catch
        {
            // Ignore if default browser cannot be launched.
        }
        e.Handled = true;
    }

    private ConversionDirection GetSelectedDirection()
    {
        if (DirectionComboBox?.SelectedItem is ComboBoxItem item &&
            Enum.TryParse<ConversionDirection>(item.Tag?.ToString(), out var dir))
        {
            return dir;
        }
        return ConversionDirection.Auto;
    }

    private PersianLayoutType GetSelectedPersianLayout()
    {
        if (PersianLayoutComboBox?.SelectedItem is ComboBoxItem item &&
            Enum.TryParse<PersianLayoutType>(item.Tag?.ToString(), out var layout))
        {
            return layout;
        }
        return PersianLayoutType.Auto;
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (!AllowClose)
        {
            e.Cancel = true;
            Hide();
            return;
        }
        base.OnClosing(e);
    }
}
