# Laptop Keyboard Locker

> Temporarily disable your laptop's built-in keyboard on Windows 11 without rebooting, while keeping external keyboards and touchpads active.  
> *Tạm thời vô hiệu hóa bàn phím tích hợp trên laptop Windows 11 không cần khởi động lại máy, giữ nguyên bàn phím rời và touchpad.*

*(Click a language below to expand or collapse / Bấm vào ngôn ngữ bên dưới để đóng hoặc mở)*

---

<details open>
<summary><strong>🇺🇸 English</strong></summary>

## The Problem

On most Windows laptops (such as Dell, HP, Lenovo, etc.), the built-in keyboard connects via an internal PS/2 controller (`ACPI\...` / `i8042prt`). Because Windows treats PS/2 as a legacy non-PnP device:

- **Device Manager** often grays out *Disable device* for the built-in keyboard.
- Disabling it via `pnputil`, `devcon`, or modifying `i8042prt` in the registry **forces a full Windows restart** every time you want to turn it off—and another restart to turn it back on.

**Laptop Keyboard Locker** solves this by using the **Interception** kernel filter driver to intercept and drop keystrokes **only** from the internal `ACPI\...` keyboard in real time. Once the driver is installed (a one-time setup), you can toggle your laptop keyboard **ON or OFF instantly with zero reboots**.

## Common Use Cases

1. **Limited Desk Space *(Primary Use Case)*:** Place a mechanical or external keyboard directly on top of your laptop's built-in keyboard to save desk space without triggering accidental keypresses underneath.

   ![Limited Desk Space](photos/Limited%20Desk%20Space.png)

2. **Preventing Accidental Keypresses by Children:** Lock the built-in keyboard while kids watch YouTube or cartoons so they cannot accidentally exit videos, close tabs, or trigger unintended shortcuts.

   ![Prevent Accidental Keystrokes](photos/Prevent%20Accidental%20Keystrokes.png)

3. **Cleaning the Laptop Keyboard:** Temporarily lock the keyboard while wiping down dust or cleaning keys to avoid typing random characters or triggering unwanted actions.

   ![Keyboard Cleaning](photos/Keyboard%20Cleaning.png)

## Why This Project?

- **Built-in keyboard only (unlike general lockers):** Tools like `iwck` or `Keyboard Lock` use global hooks that block *all* keyboards—including your external USB keyboard. This project filters only the internal `ACPI\...` device so you can keep typing on external keyboards and using your touchpad.
- **Transparent single-file source (no sketchy `.exe` downloads):** The entire application lives in one readable C# file (`LaptopKeyboardLocker.cs`) with no network calls or logging. You can inspect the code and compile a clean executable yourself using Windows 11's built-in `csc.exe` via `build.bat`, avoiding unverified `.exe` binaries from random websites. *(The required kernel filter driver is fetched directly from the official `oblitum/Interception` GitHub release.)*
- **Easy to customize:** Want a different hotkey, an auto-unlock timer, or extra device filtering? Edit a few lines in `LaptopKeyboardLocker.cs` and run `build.bat`—no Visual Studio or external SDK needed.

## Features

- **Targets only the built-in keyboard:** Automatically detects `ACPI\...` internal keyboards and leaves external USB keyboards, Bluetooth keyboards, touchpads, and mice untouched.
- **Instant toggle without rebooting:**
  - Press **`Ctrl + Alt + F12`** (works from your external keyboard), **or**
  - **Double-click** the System Tray icon (or right-click → *Khóa / Mở lại bàn phím laptop*).
- **Visual status indicator:** Green tray icon = laptop keyboard active; Red crossed-out icon = laptop keyboard locked.
- **Built-in failsafe:** Exiting the app immediately restores the built-in keyboard.
- **Auto-lock CLI flag:** Launch `LaptopKeyboardLocker.exe --lock` to start with the laptop keyboard locked immediately.
- **Device inspector:** Right-click the tray icon → *Xem bàn phím đã phát hiện...* to verify which keyboard slots are marked internal vs. external.

## Project Structure

| File | Purpose |
| :--- | :--- |
| `LaptopKeyboardLocker.cs` | C# source code for the System Tray utility |
| `LaptopKeyboardLocker.exe` | Pre-built 64-bit Windows executable (with embedded `app.ico`) |
| `app.ico` | Multi-resolution application icon |
| `build.bat` | Compiles `LaptopKeyboardLocker.cs` using the built-in .NET Framework 4 `csc.exe` |
| `1-Cai-Dat-Driver.bat` | Elevated launcher to download & install the Interception driver (`v1.0.1`) |
| `2-Go-Driver.bat` | Elevated launcher to cleanly uninstall the Interception driver |
| `setup-interception.ps1` | PowerShell helper that downloads `Interception.zip` and copies `interception.dll` (x64) |

