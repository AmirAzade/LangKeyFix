using System.Runtime.InteropServices;
using LangKeyFix.Models;

namespace LangKeyFix.Services;

public sealed class TextFixerService
{
    private const int INPUT_KEYBOARD = 1;
    private const uint KEYEVENTF_KEYUP = 0x0002;
    private const uint KEYEVENTF_EXTENDEDKEY = 0x0001;

    private const ushort VK_SHIFT = 0x10;
    private const ushort VK_CONTROL = 0x11;
    private const ushort VK_MENU = 0x12;
    private const ushort VK_LSHIFT = 0xA0;
    private const ushort VK_RSHIFT = 0xA1;
    private const ushort VK_LCONTROL = 0xA2;
    private const ushort VK_RCONTROL = 0xA3;
    private const ushort VK_LMENU = 0xA4;
    private const ushort VK_RMENU = 0xA5;
    private const ushort VK_LWIN = 0x5B;
    private const ushort VK_RWIN = 0x5C;

    private const ushort VK_HOME = 0x24;
    private const ushort VK_END = 0x23;
    private const ushort VK_UP = 0x26;
    private const ushort VK_DOWN = 0x28;
    private const ushort VK_A = 0x41;
    private const ushort VK_C = 0x43;
    private const ushort VK_V = 0x56;

