# LangKeyFix

**LangKeyFix** is a lightweight Windows utility that fixes text typed in the wrong keyboard layout (Persian ⇄ English) using customizable global shortcuts — for example, turning `sghl` into `سلام` or `uar` into `عشق`.

<p align="center">
  <img src="Assets/preview-en.png" alt="LangKeyFix English UI" width="380" />
  &nbsp;&nbsp;
  <img src="Assets/preview.png" alt="LangKeyFix Persian UI" width="380" />
</p>

---

## Features

- **Customizable Global Hotkeys:**
  - **Fix Last Word** (`Alt + Z` by default) — press repeatedly within 4 seconds to step backward and fix previous words too.
  - **Fix Last Line** (`Alt + X` by default) — press repeatedly to fix previous lines as well.
  - **Fix All Text** (`Alt + A` by default)
  - **Selection-aware:** if text is already highlighted, only the selection is converted.
- **Smart Language & Layout Handling:**
  - Auto-detects conversion direction (`EN ⇄ FA`) or lets you force one direction.
  - Supports both **Windows Persian (Legacy)** and **Persian Standard (ISIRI 9147)** with automatic Windows layout detection.
  - **Auto-switches** the active Windows keyboard layout after fixing.
  - **Ignores Caps Lock** when converting English to Persian (e.g. `SGHL` → `سلام`).
- **Modern Bilingual UI (FA / EN):**
  - Switchable Persian (RTL) and English (LTR) interface.
  - System Tray icon (single-click to open settings), non-intrusive toast notification, and optional Run on Windows Startup.

---

## Download & Installation

Go to the [**Releases**](https://github.com/AmirAzade/LangKeyFix/releases) page and download:

- **`LangKeyFix-Setup-x.y.z.exe`** *(Recommended)* — standard Windows installer.
- **`LangKeyFix-Portable-x.y.z.exe`** — standalone single-file executable (no installation required).

---

<div dir="rtl">

## معرفی (فارسی)

ابزار **LangKeyFix** یک برنامه سبک و سریع برای ویندوز است که متن‌های تایپ‌شده با زبان اشتباه کیبورد را تنها با یک شورتکات اصلاح می‌کند؛ مثلاً اگر کیبورد روی انگلیسی باشد و بنویسید `sghl` یا `uar`، به‌ترتیب به `سلام` و `عشق` تبدیل می‌شوند (و برعکس، اگر متن فارسی را با کیبورد فارسی به جای انگلیسی تایپ کرده باشید، به انگلیسی برمی‌گرداند).

### امکانات اصلی
- **شورتکات‌های سراسری قابل تنظیم:**
  - **اصلاح آخرین کلمه** (پیش‌فرض: `Alt + Z`)
  - **اصلاح آخرین خط** (پیش‌فرض: `Alt + X`)
  - **اصلاح کل متن** (پیش‌فرض: `Alt + A`)
- **اصلاح پی‌درپی کلمات و خطوط قبلی:** اگر شورتکات «اصلاح آخرین کلمه» یا «اصلاح آخرین خط» را چند بار پشت سر هم (در بازه ۴ ثانیه) بزنید، به‌ترتیب کلمات یا خطوط قبلی هم اصلاح می‌شوند.
- **اصلاح متن انتخاب‌شده (Selection):** اگر از قبل بخشی از متن را انتخاب کرده باشید، شورتکات مستقیماً همان بخش را اصلاح می‌کند.
- **مدیریت هوشمند زبان و کیبورد:**
  - تشخیص خودکار جهت تبدیل (انگلیسی ⇄ فارسی) یا انتخاب دستی یک جهت
  - پشتیبانی از هر دو چیدمان **فارسی ویندوز (Legacy)** و **فارسی استاندارد (ISIRI 9147)** همراه با تشخیص خودکار از ویندوز
  - تغییر خودکار زبان کیبورد ویندوز بعد از اصلاح متن
  - نادیده گرفتن `Caps Lock` هنگام تبدیل به فارسی (مثلاً `SGHL` ← `سلام`)
- **ظاهر مدرن و دوزبانه:** قابلیت تغییر زبان رابط کاربری بین **فارسی** و **انگلیسی**، اجرای مخفی در کنار ساعت (با تک‌کلیک برای باز کردن تنظیمات)، اعلان کوتاه غیرمزاحم و قابلیت اجرا هنگام روشن شدن ویندوز.

### دانلود و نصب
از صفحه [**Releases**](https://github.com/AmirAzade/LangKeyFix/releases) یکی از دو نسخه زیر را دانلود کنید:
- **`LangKeyFix-Setup-x.y.z.exe`** *(پیشنهادی)* — نسخه نصبی استاندارد ویندوز
- **`LangKeyFix-Portable-x.y.z.exe`** — نسخه پرتابل تک‌فایل (بدون نیاز به نصب)

</div>

---

## Build from Source

Requires **.NET 10 SDK** on Windows:

```powershell
dotnet build -c Release
```