## Getting Started

1. **One-Time Driver Setup:** Double-click **`1-Cai-Dat-Driver.bat`** (run as Administrator) and **restart Windows once**.
2. **Daily Usage (No Reboots Needed):** Run **`LaptopKeyboardLocker.exe`** (optionally with `--lock`). Toggle anytime via **`Ctrl + Alt + F12`** or by **double-clicking the tray icon**.
3. **Building from Source (Optional):** Close `LaptopKeyboardLocker.exe` from the tray and run `build.bat`.
4. **Uninstalling the Driver:** Run **`2-Go-Driver.bat`** as Administrator and restart Windows once.

## Notes & Limitations

- **Hardware / Fn Hotkeys (e.g., Dell `F11`/`F12` Brightness):** Some `Fn` actions are handled directly by the Embedded Controller (EC) / ACPI rather than the PS/2 keyboard driver. On Dell laptops, pressing **`Fn + Esc`** enables **Fn Lock**, which routes `F1–F12` through the standard keyboard driver so they are blocked as well.
- **Power Button:** Wired independently and never affected.
- **Windows Security & Anti-Cheat Compatibility:** The Interception driver (`v1.0.1`) may be blocked if **Memory Integrity (Core Isolation / HVCI)** is enabled, and some kernel-level game anti-cheats (e.g., Riot Vanguard, FACEIT AC) forbid it. Uninstall with `2-Go-Driver.bat` if you no longer use this utility.

</details>

<details>
<summary><strong>🇻🇳 Tiếng Việt (Bấm để mở / Click to expand)</strong></summary>

## Vấn đề gặp phải

Trên đa số laptop Windows (như Dell, HP, Lenovo...), bàn phím tích hợp kết nối qua bộ điều khiển PS/2 nội bộ (`ACPI\...` / `i8042prt`). Do Windows xem PS/2 là thiết bị legacy không hỗ trợ ngắt nóng (non-PnP):

- Trong **Device Manager**, tùy chọn *Disable device* cho bàn phím laptop thường bị ẩn.
- Nếu tắt bằng `pnputil`, `devcon` hoặc chỉnh `i8042prt` trong Registry, bạn **bắt buộc phải khởi động lại Windows** mỗi lần tắt và mỗi lần bật lại.

**Laptop Keyboard Locker** giải quyết triệt để vấn đề này bằng **Interception filter driver**, chỉ chặn gói tin phím từ bàn phím nội bộ `ACPI\...` theo thời gian thực. Sau khi cài driver 1 lần đầu, bạn có thể **bật/tắt bàn phím laptop bất kỳ lúc nào mà không cần restart Windows**.

## Các trường hợp sử dụng

1. **Không gian bàn làm việc hạn chế *(Use case chính)*:** Đặt bàn phím cơ hoặc bàn phím rời trực tiếp lên trên bàn phím laptop để tiết kiệm diện tích, tránh việc vô tình nhấn phím laptop bên dưới.

   ![Không gian bàn làm việc hạn chế](photos/Limited%20Desk%20Space.png)

2. **Tránh trẻ em vô tình nhấn phím:** Khi cho trẻ xem YouTube hoặc phim hoạt hình, khóa bàn phím để tránh trẻ nhấn nhầm, thoát video hoặc thực hiện thao tác ngoài ý muốn.

   ![Tránh trẻ em vô tình nhấn phím](photos/Prevent%20Accidental%20Keystrokes.png)

3. **Vệ sinh bàn phím laptop:** Tạm khóa bàn phím khi lau chùi để tránh phát sinh ký tự hoặc thao tác ngoài ý muốn.

   ![Vệ sinh bàn phím laptop](photos/Keyboard%20Cleaning.png)

## Vì sao chọn dự án này?

- **Chỉ khóa bàn phím laptop (khác với các tool khóa chung):** Những công cụ phổ biến như `iwck` hay `Keyboard Lock` dùng hook toàn cục nên khóa *tất cả* bàn phím, bao gồm cả bàn phím rời USB. Dự án này chỉ lọc thiết bị nội bộ `ACPI\...` để bạn vẫn gõ bàn phím rời và dùng touchpad bình thường.
- **Mã nguồn minh bạch trong 1 file (không lo tải `.exe` lạ dính virus):** Toàn bộ ứng dụng nằm gọn trong 1 file C# dễ đọc (`LaptopKeyboardLocker.cs`), không kết nối mạng, không ghi log. Bạn có thể tự kiểm tra code và biên dịch trực tiếp bằng trình biên dịch `csc.exe` có sẵn trên Windows 11 qua `build.bat`, không cần tải file `.exe` trôi nổi trên mạng. *(Driver lọc gốc được tải trực tiếp từ release chính thức `oblitum/Interception` trên GitHub.)*
- **Dễ dàng tự custom:** Muốn đổi phím tắt, thêm hẹn giờ tự mở khóa, hoặc lọc thêm thiết bị khác chỉ cần sửa vài dòng trong `LaptopKeyboardLocker.cs` rồi chạy `build.bat` — không cần cài Visual Studio hay SDK nặng nề.

