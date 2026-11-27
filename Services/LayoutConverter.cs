using System.Runtime.InteropServices;
using System.Text;
using LangKeyFix.Models;
using Microsoft.Win32;

namespace LangKeyFix.Services;

public static class LayoutConverter
{
    private const int VK_CAPITAL = 0x14;

    [DllImport("user32.dll")]
    private static extern short GetKeyState(int nVirtKey);

    private static readonly Dictionary<char, char> CommonEnToFa = new()
    {
        ['q'] = 'ض', ['w'] = 'ص', ['e'] = 'ث', ['r'] = 'ق', ['t'] = 'ف',
        ['y'] = 'غ', ['u'] = 'ع', ['i'] = 'ه', ['o'] = 'خ', ['p'] = 'ح',
        ['['] = 'ج', [']'] = 'چ',
        ['a'] = 'ش', ['s'] = 'س', ['d'] = 'ی', ['f'] = 'ب', ['g'] = 'ل',
        ['h'] = 'ا', ['j'] = 'ت', ['k'] = 'ن', ['l'] = 'م', [';'] = 'ک',
        ['\''] = 'گ',
        ['z'] = 'ظ', ['x'] = 'ط', ['c'] = 'ز', ['v'] = 'ر', ['b'] = 'ذ',
        ['n'] = 'د', [','] = 'و',

        // Uppercase / Shift variants
        ['Q'] = 'ْ', ['W'] = 'ٌ', ['E'] = 'ٍ', ['R'] = 'ً', ['T'] = 'ُ',
        ['Y'] = 'ِ', ['U'] = 'َ', ['I'] = 'ّ', ['O'] = ']', ['P'] = '[',
        ['{'] = '}', ['}'] = '{',
        ['A'] = 'ؤ', ['S'] = 'ئ', ['D'] = 'ي', ['F'] = 'إ', ['G'] = 'أ',
        ['H'] = 'آ', ['J'] = 'ة', ['K'] = '»', ['L'] = '«', [':'] = ':',
        ['"'] = '؛',
        ['Z'] = 'ك', ['X'] = 'ٓ', ['C'] = 'ژ', ['V'] = 'ٰ', ['N'] = 'ٔ',
        ['<'] = '>', ['>'] = '<', ['?'] = '؟',

        ['`'] = '‍', ['~'] = '÷'
    };

    private static readonly Dictionary<char, char> LegacyExtraEnToFa = new()
    {
        ['m'] = 'ئ',
        ['\\'] = 'پ',
        ['M'] = 'ء',
        ['B'] = '‌',
        ['|'] = '|',
        ['.'] = '.',
        ['/'] = '/'
    };

    private static readonly Dictionary<char, char> StandardExtraEnToFa = new()
    {
        ['m'] = 'پ',
        ['\\'] = '\\',
        ['M'] = 'ئ',
        ['B'] = '‌',
        ['|'] = '|',
        ['.'] = '.',
        ['/'] = '/'
    };

    private static readonly Dictionary<char, char> LegacyFaToEn = BuildReverseMap(LegacyExtraEnToFa);
    private static readonly Dictionary<char, char> StandardFaToEn = BuildReverseMap(StandardExtraEnToFa);

    private static Dictionary<char, char> BuildReverseMap(Dictionary<char, char> extra)
    {
        var reverse = new Dictionary<char, char>();

        foreach (var kv in CommonEnToFa)
        {
            if (!reverse.ContainsKey(kv.Value))
                reverse[kv.Value] = kv.Key;
        }

        foreach (var kv in extra)
        {
            reverse[kv.Value] = kv.Key;
        }

        if (!reverse.ContainsKey('ي')) reverse['ي'] = 'd';
        if (!reverse.ContainsKey('ك')) reverse['ك'] = ';';
        if (!reverse.ContainsKey('ة')) reverse['ة'] = 'J';

        return reverse;
    }

    public static PersianLayoutType ResolvePersianLayout(PersianLayoutType configured)
    {
        if (configured != PersianLayoutType.Auto)
            return configured;

        try
        {
            using var preload = Registry.CurrentUser.OpenSubKey(@"Keyboard Layout\Preload");
            using var substitutes = Registry.CurrentUser.OpenSubKey(@"Keyboard Layout\Substitutes");

            if (preload != null)
            {
                foreach (var valueName in preload.GetValueNames())
                {
                    var klid = preload.GetValue(valueName)?.ToString();
                    if (string.IsNullOrEmpty(klid)) continue;

                    var resolved = substitutes?.GetValue(klid)?.ToString() ?? klid;
                    if (resolved.Equals("00050429", StringComparison.OrdinalIgnoreCase))
                        return PersianLayoutType.Standard;
                }
            }
        }
        catch
        {
            // Fall back to Legacy if registry cannot be read.
        }

        return PersianLayoutType.Legacy;
    }

    public static ConversionDirection DetectDirection(string text)
    {
        int latinCount = 0;
        int persianCount = 0;

        foreach (char c in text)
        {
            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c == '[' || c == ']' || c == ';' || c == '\'' || c == ',')
            {
                latinCount++;
            }
            else if ((c >= '\u0600' && c <= '\u06FF') || c == '\u200C')
            {
                persianCount++;
            }
        }

        return persianCount > latinCount
            ? ConversionDirection.PersianToEnglish
            : ConversionDirection.EnglishToPersian;
    }

    public static (string ConvertedText, ConversionDirection UsedDirection) Convert(
        string text,
        ConversionDirection direction,
        PersianLayoutType layoutType,
        bool ignoreCapsLock = true)
    {
        if (string.IsNullOrEmpty(text))
            return (text, direction);

        var actualDirection = direction == ConversionDirection.Auto
            ? DetectDirection(text)
            : direction;

        var effectiveLayout = ResolvePersianLayout(layoutType);
        var sb = new StringBuilder(text.Length);

        if (actualDirection == ConversionDirection.EnglishToPersian)
        {
            bool normalizeCaps = ignoreCapsLock && ShouldNormalizeCapsLock(text);
            var extra = effectiveLayout == PersianLayoutType.Standard ? StandardExtraEnToFa : LegacyExtraEnToFa;

            foreach (char rawChar in text)
            {
                char c = normalizeCaps && rawChar >= 'A' && rawChar <= 'Z'
                    ? (char)(rawChar + 32)
                    : rawChar;

                if (extra.TryGetValue(c, out char mappedExtra))
                    sb.Append(mappedExtra);
                else if (CommonEnToFa.TryGetValue(c, out char mappedCommon))
                    sb.Append(mappedCommon);
                else
                    sb.Append(c);
            }
        }
        else
        {
            var reverse = effectiveLayout == PersianLayoutType.Standard ? StandardFaToEn : LegacyFaToEn;
            foreach (char c in text)
            {
                if (reverse.TryGetValue(c, out char mapped))
                    sb.Append(mapped);
                else
                    sb.Append(c);
            }
        }

        return (sb.ToString(), actualDirection);
    }

    private static bool ShouldNormalizeCapsLock(string text)
    {
        if ((GetKeyState(VK_CAPITAL) & 0x0001) != 0)
            return true;

        int upperCount = 0;
        int lowerCount = 0;
        foreach (char c in text)
        {
            if (c >= 'A' && c <= 'Z') upperCount++;
            else if (c >= 'a' && c <= 'z') lowerCount++;
        }

        return upperCount >= 2 && lowerCount == 0;
    }
}
