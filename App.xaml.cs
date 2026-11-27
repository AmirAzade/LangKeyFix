using System.Drawing;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Interop;
using LangKeyFix.Models;
using LangKeyFix.Services;
using Application = System.Windows.Application;

namespace LangKeyFix;

public partial class App : Application
{
    private const string MutexName = "LangKeyFix_SingleInstance_Mutex";
    private const string ShowEventName = "LangKeyFix_ShowWindow_Event";

    private Mutex? _singleInstanceMutex;
    private EventWaitHandle? _showWindowEvent;
    private RegisteredWaitHandle? _registeredWait;
    private NotifyIcon? _trayIcon;
    private ToolStripMenuItem? _openItem;
    private ToolStripMenuItem? _toggleEnabledItem;
    private ToolStripMenuItem? _exitItem;
    private MainWindow? _mainWindow;
    private HotkeyManager? _hotkeyManager;
    private readonly TextFixerService _textFixer = new();
    private AppSettings _settings = new();

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _singleInstanceMutex = new Mutex(true, MutexName, out bool isNewInstance);
        if (!isNewInstance)
        {
            // Signal the running instance to open its settings window instead of showing an error popup.
            try
            {
                using var existingEvent = EventWaitHandle.OpenExisting(ShowEventName);
                existingEvent.Set();
            }
            catch
            {
                // Ignore if the existing instance is shutting down.
            }
            Shutdown();
            return;
        }

        _showWindowEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName);
        _registeredWait = ThreadPool.RegisterWaitForSingleObject(
            _showWindowEvent,
            (_, _) => Dispatcher.Invoke(ShowSettingsWindow),
            null,
            Timeout.Infinite,
            executeOnlyOnce: false);

        _settings = AppSettings.Load();
        Strings.CurrentLanguage = _settings.Language;

        _mainWindow = new MainWindow(_settings, ApplySettings);

        var helper = new WindowInteropHelper(_mainWindow);
        IntPtr hwnd = helper.EnsureHandle();

        _hotkeyManager = new HotkeyManager(hwnd);
        _hotkeyManager.HotkeyPressed += OnHotkeyPressed;

        SetupTrayIcon();

        bool forceShow = e.Args.Any(a => a.Equals("--show", StringComparison.OrdinalIgnoreCase));
        var errors = ApplySettings(_settings);

        if (forceShow || !_settings.StartMinimized || errors.Count > 0)
        {
            ShowSettingsWindow();
            if (errors.Count > 0)
            {
                System.Windows.MessageBox.Show(
                    string.Join("\n", errors),
                    Strings.HotkeyErrorTitle,
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
    }

    private void SetupTrayIcon()
    {
        _toggleEnabledItem = new ToolStripMenuItem(Strings.TrayEnabled)
        {
            Checked = _settings.IsEnabled,
            CheckOnClick = true
        };
        _toggleEnabledItem.Click += (_, _) =>
        {
            _settings.IsEnabled = _toggleEnabledItem.Checked;
            _settings.Save();
            _mainWindow?.RefreshEnabledState(_settings.IsEnabled);
        };

        _openItem = new ToolStripMenuItem(Strings.TrayOpen);
        _openItem.Click += (_, _) => ShowSettingsWindow();

        _exitItem = new ToolStripMenuItem(Strings.TrayExit);
        _exitItem.Click += (_, _) => ExitApplication();

        var menu = new ContextMenuStrip();
        menu.Items.Add(_openItem);
        menu.Items.Add(_toggleEnabledItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(_exitItem);

        _trayIcon = new NotifyIcon
        {
            Icon = LoadTrayIcon(),
            Text = "LangKeyFix - Keyboard Fixer",
            Visible = true,
            ContextMenuStrip = menu
        };
        _trayIcon.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
                ShowSettingsWindow();
        };
    }

    private static Icon LoadTrayIcon()
    {
        try
        {
            var streamInfo = GetResourceStream(new Uri("pack://application:,,,/Assets/app.ico"));
            if (streamInfo != null)
            {
                return new Icon(streamInfo.Stream);
            }
        }
        catch
        {
            // Fall back to default icon if resource fails.
        }
        return SystemIcons.Application;
    }

    private List<string> ApplySettings(AppSettings settings)
    {
        _settings = settings;
        Strings.CurrentLanguage = settings.Language;

        if (_trayIcon != null) _trayIcon.Text = "LangKeyFix - Keyboard Fixer";
        if (_openItem != null) _openItem.Text = Strings.TrayOpen;
        if (_toggleEnabledItem != null)
        {
            _toggleEnabledItem.Text = Strings.TrayEnabled;
            _toggleEnabledItem.Checked = settings.IsEnabled;
        }
        if (_exitItem != null) _exitItem.Text = Strings.TrayExit;

        return _hotkeyManager?.RegisterAll(settings) ?? [];
    }

    private async void OnHotkeyPressed(HotkeyAction action)
    {
        await _textFixer.FixAsync(action, _settings);
    }

    private void ShowSettingsWindow()
    {
        if (_mainWindow == null) return;
        if (!_mainWindow.IsVisible)
            _mainWindow.Show();
        if (_mainWindow.WindowState == WindowState.Minimized)
            _mainWindow.WindowState = WindowState.Normal;
        _mainWindow.Activate();
        _mainWindow.Focus();
    }

    private void ExitApplication()
    {
        if (_mainWindow != null)
        {
            _mainWindow.AllowClose = true;
            _mainWindow.Close();
        }
        _hotkeyManager?.Dispose();
        if (_trayIcon != null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
        }
        _registeredWait?.Unregister(null);
        _showWindowEvent?.Dispose();
        _singleInstanceMutex?.ReleaseMutex();
        _singleInstanceMutex?.Dispose();
        Shutdown();
    }
}