## Tính năng nổi bật

- **Chỉ khóa bàn phím laptop:** Tự động nhận diện bàn phím nội bộ chuẩn `ACPI\...`, giữ nguyên hoàn toàn bàn phím USB ngoài, bàn phím Bluetooth, touchpad và chuột.
- **Bật/tắt tức thì không cần restart:**
  - Nhấn **`Ctrl + Alt + F12`** (hoạt động ngay trên bàn phím rời), **hoặc**
  - **Click đúp** vào icon ở khay hệ thống (hoặc chuột phải → *Khóa / Mở lại bàn phím laptop*).
- **Hiển thị trạng thái trực quan:** Icon xanh = bàn phím laptop đang bật; Icon đỏ gạch chéo = bàn phím laptop đã khóa.
- **An toàn khi thoát:** Thoát ứng dụng là bàn phím laptop tự động hoạt động lại ngay lập tức.
- **Tự động khóa khi mở (`--lock`):** Chạy `LaptopKeyboardLocker.exe --lock` nếu muốn mở lên là khóa sẵn.
- **Kiểm tra thiết bị:** Chuột phải icon khay hệ thống → *Xem bàn phím đã phát hiện...* để kiểm tra thiết bị nào được đánh dấu nội bộ hay ngoại vi.

## Cấu trúc dự án

| File | Mục đích |
| :--- | :--- |
| `LaptopKeyboardLocker.cs` | Mã nguồn C# của ứng dụng khay hệ thống |
| `LaptopKeyboardLocker.exe` | File chạy Windows 64-bit đã biên dịch sẵn (kèm icon `app.ico`) |
| `app.ico` | Icon đa độ phân giải của ứng dụng |
| `build.bat` | Biên dịch lại `LaptopKeyboardLocker.cs` bằng `csc.exe` có sẵn của Windows |
| `1-Cai-Dat-Driver.bat` | Tải và cài đặt Interception driver (`v1.0.1`) với quyền Administrator |
| `2-Go-Driver.bat` | Gỡ bỏ hoàn toàn Interception driver |
| `setup-interception.ps1` | Script PowerShell tải `Interception.zip` và chép `interception.dll` (x64) |

## Hướng dẫn sử dụng

1. **Cài đặt driver (1 lần đầu):** Nhấp đúp **`1-Cai-Dat-Driver.bat`** (quyền Administrator) rồi **khởi động lại Windows 1 lần duy nhất**.
2. **Sử dụng hằng ngày (không cần restart):** Mở **`LaptopKeyboardLocker.exe`** (có thể thêm `--lock`). Nhấn **`Ctrl + Alt + F12`** hoặc **click đúp icon khay hệ thống** để bật/tắt bất cứ lúc nào.
3. **Tự biên dịch lại (tùy chọn):** Thoát `LaptopKeyboardLocker.exe` ở khay hệ thống rồi chạy `build.bat`.
4. **Gỡ bỏ driver:** Chạy **`2-Go-Driver.bat`** với quyền Administrator và khởi động lại Windows 1 lần.

## Lưu ý & Giới hạn

- **Phím nóng phần cứng / `Fn` (ví dụ chỉnh độ sáng `F11`/`F12` trên Dell):** Một số phím `Fn` được chip EC/ACPI xử lý trực tiếp chứ không đi qua driver PS/2. Trên laptop Dell, nhấn **`Fn + Esc`** để bật **Fn Lock**, chuyển hàng `F1–F12` về phím chuẩn để app chặn nốt.
- **Nút nguồn (Power button):** Đi qua mạch nguồn riêng nên không bị ảnh hưởng.
- **Bảo mật Windows & Anti-Cheat:** Driver Interception (`v1.0.1`) có thể bị chặn nếu bật **Memory Integrity (Core Isolation / HVCI)**, và một số anti-cheat game cấp nhân (Riot Vanguard, FACEIT AC) không cho phép. Chạy `2-Go-Driver.bat` để gỡ nếu không còn nhu cầu sử dụng.

</details>
