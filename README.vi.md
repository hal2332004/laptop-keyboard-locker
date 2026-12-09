# Laptop Keyboard Locker

[English](README.md) | **Tiếng Việt**

Công cụ chạy gọn ở khay hệ thống (System Tray) trên Windows 11 giúp **tạm thời vô hiệu hóa bàn phím tích hợp của laptop tức thì không cần khởi động lại máy**, đồng thời giữ nguyên hoạt động của bàn phím rời USB/Bluetooth, touchpad, chuột và các thiết bị ngoại vi khác.

---

## Vấn đề gặp phải

Trên đa số laptop Windows (như Dell, HP, Lenovo...), bàn phím tích hợp kết nối qua bộ điều khiển PS/2 nội bộ (`ACPI\...` / `i8042prt`). Do Windows xem PS/2 là thiết bị legacy không hỗ trợ ngắt nóng (non-PnP):

- Trong **Device Manager**, tùy chọn *Disable device* cho bàn phím laptop thường bị ẩn.
- Nếu tắt bằng `pnputil`, `devcon` hoặc chỉnh `i8042prt` trong Registry, bạn **bắt buộc phải khởi động lại Windows** mỗi lần tắt và mỗi lần bật lại.

**Laptop Keyboard Locker** giải quyết triệt để vấn đề này bằng **Interception filter driver**, chỉ chặn gói tin phím từ bàn phím nội bộ `ACPI\...` theo thời gian thực. Sau khi cài driver 1 lần đầu, bạn có thể **bật/tắt bàn phím laptop bất kỳ lúc nào mà không cần restart Windows**.

---

## Các trường hợp sử dụng

1. **Không gian bàn làm việc hạn chế *(Use case chính)*:** Đặt bàn phím cơ hoặc bàn phím rời trực tiếp lên trên bàn phím laptop để tiết kiệm diện tích, tránh việc vô tình nhấn phím laptop bên dưới.

   ![Không gian bàn làm việc hạn chế](photos/Limited%20Desk%20Space.png)

2. **Tránh trẻ em vô tình nhấn phím:** Khi cho trẻ xem YouTube hoặc phim hoạt hình, khóa bàn phím để tránh trẻ nhấn nhầm, thoát video hoặc thực hiện thao tác ngoài ý muốn.

   ![Tránh trẻ em vô tình nhấn phím](photos/Prevent%20Accidental%20Keystrokes.png)

3. **Vệ sinh bàn phím laptop:** Tạm khóa bàn phím khi lau chùi để tránh phát sinh ký tự hoặc thao tác ngoài ý muốn.

   ![Vệ sinh bàn phím laptop](photos/Keyboard%20Cleaning.png)

---

## Vì sao chọn dự án này?

- **Chỉ khóa bàn phím laptop (khác với các tool khóa chung):** Những công cụ phổ biến như `iwck` hay `Keyboard Lock` dùng hook toàn cục nên khóa *tất cả* bàn phím, bao gồm cả bàn phím rời USB. Dự án này chỉ lọc thiết bị nội bộ `ACPI\...` để bạn vẫn gõ bàn phím rời và dùng touchpad bình thường.
- **Mã nguồn minh bạch trong 1 file (không lo tải `.exe` lạ dính virus):** Toàn bộ ứng dụng nằm gọn trong 1 file C# dễ đọc (`LaptopKeyboardLocker.cs`), không kết nối mạng, không ghi log. Bạn có thể tự kiểm tra code và biên dịch trực tiếp bằng trình biên dịch `csc.exe` có sẵn trên Windows 11 qua `build.bat`, không cần tải file `.exe` trôi nổi trên mạng. *(Driver lọc gốc được tải trực tiếp từ release chính thức `oblitum/Interception` trên GitHub.)*
- **Dễ dàng tự custom:** Muốn đổi phím tắt, thêm hẹn giờ tự mở khóa, hoặc lọc thêm thiết bị khác chỉ cần sửa vài dòng trong `LaptopKeyboardLocker.cs` rồi chạy `build.bat` — không cần cài Visual Studio hay SDK nặng nề.

