# Laptop Keyboard Locker

> **EN:** A lightweight Windows 11 system tray utility to **temporarily disable your laptop's built-in keyboard on the fly without rebooting**, while keeping external USB/Bluetooth keyboards, touchpads, mice, and other peripherals fully active.
>
> **VI:** Công cụ chạy gọn ở khay hệ thống (System Tray) trên Windows 11 giúp **tạm thời vô hiệu hóa bàn phím tích hợp của laptop tức thì không cần khởi động lại máy**, đồng thời giữ nguyên hoạt động của bàn phím rời USB/Bluetooth, touchpad, chuột và các thiết bị ngoại vi khác.

---

## The Problem / Vấn đề gặp phải

**EN:** On most Windows laptops (such as Dell, HP, Lenovo, etc.), the built-in keyboard connects via an internal PS/2 controller (`ACPI\...` / `i8042prt`). Because Windows treats PS/2 as a legacy non-PnP device:
- **Device Manager** often grays out *Disable device* for the built-in keyboard.
- Disabling it via `pnputil`, `devcon`, or modifying `i8042prt` in the registry **forces a full Windows restart** every time you want to turn it off—and another restart to turn it back on.

**Laptop Keyboard Locker** solves this by using the **Interception** kernel filter driver to intercept and drop keystrokes **only** from the internal `ACPI\...` keyboard in real time. Once the driver is installed (a one-time setup), you can toggle your laptop keyboard **ON or OFF instantly with zero reboots**.

**VI:** Trên đa số laptop Windows (như Dell, HP, Lenovo...), bàn phím tích hợp dùng chuẩn PS/2 nội bộ (`ACPI\...` / `i8042prt`). Do Windows xem PS/2 là thiết bị legacy không hỗ trợ ngắt nóng (non-PnP):
- Trong **Device Manager**, tùy chọn *Disable device* thường bị ẩn.
- Nếu tắt bằng `pnputil`, `devcon` hoặc chỉnh `i8042prt` trong Registry, bạn **bắt buộc phải khởi động lại Windows** mỗi lần tắt và mỗi lần bật lại.

**Laptop Keyboard Locker** giải quyết triệt để bằng **Interception filter driver**, chỉ chặn gói tin phím từ bàn phím nội bộ `ACPI\...` theo thời gian thực. Sau khi cài driver 1 lần đầu, bạn có thể **bật/tắt bàn phím laptop bất kỳ lúc nào mà không cần restart Windows**.

---

## Common Use Cases / Các trường hợp sử dụng

1. **Limited Desk Space *(Primary Use Case)* / Không gian bàn làm việc hạn chế *(Use case chính)***
   - **EN:** Place a mechanical or external keyboard directly on top of your laptop's built-in keyboard to save desk space without triggering accidental keypresses underneath.
   - **VI:** Đặt bàn phím cơ hoặc bàn phím rời trực tiếp lên trên bàn phím laptop để tiết kiệm diện tích mà không lo vô tình nhấn nhầm phím bên dưới.

   ![Limited Desk Space](photos/Limited%20Desk%20Space.png)

2. **Preventing Accidental Keypresses by Children / Tránh trẻ em vô tình nhấn phím**
   - **EN:** Lock the built-in keyboard while kids watch YouTube or cartoons so they cannot accidentally exit videos, close tabs, or trigger unintended shortcuts.
   - **VI:** Khi cho trẻ xem YouTube hoặc phim hoạt hình, khóa bàn phím để tránh trẻ nhấn nhầm, thoát video hoặc thực hiện thao tác ngoài ý muốn.

   ![Prevent Accidental Keystrokes](photos/Prevent%20Accidental%20Keystrokes.png)

3. **Cleaning the Laptop Keyboard / Vệ sinh bàn phím laptop**
   - **EN:** Temporarily lock the keyboard while wiping down dust or cleaning keys to avoid typing random characters or triggering unwanted actions.
   - **VI:** Tạm khóa bàn phím khi lau chùi để tránh phát sinh ký tự hoặc thao tác ngoài ý muốn.

   ![Keyboard Cleaning](photos/Keyboard%20Cleaning.png)

---

## Features / Tính năng nổi bật

- **Targets only the built-in keyboard / Chỉ khóa bàn phím laptop:** Automatically detects `ACPI\...` internal keyboards and leaves external USB keyboards, Bluetooth keyboards, touchpads, and mice untouched. *(Tự nhận diện bàn phím nội bộ `ACPI\...`, giữ nguyên bàn phím USB/Bluetooth, touchpad và chuột.)*
- **Instant toggle without rebooting / Bật-tắt tức thì không cần restart:**
  - Press **`Ctrl + Alt + F12`** (works from your external keyboard) / Nhấn **`Ctrl + Alt + F12`** trên bàn phím rời, **or / hoặc**
  - **Double-click** the System Tray icon (or right-click → *Khóa / Mở lại bàn phím laptop*) / **Click đúp** icon ở khay hệ thống.
