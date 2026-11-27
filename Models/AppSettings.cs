using System.IO;
using System.Text.Json;
using System.Windows.Input;

namespace LangKeyFix.Models;

public enum UiLanguage
{
    Fa,
    En
}

public enum PersianLayoutType
{
    Auto,
    Legacy,
    Standard
}

public enum ConversionDirection
{
    Auto,
    EnglishToPersian,
    PersianToEnglish
}

public sealed class HotkeyBinding
{
    public ModifierKeys Modifiers { get; set; }
    public Key Key { get; set; }

    public HotkeyBinding() { }

    public HotkeyBinding(ModifierKeys modifiers, Key key)
    {
        Modifiers = modifiers;
        Key = key;
    }

    public override string ToString()
    {
        if (Key == Key.None) return Services.Strings.NotSet;

        var parts = new List<string>();
        if (Modifiers.HasFlag(ModifierKeys.Control)) parts.Add("Ctrl");
        if (Modifiers.HasFlag(ModifierKeys.Alt)) parts.Add("Alt");
        if (Modifiers.HasFlag(ModifierKeys.Shift)) parts.Add("Shift");
        if (Modifiers.HasFlag(ModifierKeys.Windows)) parts.Add("Win");
        parts.Add(Key.ToString());
        return string.Join(" + ", parts);
    }

    public HotkeyBinding Clone() => new(Modifiers, Key);
}

public sealed class AppSettings
{
    public UiLanguage Language { get; set; } = UiLanguage.Fa;
    public bool IsEnabled { get; set; } = true;
    public PersianLayoutType PersianLayout { get; set; } = PersianLayoutType.Auto;
    public ConversionDirection Direction { get; set; } = ConversionDirection.Auto;
    public bool AutoSwitchKeyboardLayout { get; set; } = true;
    public bool IgnoreCapsLock { get; set; } = true;
    public bool ShowToastOnFix { get; set; } = true;
    public bool StartMinimized { get; set; } = false;
    public bool RunOnStartup { get; set; } = false;

    public HotkeyBinding FixLastWordHotkey { get; set; } = new(ModifierKeys.Alt, Key.Z);
    public HotkeyBinding FixLastLineHotkey { get; set; } = new(ModifierKeys.Alt, Key.X);
    public HotkeyBinding FixAllTextHotkey { get; set; } = new(ModifierKeys.Alt, Key.A);

    private static readonly string SettingsDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "LangKeyFix");

    private static readonly string SettingsFilePath = Path.Combine(SettingsDirectory, "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsFilePath))
            {
                var json = File.ReadAllText(SettingsFilePath);
                var loaded = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                if (loaded != null)
                {
                    loaded.FixLastWordHotkey ??= new(ModifierKeys.Alt, Key.Z);
                    loaded.FixLastLineHotkey ??= new(ModifierKeys.Alt, Key.X);
                    loaded.FixAllTextHotkey ??= new(ModifierKeys.Alt, Key.A);
                    return loaded;
                }
            }
        }
        catch
        {
            // Fall back to defaults if settings file is corrupted or unreadable.
        }

        return new AppSettings();
    }

    public void Save()
    {
        Directory.CreateDirectory(SettingsDirectory);
        var json = JsonSerializer.Serialize(this, JsonOptions);
        File.WriteAllText(SettingsFilePath, json);
    }
}