---

## Tính năng nổi bật

- **Chỉ khóa bàn phím laptop:** Tự động nhận diện bàn phím nội bộ chuẩn `ACPI\...`, giữ nguyên hoàn toàn bàn phím USB ngoài, bàn phím Bluetooth, touchpad và chuột.
- **Bật/tắt tức thì không cần restart:**
  - Nhấn **`Ctrl + Alt + F12`** (hoạt động ngay trên bàn phím rời), **hoặc**
  - **Click đúp** vào icon ở khay hệ thống (hoặc chuột phải → *Khóa / Mở lại bàn phím laptop*).
- **Hiển thị trạng thái trực quan:** Icon xanh = bàn phím laptop đang bật; Icon đỏ gạch chéo = bàn phím laptop đã khóa.
- **An toàn khi thoát:** Thoát ứng dụng là bàn phím laptop tự động hoạt động lại ngay lập tức.
- **Tự động khóa khi mở (`--lock`):** Chạy `LaptopKeyboardLocker.exe --lock` nếu muốn mở lên là khóa sẵn.
- **Kiểm tra thiết bị:** Chuột phải icon khay hệ thống → *Xem bàn phím đã phát hiện...* để kiểm tra thiết bị nào được đánh dấu nội bộ hay ngoại vi.

---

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

---

## Hướng dẫn sử dụng

### 1. Cài đặt driver (chỉ làm 1 lần đầu)
1. Nhấp đúp **`1-Cai-Dat-Driver.bat`** và chọn **Yes** khi Windows hỏi quyền Administrator.
2. **Khởi động lại Windows 1 lần duy nhất** để nạp driver lọc bàn phím.

### 2. Sử dụng hằng ngày (không cần restart)
1. Mở **`LaptopKeyboardLocker.exe`** (có thể thêm `--lock` nếu muốn khóa ngay khi mở).
2. Nhấn **`Ctrl + Alt + F12`** hoặc **click đúp icon khay hệ thống** để tắt/bật bàn phím laptop bất cứ lúc nào.

### 3. Tự biên dịch lại từ mã nguồn (tùy chọn)
Không cần cài Visual Studio hay SDK ngoài — Windows 11 đã có sẵn trình biên dịch C#:
```bat
build.bat
```
*(Thoát `LaptopKeyboardLocker.exe` ở khay hệ thống trước khi chạy `build.bat`.)*

### 4. Gỡ bỏ driver
Nếu không còn nhu cầu sử dụng, chạy **`2-Go-Driver.bat`** với quyền Administrator và khởi động lại Windows 1 lần để gỡ sạch driver.

---

## Lưu ý & Giới hạn

- **Phím nóng phần cứng / `Fn` (ví dụ chỉnh độ sáng `F11`/`F12` trên Dell):** Một số phím `Fn` (như độ sáng màn hình, đèn nền bàn phím) được chip Embedded Controller (EC) / ACPI xử lý trực tiếp chứ không đi qua driver PS/2. Trên laptop Dell, nhấn **`Fn + Esc`** để bật **Fn Lock**, chuyển hàng `F1–F12` về phím chuẩn để app chặn nốt.
- **Nút nguồn (Power button):** Đi qua mạch nguồn riêng nên không bị ảnh hưởng.
- **Bảo mật Windows & Anti-Cheat:**
  - Driver Interception (`v1.0.1`) có thể bị chặn nếu bật **Memory Integrity (Core Isolation / HVCI)** trong Windows Security, và một số phần mềm chống gian lận game cấp nhân (Riot Vanguard, FACEIT AC) không cho phép.
  - Do Interception hoạt động ở tầng kernel trong suốt thời gian cài đặt, hãy chạy `2-Go-Driver.bat` để gỡ nếu không còn dùng công cụ này.
