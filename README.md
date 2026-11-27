# LangKeyFix

**LangKeyFix** is a lightweight Windows utility that fixes text typed in the wrong keyboard layout (Persian ⇄ English) using customizable global shortcuts — for example, turning `sghl` into `سلام` or `;vnd` into `کردی`.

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

> **Note on Windows SmartScreen:** Because this open-source app is not signed with a paid code-signing certificate, Windows may show *"Windows protected your PC"* on first run. Click **More info → Run anyway** to proceed.

---

## معرفی (فارسی)

**LangKeyFix** یک ابزار سبک ویندوزی برای اصلاح سریع متن‌هایی است که با زبان اشتباه کیبورد تایپ شده‌اند (مثلاً تایپ `sghl` به جای `سلام` یا `of ]vh hdk;hv, ;vnd` به جای `خب چرا اینکارو کردی`).

### امکانات اصلی
- شورتکات‌های سراسری قابل تنظیم برای **اصلاح آخرین کلمه** (`Alt + Z`)، **اصلاح آخرین خط** (`Alt + X`) و **اصلاح کل متن** (`Alt + A`)
- **اصلاح پی‌درپی:** با زدن چند بار پشت‌سرهم شورتکات کلمه یا خط، به‌ترتیب کلمات یا خطوط قبلی هم اصلاح می‌شوند
- تشخیص خودکار متن انتخاب‌شده (Selection)، مدیریت خودکار `Caps Lock` و تشخیص خودکار چیدمان فارسی ویندوز
- رابط کاربری دوزبانه (**فارسی / انگلیسی**)، اجرای مخفی در کنار ساعت و قابلیت اجرا هنگام روشن شدن ویندوز

---

## Build from Source

Requires **.NET 10 SDK** on Windows:

```powershell
dotnet build -c Release
```