- **Visual status indicator / Hiển thị trạng thái trực quan:** Green tray icon = active; Red crossed-out icon = locked. *(Icon xanh = đang bật; icon đỏ gạch chéo = đã khóa.)*
- **Built-in failsafe / An toàn khi thoát:** Exiting the app immediately restores the built-in keyboard. *(Thoát ứng dụng là bàn phím laptop tự hoạt động lại ngay.)*
- **Auto-lock CLI flag / Tự động khóa khi mở:** Run `LaptopKeyboardLocker.exe --lock` to start locked immediately.
- **Device inspector / Kiểm tra thiết bị:** Right-click tray icon → *Xem bàn phím đã phát hiện...* to inspect internal vs. external keyboard slots.

---

## Project Structure / Cấu trúc dự án

| File | Description (EN / VI) |
| :--- | :--- |
| `LaptopKeyboardLocker.cs` | C# source code for the System Tray utility / Mã nguồn C# của ứng dụng |
| `LaptopKeyboardLocker.exe` | Pre-built 64-bit Windows executable / File chạy Windows 64-bit biên dịch sẵn |
| `app.ico` | Multi-resolution application icon / Icon đa độ phân giải của ứng dụng |
| `build.bat` | Compiles `LaptopKeyboardLocker.cs` with built-in `csc.exe` / Script biên dịch lại file `.exe` |
| `1-Cai-Dat-Driver.bat` | Downloads & installs Interception driver (`v1.0.1`) as Admin / Tải và cài driver (cần 1 lần) |
| `2-Go-Driver.bat` | Uninstalls the Interception driver cleanly / Gỡ bỏ hoàn toàn driver |
| `setup-interception.ps1` | PowerShell helper for downloading `Interception.zip` & copying `interception.dll` |

---

## Getting Started / Hướng dẫn sử dụng

### 1. One-Time Driver Setup / Cài đặt driver (chỉ làm 1 lần đầu)
1. **EN:** Double-click **`1-Cai-Dat-Driver.bat`** and accept the Administrator (UAC) prompt.
   **VI:** Nhấp đúp **`1-Cai-Dat-Driver.bat`** và chọn **Yes** khi được hỏi quyền Administrator.
2. **EN:** **Restart Windows once** so the Interception filter driver loads.
   **VI:** **Khởi động lại Windows 1 lần duy nhất** để nạp driver lọc bàn phím.

### 2. Daily Usage / Sử dụng hằng ngày (không cần restart)
1. Run **`LaptopKeyboardLocker.exe`** (optionally with `--lock`).
2. Toggle anytime via **`Ctrl + Alt + F12`** or by **double-clicking the tray icon**.

### 3. Building from Source (Optional) / Tự biên dịch lại (tùy chọn)
No Visual Studio or external SDK is required — Windows 11 includes the C# compiler:
```bat
build.bat
```
*(Close `LaptopKeyboardLocker.exe` from the tray before rebuilding. / Thoát `LaptopKeyboardLocker.exe` trước khi chạy `build.bat`.)*

### 4. Uninstalling the Driver / Gỡ bỏ driver
Run **`2-Go-Driver.bat`** as Administrator and restart Windows once to completely remove the filter driver.
*(Chạy **`2-Go-Driver.bat`** với quyền Administrator rồi khởi động lại Windows 1 lần để gỡ sạch driver.)*

---

## Notes & Limitations / Lưu ý & Giới hạn

- **Hardware / Fn Hotkeys (e.g., Dell `F11`/`F12` Brightness) / Phím nóng phần cứng (ví dụ chỉnh độ sáng `F11`/`F12` trên Dell):**
  - **EN:** Some `Fn` actions are handled directly by the Embedded Controller (EC) / ACPI rather than the PS/2 keyboard driver. On Dell laptops, pressing **`Fn + Esc`** enables **Fn Lock**, routing `F1–F12` through the standard keyboard driver so they are blocked as well.
  - **VI:** Một số phím `Fn` (độ sáng, đèn bàn phím...) được chip EC/ACPI xử lý trực tiếp. Trên laptop Dell, nhấn **`Fn + Esc`** để bật **Fn Lock**, chuyển `F1–F12` về phím chuẩn để app chặn nốt.
- **Power Button / Nút nguồn:** Wired independently and never affected. *(Đi qua mạch nguồn riêng nên không bị khóa.)*
- **Windows Security & Anti-Cheat / Bảo mật & Anti-Cheat:**
  - **EN:** The Interception driver (`v1.0.1`) may be blocked if **Memory Integrity (Core Isolation / HVCI)** is enabled, and some kernel-level game anti-cheats (e.g., Riot Vanguard, FACEIT AC) forbid it. Uninstall with `2-Go-Driver.bat` if you no longer use this tool.
  - **VI:** Driver Interception có thể bị chặn nếu bật **Memory Integrity (HVCI)** và một số anti-cheat game cấp nhân (Riot Vanguard, FACEIT AC) không cho phép. Hãy chạy `2-Go-Driver.bat` để gỡ nếu không còn nhu cầu sử dụng.
