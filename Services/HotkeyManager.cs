using System.Runtime.InteropServices;
using System.Windows.Input;
using System.Windows.Interop;
using LangKeyFix.Models;

namespace LangKeyFix.Services;

public enum HotkeyAction
{
    FixLastWord = 1,
    FixLastLine = 2,
    FixAllText = 3
}

public sealed class HotkeyManager : IDisposable
{
    private const int WM_HOTKEY = 0x0312;
    private const uint MOD_ALT = 0x0001;
    private const uint MOD_CONTROL = 0x0002;
    private const uint MOD_SHIFT = 0x0004;
    private const uint MOD_WIN = 0x0008;
    private const uint MOD_NOREPEAT = 0x4000;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    private readonly IntPtr _hwnd;
    private readonly HwndSource _source;
    private readonly Dictionary<int, HotkeyAction> _registeredIds = new();

    public event Action<HotkeyAction>? HotkeyPressed;

    public HotkeyManager(IntPtr hwnd)
    {
        _hwnd = hwnd;
        _source = HwndSource.FromHwnd(_hwnd)
            ?? throw new InvalidOperationException("Could not attach HwndSource to window handle.");
        _source.AddHook(WndProc);
    }

    public List<string> RegisterAll(AppSettings settings)
    {
        UnregisterAll();
        var errors = new List<string>();

        TryRegister(HotkeyAction.FixLastWord, settings.FixLastWordHotkey, Strings.LastWordLabel, errors);
        TryRegister(HotkeyAction.FixLastLine, settings.FixLastLineHotkey, Strings.LastLineLabel, errors);
        TryRegister(HotkeyAction.FixAllText, settings.FixAllTextHotkey, Strings.AllTextLabel, errors);

        return errors;
    }

    private void TryRegister(HotkeyAction action, HotkeyBinding binding, string label, List<string> errors)
    {
        if (binding.Key == Key.None) return;

        uint mods = MOD_NOREPEAT;
        if (binding.Modifiers.HasFlag(ModifierKeys.Control)) mods |= MOD_CONTROL;
        if (binding.Modifiers.HasFlag(ModifierKeys.Alt)) mods |= MOD_ALT;
        if (binding.Modifiers.HasFlag(ModifierKeys.Shift)) mods |= MOD_SHIFT;
        if (binding.Modifiers.HasFlag(ModifierKeys.Windows)) mods |= MOD_WIN;

        uint vk = (uint)KeyInterop.VirtualKeyFromKey(binding.Key);
        int id = (int)action;

        if (RegisterHotKey(_hwnd, id, mods, vk))
        {
            _registeredIds[id] = action;
        }
        else
        {
            errors.Add(Strings.HotkeyConflict(label, binding.ToString()));
        }
    }

    public void UnregisterAll()
    {
        foreach (var id in _registeredIds.Keys)
        {
            UnregisterHotKey(_hwnd, id);
        }
        _registeredIds.Clear();
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_HOTKEY)
        {
            int id = wParam.ToInt32();
            if (_registeredIds.TryGetValue(id, out var action))
            {
                handled = true;
                HotkeyPressed?.Invoke(action);
            }
        }
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        UnregisterAll();
        _source.RemoveHook(WndProc);
    }
}
