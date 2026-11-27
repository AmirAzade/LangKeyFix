using LangKeyFix.Models;

namespace LangKeyFix.Services;

public static class Strings
{
    private static UiLanguage _lang = UiLanguage.Fa;

    public static UiLanguage CurrentLanguage
    {
        get => _lang;
        set => _lang = value;
    }

    private static bool IsFa => _lang == UiLanguage.Fa;

    public static string WindowTitle => IsFa ? "تنظیمات LangKeyFix" : "LangKeyFix Settings";
    public static string AppHeaderTitle => IsFa ? "اصلاح‌گر هوشمند تایپ" : "LangKeyFix";
    public static string AppHeaderSubtitle => IsFa
        ? "تبدیل سریع متن‌های تایپ‌شده با زبان اشتباه (مثلاً sghl ← سلام)"
        : "Instantly fix text typed in the wrong keyboard layout (e.g. sghl → سلام)";

    public static string ActiveLabel => IsFa ? "فعال" : "Active";
    public static string InactiveLabel => IsFa ? "غیرفعال" : "Paused";

    public static string ShortcutsSectionTitle => IsFa ? "شورتکات‌های اصلاح متن" : "Text Fix Shortcuts";
    public static string ShortcutsSectionHint => IsFa
        ? "روی هر کادر کلیک کنید و کلیدهای ترکیبی دلخواه خود را فشار دهید (در صورت انتخاب متن، همان بخش اصلاح می‌شود)"
        : "Click any box and press your desired key combination (if text is selected, only the selection is fixed)";

    public static string LastWordLabel => IsFa ? "اصلاح آخرین کلمه" : "Fix Last Word";
    public static string LastLineLabel => IsFa ? "اصلاح آخرین خط" : "Fix Last Line";
    public static string AllTextLabel => IsFa ? "اصلاح کل متن" : "Fix All Text";
    public static string ClearButton => IsFa ? "پاک" : "Clear";
    public static string NotSet => IsFa ? "تنظیم نشده" : "Not set";

    public static string LanguageSectionTitle => IsFa ? "تنظیمات زبان و رفتار برنامه" : "Language & Behavior";
    public static string DirectionLabel => IsFa ? "جهت تبدیل" : "Conversion";
    public static string DirectionAuto => IsFa ? "تشخیص خودکار (انگلیسی ⇄ فارسی)" : "Auto Detect (EN ⇄ FA)";
    public static string DirectionEnToFa => IsFa ? "فقط انگلیسی به فارسی" : "English → Persian only";
    public static string DirectionFaToEn => IsFa ? "فقط فارسی به انگلیسی" : "Persian → English only";

    public static string LayoutLabel => IsFa ? "چیدمان فارسی" : "Persian Layout";
    public static string LayoutAuto => IsFa ? "تشخیص خودکار از ویندوز" : "Auto-detect from Windows";
    public static string LayoutLegacy => IsFa ? "فارسی ویندوز (معمولی - پ روی \\)" : "Windows Persian (Legacy - پ on \\)";
    public static string LayoutStandard => IsFa ? "فارسی استاندارد (ISIRI 9147 - پ روی M)" : "Persian Standard (ISIRI 9147 - پ on M)";

    public static string AutoSwitchLayout => IsFa
        ? "تغییر خودکار زبان کیبورد ویندوز بعد از اصلاح"
        : "Auto-switch Windows keyboard layout after fixing";
    public static string IgnoreCapsLock => IsFa
        ? "نادیده گرفتن Caps Lock هنگام تبدیل به فارسی (مثلاً SGHL ← سلام)"
        : "Ignore Caps Lock when converting to Persian (e.g. SGHL → سلام)";
    public static string ShowToastOnFix => IsFa
        ? "نمایش اعلان کوتاه هنگام اصلاح متن"
        : "Show brief toast notification on fix";
    public static string StartMinimized => IsFa
        ? "شروع مخفی در کنار ساعت (System Tray)"
        : "Start minimized in System Tray";
    public static string RunOnStartup => IsFa
        ? "اجرای خودکار هنگام روشن شدن ویندوز"
        : "Run automatically on Windows startup";

    public static string SaveAndApply => IsFa ? "ذخیره و اعمال" : "Save & Apply";
    public static string CancelChanges => IsFa ? "لغو" : "Cancel";
    public static string MinimizeToTray => IsFa ? "مخفی در پس‌زمینه" : "Hide to Tray";
    public static string ResetDefaults => IsFa ? "پیش‌فرض" : "Reset";

    public static string SavedSuccess => IsFa
        ? "تنظیمات ذخیره شد و شورتکات‌ها فعال هستند."
        : "Settings saved and shortcuts are active.";
    public static string ChangesCanceled => IsFa
        ? "تغییرات لغو شد و تنظیمات قبلی بازگردانی شدند."
        : "Changes discarded and previous settings restored.";
    public static string DefaultsRestored => IsFa
        ? "تنظیمات پیش‌فرض بارگذاری شد. برای اعمال، «ذخیره و اعمال» را بزنید."
        : "Defaults restored. Click Save & Apply to confirm.";

    public static string HotkeyConflict(string label, string binding) => IsFa
        ? $"شورتکات «{label}» ({binding}) توسط برنامه دیگری اشغال شده است."
        : $"Shortcut \"{label}\" ({binding}) is already in use by another app.";

    public static string ToastFixedToFa => IsFa ? "اصلاح شد ← فارسی" : "Fixed → Persian";
    public static string ToastFixedToEn => IsFa ? "اصلاح شد ← انگلیسی" : "Fixed → English";

    public static string TrayTooltip => IsFa ? "LangKeyFix - اصلاح‌گر کیبورد" : "LangKeyFix - Keyboard Fixer";
    public static string TrayOpen => IsFa ? "تنظیمات" : "Settings";
    public static string TrayEnabled => IsFa ? "فعال بودن برنامه" : "Enabled";
    public static string TrayExit => IsFa ? "خروج" : "Exit";

    public static string AlreadyRunning => IsFa
        ? "برنامه LangKeyFix در حال اجرا است و در کنار ساعت (System Tray) قرار دارد."
        : "LangKeyFix is already running in the System Tray.";
    public static string HotkeyErrorTitle => IsFa ? "خطا در ثبت شورتکات" : "Shortcut Registration Error";
}