    private const uint WM_INPUTLANGCHANGEREQUEST = 0x0050;
    private static readonly IntPtr HKL_ENGLISH_US = new(0x04090409);
    private static readonly IntPtr HKL_PERSIAN = new(0x04290429);

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public int type;
        public InputUnion U;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)] public MOUSEINPUT mi;
        [FieldOffset(0)] public KEYBDINPUT ki;
        [FieldOffset(0)] public HARDWAREINPUT hi;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KEYBDINPUT
    {
        public ushort wVk;
        public ushort wScan;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct HARDWAREINPUT
    {
        public uint uMsg;
        public ushort wParamL;
        public ushort wParamH;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    [DllImport("user32.dll")]
    private static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

    [DllImport("kernel32.dll")]
    private static extern uint GetCurrentThreadId();

    [DllImport("user32.dll")]
    private static extern IntPtr GetFocus();

    private bool _isProcessing;
    private HotkeyAction? _lastAction;
    private IntPtr _lastForegroundHwnd;
    private DateTime _lastActionUtc;
    private int _consecutiveCount;

    public async Task FixAsync(HotkeyAction action, AppSettings settings)
    {
        if (_isProcessing || !settings.IsEnabled) return;
        _isProcessing = true;

        string? previousClipboardText = null;
        bool hadClipboardText = false;

        try
        {
            IntPtr fgHwnd = GetForegroundWindow();
            var now = DateTime.UtcNow;
            if (_lastAction == action &&
                _lastForegroundHwnd == fgHwnd &&
                (now - _lastActionUtc).TotalSeconds <= 4.0)
            {
                _consecutiveCount++;
            }
            else
            {
                _consecutiveCount = 1;
            }
            _lastAction = action;
            _lastForegroundHwnd = fgHwnd;
            _lastActionUtc = now;

            await WaitForModifiersReleaseAsync();
            ReleaseAllModifiers();
            await Task.Delay(35);

            try
            {
                if (System.Windows.Clipboard.ContainsText())
                {
                    previousClipboardText = System.Windows.Clipboard.GetText();
                    hadClipboardText = true;
                }
                System.Windows.Clipboard.Clear();
            }
            catch
            {
                // Clipboard may be locked by another process briefly.
            }

            // Selection-aware: if user already highlighted text, fix only the highlighted text.
            if (action != HotkeyAction.FixAllText)
            {
                SendKeyCombo(VK_CONTROL, VK_C);
                string? existingSelection = await ReadClipboardTextWithRetryAsync(maxAttempts: 4);
                if (!string.IsNullOrEmpty(existingSelection) && !existingSelection.EndsWith('\n'))
                {
                    _consecutiveCount = 1;
                    await ApplyConvertedTextAsync(existingSelection, string.Empty, string.Empty, settings);
                    return;
                }
            }

            if (action == HotkeyAction.FixLastWord)
            {
                SendKeyCombo(VK_SHIFT, VK_HOME, isSecondExtended: true);
                await Task.Delay(40);
                SendKeyCombo(VK_CONTROL, VK_C);

                string? lineBeforeCursor = await ReadClipboardTextWithRetryAsync();
                if (string.IsNullOrEmpty(lineBeforeCursor))
                    return;

                var (prefix, targetWord, suffix) = ExtractNthWordFromEnd(lineBeforeCursor, _consecutiveCount);
                if (string.IsNullOrWhiteSpace(targetWord))
                    return;

                await ApplyConvertedTextAsync(targetWord, prefix, suffix, settings);
                return;
            }

            if (action == HotkeyAction.FixLastLine)
            {
                int linesUp = _consecutiveCount - 1;
                if (linesUp > 0)
                {
                    for (int i = 0; i < linesUp; i++)
                        SendSingleKey(VK_UP, extended: true);
                    await Task.Delay(25);
                    SendSingleKey(VK_HOME, extended: true);
                    await Task.Delay(20);
                    SendKeyCombo(VK_SHIFT, VK_END, isSecondExtended: true);
                }
                else
                {
                    SendKeyCombo(VK_SHIFT, VK_HOME, isSecondExtended: true);
                }

                await Task.Delay(40);
                SendKeyCombo(VK_CONTROL, VK_C);

                string? lineText = await ReadClipboardTextWithRetryAsync();
                if (!string.IsNullOrEmpty(lineText))
                {
                    await ApplyConvertedTextAsync(lineText, string.Empty, string.Empty, settings);
                }

                if (linesUp > 0)
                {
                    await Task.Delay(30);
                    for (int i = 0; i < linesUp; i++)
                        SendSingleKey(VK_DOWN, extended: true);
                    await Task.Delay(20);
                    SendSingleKey(VK_END, extended: true);
                }
                return;
            }

            SelectTargetText(action);
            await Task.Delay(40);

            SendKeyCombo(VK_CONTROL, VK_C);
            string? selectedText = await ReadClipboardTextWithRetryAsync();

            if (string.IsNullOrEmpty(selectedText))
                return;

            await ApplyConvertedTextAsync(selectedText, string.Empty, string.Empty, settings);
        }
        finally
        {
            _lastActionUtc = DateTime.UtcNow;
            if (hadClipboardText && previousClipboardText != null)
            {
                await TrySetClipboardTextAsync(previousClipboardText);
            }
            _isProcessing = false;
        }
    }

    private static async Task ApplyConvertedTextAsync(string targetText, string prefix, string suffix, AppSettings settings)
    {
        var (converted, usedDirection) = LayoutConverter.Convert(
            targetText,
            settings.Direction,
            settings.PersianLayout,
            settings.IgnoreCapsLock);

        if (converted == targetText)
            return;

        if (!await TrySetClipboardTextAsync(prefix + converted + suffix))
            return;

        await Task.Delay(25);
        SendKeyCombo(VK_CONTROL, VK_V);
        await Task.Delay(90);

        if (settings.AutoSwitchKeyboardLayout)
        {
            SwitchForegroundKeyboardLayout(usedDirection);
        }

        if (settings.ShowToastOnFix)
        {
            ToastWindow.ShowToast(usedDirection == ConversionDirection.EnglishToPersian
                ? Strings.ToastFixedToFa
                : Strings.ToastFixedToEn);
        }
    }

    private static (string Prefix, string TargetWord, string Suffix) ExtractNthWordFromEnd(string text, int nthFromEnd)
    {
        int currentEnd = text.Length;
        for (int step = 0; step < nthFromEnd; step++)
        {
            int end = currentEnd - 1;
            while (end >= 0 && char.IsWhiteSpace(text[end]))
            {
                end--;
            }

            if (end < 0)
                return (text, string.Empty, string.Empty);

            int start = end;
            while (start > 0 && !char.IsWhiteSpace(text[start - 1]))
            {
                start--;
            }

            if (step == nthFromEnd - 1)
            {
                return (text[..start], text[start..(end + 1)], text[(end + 1)..]);
            }

            currentEnd = start;
        }

        return (text, string.Empty, string.Empty);
    }

    private static void SendSingleKey(ushort keyVk, bool extended = false)
    {
        var inputs = new[]
        {
            KeyDown(keyVk, extended),
            KeyUp(keyVk, extended)
        };
        SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>());
    }

    private static void SelectTargetText(HotkeyAction action)
    {
        switch (action)
        {
            case HotkeyAction.FixAllText:
                SendKeyCombo(VK_CONTROL, VK_A);
                break;
        }
    }

    private static void SendKeyCombo(ushort modifierVk, ushort keyVk, bool isSecondExtended = false)
    {
        var inputs = new[]
        {
            KeyDown(modifierVk),
            KeyDown(keyVk, isSecondExtended),
            KeyUp(keyVk, isSecondExtended),
            KeyUp(modifierVk)
        };
        SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>());
    }

    private static async Task WaitForModifiersReleaseAsync()
    {
        int[] modifiers = [VK_CONTROL, VK_SHIFT, VK_MENU, VK_LWIN, VK_RWIN];
        for (int i = 0; i < 12; i++)
        {
            bool anyDown = modifiers.Any(vk => (GetAsyncKeyState(vk) & 0x8000) != 0);
            if (!anyDown) break;
            await Task.Delay(20);
        }
    }

    private static void ReleaseAllModifiers()
    {
        ushort[] modifiers =
        [
            VK_LCONTROL, VK_RCONTROL, VK_CONTROL,
            VK_LSHIFT, VK_RSHIFT, VK_SHIFT,
            VK_LMENU, VK_RMENU, VK_MENU,
            VK_LWIN, VK_RWIN
        ];
        var inputs = modifiers.Select(vk => KeyUp(vk)).ToArray();
        SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>());
    }

    private static async Task<string?> ReadClipboardTextWithRetryAsync(int maxAttempts = 10)
    {
        for (int i = 0; i < maxAttempts; i++)
        {
            await Task.Delay(25);
            try
            {
                if (System.Windows.Clipboard.ContainsText())
                    return System.Windows.Clipboard.GetText();
            }
            catch
            {
                // Retry if clipboard is temporarily busy.
            }
        }
        return null;
    }

    private static async Task<bool> TrySetClipboardTextAsync(string text)
    {
        for (int i = 0; i < 6; i++)
        {
            try
            {
                System.Windows.Clipboard.SetText(text);
                return true;
            }
            catch
            {
                await Task.Delay(25);
            }
        }
        return false;
    }

    private static void SwitchForegroundKeyboardLayout(ConversionDirection usedDirection)
    {
        IntPtr fgWindow = GetForegroundWindow();
        if (fgWindow == IntPtr.Zero) return;

        IntPtr targetLayout = usedDirection == ConversionDirection.EnglishToPersian
            ? HKL_PERSIAN
            : HKL_ENGLISH_US;

        IntPtr targetHwnd = fgWindow;
        uint fgThread = GetWindowThreadProcessId(fgWindow, out _);
        uint currentThread = GetCurrentThreadId();

        if (fgThread != 0 && fgThread != currentThread)
        {
            if (AttachThreadInput(currentThread, fgThread, true))
            {
                IntPtr focused = GetFocus();
                if (focused != IntPtr.Zero)
                    targetHwnd = focused;
                AttachThreadInput(currentThread, fgThread, false);
            }
        }

        PostMessage(targetHwnd, WM_INPUTLANGCHANGEREQUEST, IntPtr.Zero, targetLayout);
    }

    private static INPUT KeyDown(ushort vk, bool extended = false) => new()
    {
        type = INPUT_KEYBOARD,
        U = new InputUnion
        {
            ki = new KEYBDINPUT
            {
                wVk = vk,
                dwFlags = extended ? KEYEVENTF_EXTENDEDKEY : 0
            }
        }
    };

    private static INPUT KeyUp(ushort vk, bool extended = false) => new()
    {
        type = INPUT_KEYBOARD,
        U = new InputUnion
        {
            ki = new KEYBDINPUT
            {
                wVk = vk,
                dwFlags = KEYEVENTF_KEYUP | (extended ? KEYEVENTF_EXTENDEDKEY : 0)
            }
        }
    };
}
