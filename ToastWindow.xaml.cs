using System.Windows;
using System.Windows.Threading;

namespace LangKeyFix;

public partial class ToastWindow : Window
{
    private static ToastWindow? _currentToast;
    private readonly DispatcherTimer _closeTimer;

    private ToastWindow(string message)
    {
        InitializeComponent();
        MessageText.Text = message;

        _closeTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(1100)
        };
        _closeTimer.Tick += (_, _) =>
        {
            _closeTimer.Stop();
            Close();
        };

        Loaded += (_, _) =>
        {
            var area = SystemParameters.WorkArea;
            Left = area.Right - ActualWidth - 12;
            Top = area.Bottom - ActualHeight - 12;
            _closeTimer.Start();
        };
    }

    public static void ShowToast(string message)
    {
        System.Windows.Application.Current?.Dispatcher.InvokeAsync(() =>
        {
            try
            {
                _currentToast?.Close();
            }
            catch
            {
                // Ignore if already closed.
            }

            _currentToast = new ToastWindow(message);
            _currentToast.Show();
        });
    }
}
