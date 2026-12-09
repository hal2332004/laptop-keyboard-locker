using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace LaptopKeyboardLocker
{
    internal static class NativeInterception
    {
        private const string DllName = "interception.dll";

        public const int MaxKeyboard = 10;
        public const ushort FilterKeyNone = 0x0000;
        public const ushort FilterKeyAll = 0xFFFF;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int Predicate(int device);

        [StructLayout(LayoutKind.Sequential)]
        public struct KeyStroke
        {
            public ushort Code;
            public ushort State;
            public uint Information;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MouseStroke
        {
            public ushort State;
            public ushort Flags;
            public short Rolling;
            public int X;
            public int Y;
            public uint Information;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct Stroke
        {
            [FieldOffset(0)]
            public MouseStroke Mouse;

            [FieldOffset(0)]
            public KeyStroke Key;
        }

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr interception_create_context();

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void interception_destroy_context(IntPtr context);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void interception_set_filter(IntPtr context, Predicate predicate, ushort filter);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern int interception_wait_with_timeout(IntPtr context, uint milliseconds);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern int interception_receive(IntPtr context, int device, ref Stroke stroke, uint nstroke);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern int interception_send(IntPtr context, int device, ref Stroke stroke, uint nstroke);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern uint interception_get_hardware_id(IntPtr context, int device, byte[] hardwareIdBuffer, uint bufferSize);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern int interception_is_keyboard(int device);
    }

    internal static class NativeWin32
    {
        public const int WmHotkey = 0x0312;
        public const uint ModAlt = 0x0001;
        public const uint ModControl = 0x0002;
        public const uint ModNoRepeat = 0x4000;
        public const uint VkF12 = 0x7B;

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool DestroyIcon(IntPtr hIcon);
    }

    internal sealed class KeyboardDeviceInfo
    {
        public int DeviceId { get; set; }
        public string HardwareId { get; set; }
        public bool IsInternal { get; set; }
    }

    internal sealed class HotkeyWindow : Form
    {
        public event EventHandler HotkeyPressed;
        private const int HotkeyId = 0x4C4B; // "LK"
        public bool HotkeyRegistered { get; private set; }

        public HotkeyWindow()
        {
            ShowInTaskbar = false;
            WindowState = FormWindowState.Minimized;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Opacity = 0;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            HotkeyRegistered = NativeWin32.RegisterHotKey(
                Handle,
                HotkeyId,
                NativeWin32.ModControl | NativeWin32.ModAlt | NativeWin32.ModNoRepeat,
                NativeWin32.VkF12
            );
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeWin32.WmHotkey && m.WParam.ToInt32() == HotkeyId)
            {
                EventHandler handler = HotkeyPressed;
                if (handler != null)
                {
                    handler(this, EventArgs.Empty);
                }
            }
            base.WndProc(ref m);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (HotkeyRegistered)
            {
                NativeWin32.UnregisterHotKey(Handle, HotkeyId);
                HotkeyRegistered = false;
            }
            base.OnHandleDestroyed(e);
        }
    }

    internal sealed class TrayAppContext : ApplicationContext
    {
        private readonly NotifyIcon _trayIcon;
        private readonly ToolStripMenuItem _statusItem;
        private readonly ToolStripMenuItem _toggleItem;
        private readonly HotkeyWindow _hotkeyWindow;
        private readonly Icon _unlockedIcon;
        private readonly Icon _lockedIcon;

        private readonly object _stateLock = new object();
        private volatile bool _desiredLocked;
        private volatile bool _exiting;
        private bool _appliedLocked;

        private readonly Thread _workerThread;
        private readonly IntPtr _interceptionContext;
        private readonly List<KeyboardDeviceInfo> _detectedKeyboards = new List<KeyboardDeviceInfo>();
        private readonly HashSet<int> _internalDeviceIds = new HashSet<int>();

        // Keep delegates rooted so GC never collects them while native driver holds pointers.
        private readonly NativeInterception.Predicate _allKeyboardsPredicate;
        private readonly NativeInterception.Predicate _internalKeyboardsPredicate;

        public TrayAppContext(bool startLocked)
        {
            _allKeyboardsPredicate = IsAnyKeyboard;
            _internalKeyboardsPredicate = IsInternalKeyboard;

            _interceptionContext = NativeInterception.interception_create_context();
            if (_interceptionContext == IntPtr.Zero)
            {
                MessageBox.Show(
                    "Không thể kết nối tới Interception driver.\n\n" +
                    "Nguyên nhân thường gặp:\n" +
                    "1. Bạn chưa chạy file '1-Cai-Dat-Driver.bat' với quyền Administrator.\n" +
                    "2. Bạn vừa cài driver xong nhưng chưa khởi động lại Windows 1 lần đầu.\n" +
                    "3. Memory Integrity (Core Isolation) trong Windows Security đang chặn driver.\n\n" +
                    "Hãy chạy '1-Cai-Dat-Driver.bat' và khởi động lại máy 1 lần.",
                    "Laptop Keyboard Locker",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                Environment.Exit(1);
                return;
            }

            RefreshDetectedKeyboards();

            _unlockedIcon = CreateStatusIcon(false);
            _lockedIcon = CreateStatusIcon(true);

            _statusItem = new ToolStripMenuItem("Trạng thái: Đang kiểm tra...") { Enabled = false };
            _toggleItem = new ToolStripMenuItem("Khóa bàn phím laptop (Ctrl+Alt+F12)", null, OnToggleClick);
            var refreshItem = new ToolStripMenuItem("Quét lại danh sách bàn phím", null, OnRefreshClick);
            var devicesItem = new ToolStripMenuItem("Xem bàn phím đã phát hiện...", null, OnShowDevicesClick);
            var exitItem = new ToolStripMenuItem("Thoát (Mở lại bàn phím laptop)", null, OnExitClick);

            var menu = new ContextMenuStrip();
            menu.Items.Add(_statusItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_toggleItem);
            menu.Items.Add(devicesItem);
            menu.Items.Add(refreshItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(exitItem);

            _trayIcon = new NotifyIcon
            {
                ContextMenuStrip = menu,
                Visible = true,
                Icon = _unlockedIcon,
                Text = "Laptop Keyboard Locker"
            };
            _trayIcon.DoubleClick += OnToggleClick;

            _hotkeyWindow = new HotkeyWindow();
            var unusedHandle = _hotkeyWindow.Handle; // Force handle creation on UI thread
            _hotkeyWindow.HotkeyPressed += OnToggleClick;

            _desiredLocked = startLocked && _internalDeviceIds.Count > 0;
            _appliedLocked = false;

            _workerThread = new Thread(InterceptionLoop)
            {
                IsBackground = true,
                Name = "InterceptionWorker"
            };
            _workerThread.Start();

            UpdateUiState(showBalloon: false);

            if (_internalDeviceIds.Count == 0)
            {
                _trayIcon.ShowBalloonTip(
                    4000,
                    "Chưa tìm thấy bàn phím ACPI nội bộ",
                    "Bấm chuột phải vào icon để kiểm tra danh sách bàn phím đã phát hiện.",
                    ToolTipIcon.Warning
                );
            }
            else if (!_hotkeyWindow.HotkeyRegistered)
            {
                _trayIcon.ShowBalloonTip(
                    3500,
                    "Laptop Keyboard Locker đang chạy",
                    "Phím tắt Ctrl+Alt+F12 đang bị app khác dùng; bạn hãy click đúp icon khay hệ thống để bật/tắt.",
                    ToolTipIcon.Info
                );
            }
        }

        private int IsAnyKeyboard(int device)
        {
            return NativeInterception.interception_is_keyboard(device);
        }

        private int IsInternalKeyboard(int device)
        {
            lock (_stateLock)
            {
                return _internalDeviceIds.Contains(device) ? 1 : 0;
            }
        }

        private void RefreshDetectedKeyboards()
        {
            var found = new List<KeyboardDeviceInfo>();
            var internalIds = new HashSet<int>();
            byte[] buffer = new byte[1024];

            for (int dev = 1; dev <= NativeInterception.MaxKeyboard; dev++)
            {
                Array.Clear(buffer, 0, buffer.Length);
                uint bytes = NativeInterception.interception_get_hardware_id(_interceptionContext, dev, buffer, (uint)buffer.Length);
                if (bytes == 0)
                {
                    continue;
                }

                int byteCount = (int)Math.Min(bytes, (uint)buffer.Length);
                string hwid = Encoding.Unicode.GetString(buffer, 0, byteCount).TrimEnd('\0');
                if (string.IsNullOrWhiteSpace(hwid))
                {
                    continue;
                }

                bool isInternal = hwid.StartsWith("ACPI\\", StringComparison.OrdinalIgnoreCase);
                found.Add(new KeyboardDeviceInfo
                {
                    DeviceId = dev,
                    HardwareId = hwid,
                    IsInternal = isInternal
                });

                if (isInternal)
                {
                    internalIds.Add(dev);
                }
            }

            lock (_stateLock)
            {
                _detectedKeyboards.Clear();
                _detectedKeyboards.AddRange(found);
                _internalDeviceIds.Clear();
                foreach (int id in internalIds)
                {
                    _internalDeviceIds.Add(id);
                }
            }
        }

        private void InterceptionLoop()
        {
            NativeInterception.Stroke stroke = new NativeInterception.Stroke();

            try
            {
                while (!_exiting)
                {
                    bool targetLocked = _desiredLocked;
                    if (targetLocked != _appliedLocked)
                    {
                        if (targetLocked)
                        {
                            NativeInterception.interception_set_filter(
                                _interceptionContext,
                                _internalKeyboardsPredicate,
                                NativeInterception.FilterKeyAll
                            );
                        }
                        else
                        {
                            NativeInterception.interception_set_filter(
                                _interceptionContext,
                                _allKeyboardsPredicate,
                                NativeInterception.FilterKeyNone
                            );
                        }
                        _appliedLocked = targetLocked;
                    }

                    int device = NativeInterception.interception_wait_with_timeout(_interceptionContext, 100);
                    if (device <= 0)
                    {
                        continue;
                    }

                    while (NativeInterception.interception_receive(_interceptionContext, device, ref stroke, 1) > 0)
                    {
                        // Drop strokes only from internal ACPI keyboard while locked; forward everything else.
                        if (_appliedLocked && IsInternalKeyboard(device) != 0)
                        {
                            continue;
                        }

                        NativeInterception.interception_send(_interceptionContext, device, ref stroke, 1);
                    }
                }
            }
            finally
            {
                if (_interceptionContext != IntPtr.Zero)
                {
                    NativeInterception.interception_set_filter(
                        _interceptionContext,
                        _allKeyboardsPredicate,
                        NativeInterception.FilterKeyNone
                    );
                    NativeInterception.interception_destroy_context(_interceptionContext);
                }
            }
        }

        private void OnToggleClick(object sender, EventArgs e)
        {
            if (!_desiredLocked)
            {
                RefreshDetectedKeyboards();
                if (_internalDeviceIds.Count == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy bàn phím laptop chuẩn ACPI\\... để khóa.\n" +
                        "Hãy kiểm tra mục 'Xem bàn phím đã phát hiện...' trong menu.",
                        "Laptop Keyboard Locker",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }
            }

            _desiredLocked = !_desiredLocked;
            UpdateUiState(showBalloon: true);
        }

        private void OnRefreshClick(object sender, EventArgs e)
        {
            RefreshDetectedKeyboards();
            if (_desiredLocked)
            {
                // Force re-application of filter if device list changed
                _appliedLocked = false;
            }
            OnShowDevicesClick(sender, e);
        }

        private void OnShowDevicesClick(object sender, EventArgs e)
        {
            List<KeyboardDeviceInfo> snapshot;
            lock (_stateLock)
            {
                snapshot = new List<KeyboardDeviceInfo>(_detectedKeyboards);
            }

            if (snapshot.Count == 0)
            {
                MessageBox.Show(
                    "Chưa phát hiện thiết bị bàn phím nào qua Interception.\n" +
                    "Hãy thử nhấn 1 phím bất kỳ rồi bấm 'Quét lại danh sách bàn phím'.",
                    "Thiết bị bàn phím",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine("Danh sách bàn phím đang nhận diện (USB / Bluetooth / Touchpad được giữ nguyên):");
            sb.AppendLine();
            foreach (var kb in snapshot)
            {
                string tag = kb.IsInternal ? "[NỘI BỘ - SẼ KHÓA]" : "[NGOẠI VI - GIỮ NGUYÊN]";
                sb.AppendFormat("• Slot #{0}: {1}\n  {2}\n\n", kb.DeviceId, kb.HardwareId, tag);
            }

            MessageBox.Show(sb.ToString().TrimEnd(), "Thiết bị bàn phím đang kết nối", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OnExitClick(object sender, EventArgs e)
        {
            _desiredLocked = false;
            _exiting = true;
            _workerThread.Join(1000);

            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            _hotkeyWindow.Dispose();
            _unlockedIcon.Dispose();
            _lockedIcon.Dispose();

            ExitThread();
        }

        private void UpdateUiState(bool showBalloon)
        {
            bool locked = _desiredLocked;
            string hotkeyText = _hotkeyWindow.HotkeyRegistered ? "Ctrl+Alt+F12" : "Click đúp icon";

            _trayIcon.Icon = locked ? _lockedIcon : _unlockedIcon;
            _trayIcon.Text = locked
                ? "Bàn phím laptop: ĐÃ KHÓA (" + hotkeyText + ")"
                : "Bàn phím laptop: ĐANG BẬT (" + hotkeyText + ")";

            _statusItem.Text = locked
                ? "Trạng thái: ĐÃ KHÓA bàn phím laptop"
                : "Trạng thái: Bàn phím laptop ĐANG BẬT";

            _toggleItem.Text = locked
                ? "Mở lại bàn phím laptop (Ctrl+Alt+F12)"
                : "Khóa bàn phím laptop (Ctrl+Alt+F12)";

            if (showBalloon)
            {
                _trayIcon.ShowBalloonTip(
                    2000,
                    locked ? "Đã khóa bàn phím laptop" : "Đã bật lại bàn phím laptop",
                    locked
                        ? "Bàn phím USB bên ngoài & touchpad vẫn hoạt động bình thường. Nhấn Ctrl+Alt+F12 để mở lại."
                        : "Bàn phím tích hợp của laptop đã hoạt động trở lại (không cần restart).",
                    ToolTipIcon.Info
                );
            }
        }

        private static Icon CreateStatusIcon(bool locked)
        {
            using (var bmp = new Bitmap(32, 32))
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                Color bg = locked ? Color.FromArgb(211, 47, 47) : Color.FromArgb(46, 125, 50);
                using (var brush = new SolidBrush(bg))
                {
                    g.FillEllipse(brush, 1, 1, 30, 30);
                }

                // Minimal keyboard glyph inside circle
                using (var pen = new Pen(Color.White, 2f))
                {
                    g.DrawRectangle(pen, 7, 10, 18, 12);
                }

                using (var whiteBrush = new SolidBrush(Color.White))
                {
                    for (int x = 9; x <= 21; x += 4)
                    {
                        g.FillRectangle(whiteBrush, x, 13, 2, 2);
                        g.FillRectangle(whiteBrush, x, 16, 2, 2);
                    }
                    g.FillRectangle(whiteBrush, 11, 19, 10, 2);
                }

                if (locked)
                {
                    using (var slashPen = new Pen(Color.FromArgb(255, 235, 59), 3f))
                    {
                        g.DrawLine(slashPen, 6, 26, 26, 6);
                    }
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (var tempIcon = Icon.FromHandle(hIcon))
                    {
                        return (Icon)tempIcon.Clone();
                    }
                }
                finally
                {
                    NativeWin32.DestroyIcon(hIcon);
                }
            }
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            bool createdNew;
            using (var mutex = new Mutex(true, @"Local\LaptopKeyboardLocker_SingleInstance", out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show(
                        "Laptop Keyboard Locker đang chạy ở khay hệ thống (góc phải thanh Taskbar).",
                        "Laptop Keyboard Locker",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                string exeDir = AppDomain.CurrentDomain.BaseDirectory;
                string dllPath = Path.Combine(exeDir, "interception.dll");
                if (!File.Exists(dllPath))
                {
                    MessageBox.Show(
                        "Thiếu file 'interception.dll' trong thư mục:\n" + exeDir + "\n\n" +
                        "Hãy chạy '1-Cai-Dat-Driver.bat' trước để tải thư viện và cài đặt Interception driver.",
                        "Laptop Keyboard Locker",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                bool startLocked = false;
                foreach (string arg in args)
                {
                    if (string.Equals(arg, "--lock", StringComparison.OrdinalIgnoreCase))
                    {
                        startLocked = true;
                    }
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new TrayAppContext(startLocked));
            }
        }
    }
}
