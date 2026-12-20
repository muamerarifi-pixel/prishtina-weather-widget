using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

namespace PrishtinaWeather
{
    static class NativeMethods
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", SetLastError = true)]
        public static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        public const int GWLP_HWNDPARENT = -8;

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr GetParent(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("dwmapi.dll", PreserveSig = true)]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int attr, out RECT pvAttribute, int cbAttribute);

        public const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
        public const int SW_HIDE = 0;
        public const int SW_SHOWNOACTIVATE = 4;
        public const uint GW_HWNDPREV = 3;

        [DllImport("user32.dll")]
        public static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
        public delegate void WinEventDelegate(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime);

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern int GetClassName(IntPtr hWnd, System.Text.StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern IntPtr SetWinEventHook(uint eventMin, uint eventMax, IntPtr hmodWinEventProc, WinEventDelegate lpfnWinEventProc, uint idProcess, uint idThread, uint dwFlags);

        [DllImport("user32.dll")]
        public static extern bool UnhookWinEvent(IntPtr hWinEventHook);

        [StructLayout(LayoutKind.Sequential)]
        public struct MARGINS { public int Left, Right, Top, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        public struct AccentPolicy
        {
            public int AccentState;
            public int AccentFlags;
            public uint GradientColor;
            public int AnimationId;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct WindowCompositionAttributeData
        {
            public int Attribute;
            public IntPtr Data;
            public int SizeOfData;
        }

        [DllImport("user32.dll")]
        public static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);

        public const int WCA_ACCENT_POLICY = 19;
        public const int ACCENT_ENABLE_ACRYLICBLURBEHIND = 4;

        [DllImport("dwmapi.dll", PreserveSig = true)]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("dwmapi.dll", PreserveSig = true)]
        public static extern int DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS pMarInset);

        public const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        public const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        public const int DWMWCP_ROUND = 2;
        public const int DWMWA_SYSTEMBACKDROP_TYPE = 38;
        public const int DWMSBT_NONE = 1;
        public const int DWMSBT_MAINWINDOW = 2;       // Default Mica
        public const int DWMSBT_TRANSIENTWINDOW = 3;  // Frosted Acrylic Glass
        public const uint EVENT_SYSTEM_FOREGROUND = 0x0003;
        public const uint EVENT_OBJECT_SHOW = 0x8002;
        public const uint WINEVENT_OUTOFCONTEXT = 0x0000;

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr dpiContext);

        [DllImport("kernel32.dll")]
        public static extern bool SetProcessWorkingSetSize(IntPtr hProcess, IntPtr dwMinimumWorkingSetSize, IntPtr dwMaximumWorkingSetSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CloseHandle(IntPtr hObject);

        [DllImport("psapi.dll", SetLastError = true)]
        public static extern bool EmptyWorkingSet(IntPtr hProcess);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public class MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
            public MEMORYSTATUSEX() { dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX)); }
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern Microsoft.Win32.SafeHandles.SafeFileHandle CreateFile(
            string lpFileName, uint dwDesiredAccess, uint dwShareMode, IntPtr lpSecurityAttributes,
            uint dwCreationDisposition, uint dwFlagsAndAttributes, IntPtr hTemplateFile);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool DeviceIoControl(
            Microsoft.Win32.SafeHandles.SafeFileHandle hDevice, uint dwIoControlCode,
            byte[] lpInBuffer, uint nInBufferSize, byte[] lpOutBuffer, uint nOutBufferSize,
            out uint lpBytesReturned, IntPtr lpOverlapped);

        [DllImport("powrprof.dll", EntryPoint = "PowerSetActiveOverlayScheme")]
        public static extern uint PowerSetActiveOverlayScheme(ref Guid OverlaySchemeGuid);

        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEM_POWER_STATUS
        {
            public byte ACLineStatus; // 0 = Offline (Battery), 1 = Online (Plugged in)
            public byte BatteryFlag;
            public byte BatteryLifePercent;
            public byte SystemStatusFlag;
            public int BatteryLifeTime;
            public int BatteryFullLifeTime;
        }

        [DllImport("kernel32.dll")]
        public static extern bool GetSystemPowerStatus(out SYSTEM_POWER_STATUS sps);

        public static readonly IntPtr DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = new IntPtr(-4);
        public static readonly IntPtr HWND_TOP = IntPtr.Zero;
        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

        public const int GWL_STYLE = -16;
        public const int GWL_EXSTYLE = -20;
        public const int WS_CHILD = 0x40000000;
        public const int WS_POPUP = unchecked((int)0x80000000);
        public const int WS_SYSMENU = 0x00080000;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_NOACTIVATE = 0x08000000;

        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOZORDER = 0x0004;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_FRAMECHANGED = 0x0020;
        public const uint SWP_SHOWWINDOW = 0x0040;
    }

    public class HourPoint
    {
        public string Label;
        public double Temp;
        public int Code;
        public bool IsDay;
    }

    public class DayPoint
    {
        public string DayName;
        public double MinTemp;
        public double MaxTemp;
        public int Code;
    }

    public class PrayerEntry
    {
        public string Name;
        public DateTime Time;
    }

    public class PrayerSchedule
    {
        public DateTime Date;
        public List<PrayerEntry> Entries = new List<PrayerEntry>();
    }

    public class WeatherData
    {
        public double Temp;
        public double FeelsLike;
        public int Humidity;
        public double WindKmh;
        public int WeatherCode;
        public bool IsDay;
        public DateTime UpdatedAt;
        public List<HourPoint> NextHours = new List<HourPoint>();
        public List<DayPoint> Days = new List<DayPoint>();

        public string ConditionText { get { return WeatherHelper.GetConditionName(WeatherCode, IsDay); } }
    }

    static class WeatherHelper
    {
        private static readonly Dictionary<string, BitmapSource> _iconCache = new Dictionary<string, BitmapSource>();

        public static string GetConditionName(int code, bool isDay)
        {
            switch (code)
            {
                case 0: return "Kthjell\u00EBt";
                case 1: return "Kryesisht kthjell\u00EBt";
                case 2: return "Pjes\u00EBrisht vran\u00EBt";
                case 3: return "Vran\u00EBt";
                case 45:
                case 48: return "Mjegull";
                case 51:
                case 53:
                case 55: return "Shi i im\u00EBt";
                case 56:
                case 57: return "Shi me ngric\u00EB";
                case 61: return "Shi i leht\u00EB";
                case 63: return "Shi";
                case 65: return "Shi i dendur";
                case 66:
                case 67: return "Shi me ngric\u00EB";
                case 71: return "Bor\u00EB e leht\u00EB";
                case 73: return "Bor\u00EB";
                case 75: return "Bor\u00EB e dendur";
                case 77: return "Kok\u00EBrriza bore";
                case 80:
                case 81:
                case 82: return "Rrebeshe shiu";
                case 85:
                case 86: return "Rrebeshe bore";
                case 95: return "Stuhi";
                case 96:
                case 99: return "Stuhi e bresh\u00EBr";
                default: return "Vran\u00EBt";
            }
        }

        public static string GetAlbanianDayShort(DayOfWeek dow)
        {
            switch (dow)
            {
                case DayOfWeek.Monday:    return "H\u00EBn";
                case DayOfWeek.Tuesday:   return "Mar";
                case DayOfWeek.Wednesday: return "M\u00EBr";
                case DayOfWeek.Thursday:  return "Enj";
                case DayOfWeek.Friday:    return "Pre";
                case DayOfWeek.Saturday:  return "Sht";
                case DayOfWeek.Sunday:    return "Die";
                default:                  return "Dit\u00EB";
            }
        }

        public static string GetFluentIconFile(int code, bool isDay)
        {
            if (code == 0) return isDay ? "clear_day.png" : "clear_night.png";
            if (code == 1 || code == 2) return isDay ? "partly_day.png" : "partly_night.png";
            if (code == 3) return "cloudy.png";
            if (code == 45 || code == 48) return "fog.png";
            if (code >= 95) return "storm.png";
            if ((code >= 71 && code <= 77) || (code >= 85 && code <= 86)) return "snow.png";
            if ((code >= 51 && code <= 67) || (code >= 80 && code <= 82)) return "rain.png";
            return "cloudy.png";
        }

        public static BitmapSource GetFluentIcon(int code, bool isDay)
        {
            string file = GetFluentIconFile(code, isDay);
            BitmapSource cached;
            if (_iconCache.TryGetValue(file, out cached)) return cached;

            try
            {
                string path = Path.Combine(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "icons"), file);
                if (!File.Exists(path)) return null;

                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.DecodePixelWidth = 128;
                bmp.UriSource = new Uri(path, UriKind.Absolute);
                bmp.EndInit();
                bmp.Freeze();

                // Trim transparent margins for crisp, tight taskbar alignment
                var trimmed = TrimTransparent(bmp);
                _iconCache[file] = trimmed;
                return trimmed;
            }
            catch { return null; }
        }

        public static System.Drawing.Icon CreateTrayIcon(int code, bool isDay)
        {
            const int size = 32;
            using (var canvas = new System.Drawing.Bitmap(size, size, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
            {
                using (var g = System.Drawing.Graphics.FromImage(canvas))
                {
                    g.Clear(System.Drawing.Color.Transparent);
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                    g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;

                    bool drew = false;
                    try
                    {
                        string file = GetFluentIconFile(code, isDay);
                        string path = Path.Combine(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "icons"), file);
                        if (File.Exists(path))
                        {
                            using (var src = new System.Drawing.Bitmap(path))
                            {
                                int minX = src.Width, minY = src.Height, maxX = -1, maxY = -1;
                                for (int y = 0; y < src.Height; y++)
                                {
                                    for (int x = 0; x < src.Width; x++)
                                    {
                                        if (src.GetPixel(x, y).A > 16)
                                        {
                                            if (x < minX) minX = x;
                                            if (y < minY) minY = y;
                                            if (x > maxX) maxX = x;
                                            if (y > maxY) maxY = y;
                                        }
                                    }
                                }
                                System.Drawing.Rectangle srcRect = (maxX > minX && maxY > minY)
                                    ? new System.Drawing.Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1)
                                    : new System.Drawing.Rectangle(0, 0, src.Width, src.Height);

                                float maxDim = size - 4; // 28x28 max (2px padding)
                                float scale = Math.Min(maxDim / srcRect.Width, maxDim / srcRect.Height);
                                float dw = srcRect.Width * scale;
                                float dh = srcRect.Height * scale;
                                float dx = (size - dw) / 2f;
                                float dy = (size - dh) / 2f;

                                g.DrawImage(src, new System.Drawing.RectangleF(dx, dy, dw, dh), srcRect, System.Drawing.GraphicsUnit.Pixel);
                                drew = true;
                            }
                        }
                    }
                    catch { }

                    if (!drew)
                    {
                        using (var br = new System.Drawing.Drawing2D.LinearGradientBrush(
                            new System.Drawing.Rectangle(2, 2, size - 4, size - 4),
                            isDay ? System.Drawing.Color.FromArgb(255, 255, 206, 86) : System.Drawing.Color.FromArgb(255, 110, 175, 255),
                            isDay ? System.Drawing.Color.FromArgb(255, 249, 155, 38) : System.Drawing.Color.FromArgb(255, 72, 128, 224),
                            45f))
                        {
                            g.FillEllipse(br, 3, 3, size - 6, size - 6);
                        }
                    }
                }

                IntPtr hIcon = canvas.GetHicon();
                try
                {
                    using (var tmp = System.Drawing.Icon.FromHandle(hIcon))
                    {
                        return (System.Drawing.Icon)tmp.Clone();
                    }
                }
                finally
                {
                    NativeMethods.DestroyIcon(hIcon);
                }
            }
        }

        public static void PromoteTrayIconInWin11()
        {
            try
            {
                using (var root = Registry.CurrentUser.OpenSubKey(@"Control Panel\NotifyIconSettings", false))
                {
                    if (root == null) return;
                    foreach (string name in root.GetSubKeyNames())
                    {
                        try
                        {
                            string exePath = null;
                            using (var sub = root.OpenSubKey(name, false))
                            {
                                if (sub != null) exePath = sub.GetValue("ExecutablePath") as string;
                            }
                            if (!string.IsNullOrEmpty(exePath) &&
                                exePath.IndexOf("PrishtinaWeather.exe", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                using (var wSub = Registry.CurrentUser.OpenSubKey(@"Control Panel\NotifyIconSettings\" + name, true))
                                {
                                    if (wSub != null)
                                        wSub.SetValue("IsPromoted", 1, RegistryValueKind.DWord);
                                }
                            }
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }

        private static BitmapSource TrimTransparent(BitmapSource src)
        {
            var conv = new FormatConvertedBitmap(src, PixelFormats.Bgra32, null, 0);
            int w = conv.PixelWidth;
            int h = conv.PixelHeight;
            int stride = w * 4;
            byte[] px = new byte[h * stride];
            conv.CopyPixels(px, stride, 0);

            int minX = w, minY = h, maxX = 0, maxY = 0;
            for (int y = 0; y < h; y++)
            {
                int row = y * stride;
                for (int x = 0; x < w; x++)
                {
                    if (px[row + x * 4 + 3] > 16)
                    {
                        if (x < minX) minX = x;
                        if (y < minY) minY = y;
                        if (x > maxX) maxX = x;
                        if (y > maxY) maxY = y;
                    }
                }
            }
            if (maxX <= minX || maxY <= minY) return src;
            int cw = maxX - minX + 1;
            int ch = maxY - minY + 1;
            var cropped = new CroppedBitmap(conv, new Int32Rect(minX, minY, cw, ch));
            cropped.Freeze();
            return cropped;
        }

        public static bool IsTaskbarDark()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    if (key != null)
                    {
                        object val = key.GetValue("SystemUsesLightTheme");
                        if (val != null) return Convert.ToInt32(val) == 0;
                    }
                }
            }
            catch { }
            return true;
        }

        public static WeatherData FetchPrishtinaWeather()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string url = "https://api.open-meteo.com/v1/forecast?latitude=42.6629&longitude=21.1655" +
                         "&current=temperature_2m,apparent_temperature,relative_humidity_2m,weather_code,wind_speed_10m,is_day" +
                         "&hourly=temperature_2m,weather_code,is_day" +
                         "&daily=weather_code,temperature_2m_max,temperature_2m_min" +
                         "&timezone=Europe%2FBelgrade&forecast_days=5";

            using (var wc = new WebClient())
            {
                wc.Encoding = System.Text.Encoding.UTF8;
                wc.Headers.Add("User-Agent", "PrishtinaWeatherTaskbar/2.0");
                string json = wc.DownloadString(url);

                var ser = new JavaScriptSerializer();
                var root = ser.Deserialize<Dictionary<string, object>>(json);
                var cur = (Dictionary<string, object>)root["current"];

                var wd = new WeatherData
                {
                    Temp = Convert.ToDouble(cur["temperature_2m"]),
                    FeelsLike = Convert.ToDouble(cur["apparent_temperature"]),
                    Humidity = Convert.ToInt32(cur["relative_humidity_2m"]),
                    WindKmh = Convert.ToDouble(cur["wind_speed_10m"]),
                    WeatherCode = Convert.ToInt32(cur["weather_code"]),
                    IsDay = Convert.ToInt32(cur["is_day"]) == 1,
                    UpdatedAt = DateTime.Now
                };

                if (root.ContainsKey("hourly"))
                {
                    var hourly = (Dictionary<string, object>)root["hourly"];
                    var times = (IList)hourly["time"];
                    var temps = (IList)hourly["temperature_2m"];
                    var codes = (IList)hourly["weather_code"];
                    var days = (IList)hourly["is_day"];
                    DateTime now = DateTime.Now;
                    int added = 0;
                    for (int i = 0; i < times.Count && added < 24; i++)
                    {
                        DateTime t;
                        if (DateTime.TryParse(times[i].ToString(), out t) && t >= now.AddMinutes(-30))
                        {
                            wd.NextHours.Add(new HourPoint
                            {
                                Label = added == 0 ? "Tani" : t.ToString("HH:00"),
                                Temp = Convert.ToDouble(temps[i]),
                                Code = Convert.ToInt32(codes[i]),
                                IsDay = Convert.ToInt32(days[i]) == 1
                            });
                            added++;
                        }
                    }
                }

                if (root.ContainsKey("daily"))
                {
                    var daily = (Dictionary<string, object>)root["daily"];
                    var dTimes = (IList)daily["time"];
                    var dCodes = (IList)daily["weather_code"];
                    var dMax = (IList)daily["temperature_2m_max"];
                    var dMin = (IList)daily["temperature_2m_min"];
                    for (int i = 0; i < dTimes.Count && i < 5; i++)
                    {
                        DateTime dt;
                        string label = DateTime.TryParse(dTimes[i].ToString(), out dt)
                            ? (i == 0 ? "Sot" : GetAlbanianDayShort(dt.DayOfWeek))
                            : "Dit\u00EB";
                        wd.Days.Add(new DayPoint
                        {
                            DayName = label,
                            MinTemp = Convert.ToDouble(dMin[i]),
                            MaxTemp = Convert.ToDouble(dMax[i]),
                            Code = Convert.ToInt32(dCodes[i])
                        });
                    }
                }
                return wd;
            }
        }

        private static PrayerSchedule _cachedPrayers;

        public static PrayerSchedule FetchPrishtinaPrayers()
        {
            DateTime today = DateTime.Today;
            if (_cachedPrayers != null && _cachedPrayers.Date == today && _cachedPrayers.Entries.Count > 0)
                return _cachedPrayers;

            try
            {
                string localPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "takvimi_ks.json");
                string json = null;
                if (File.Exists(localPath))
                {
                    json = File.ReadAllText(localPath, System.Text.Encoding.UTF8);
                }
                else
                {
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    using (var wc = new WebClient())
                    {
                        wc.Encoding = System.Text.Encoding.UTF8;
                        wc.Headers.Add("User-Agent", "PrishtinaWeatherTaskbar/2.0");
                        json = wc.DownloadString("https://raw.githubusercontent.com/drilonjaha/kohet-e-namazit-kosove-json/main/kosovo-prayer-times.min.json");
                        try { File.WriteAllText(localPath, json, System.Text.Encoding.UTF8); } catch { }
                    }
                }

                if (!string.IsNullOrEmpty(json))
                {
                    var ser = new JavaScriptSerializer { MaxJsonLength = 8 * 1024 * 1024 };
                    var root = ser.Deserialize<Dictionary<string, object>>(json);
                    var allMonths = (Dictionary<string, object>)root["prayer_times"];
                    string monthName = today.ToString("MMMM", System.Globalization.CultureInfo.InvariantCulture);
                    if (allMonths.ContainsKey(monthName))
                    {
                        var daysList = (IList)allMonths[monthName];
                        Dictionary<string, object> row = null;
                        foreach (Dictionary<string, object> d in daysList)
                        {
                            if (Convert.ToInt32(d["day"]) == today.Day) { row = d; break; }
                        }
                        if (row != null)
                        {
                            var sched = new PrayerSchedule { Date = today };
                            Action<string, string> addKey = (key, label) =>
                            {
                                if (!row.ContainsKey(key)) return;
                                string raw = (row[key] ?? "").ToString().Trim();
                                TimeSpan ts;
                                if (TimeSpan.TryParse(raw, out ts))
                                    sched.Entries.Add(new PrayerEntry { Name = label, Time = today.Add(ts) });
                            };

                            addKey("imsak", "Imsaku");
                            addKey("fajr", "Sabahu");
                            addKey("sunrise", "Lindja");
                            addKey("dhuhr", "Hyrja e drek\u00EBs");
                            // Official BIK Kosovo fixed Dreka time (12:00 CET winter / 13:00 CEST summer)
                            int drekaHour = TimeZoneInfo.Local.IsDaylightSavingTime(today) ? 13 : 12;
                            sched.Entries.Add(new PrayerEntry { Name = "Dreka", Time = today.AddHours(drekaHour) });
                            addKey("asr", "Ikindia");
                            addKey("maghrib", "Akshami");
                            addKey("isha", "Jacia");

                            if (sched.Entries.Count > 0)
                            {
                                _cachedPrayers = sched;
                                return sched;
                            }
                        }
                    }
                }
            }
            catch { }
            return _cachedPrayers;
        }

        public static int GetNextPrayerInfo(PrayerSchedule sched, out string badgeText)
        {
            badgeText = "";
            if (sched == null || sched.Entries.Count == 0) return -1;

            DateTime now = DateTime.Now;
            int nextIdx = -1;
            for (int i = 0; i < sched.Entries.Count; i++)
            {
                if (sched.Entries[i].Time > now) { nextIdx = i; break; }
            }
            DateTime targetTime;
            string targetName;
            if (nextIdx >= 0)
            {
                targetName = sched.Entries[nextIdx].Name;
                targetTime = sched.Entries[nextIdx].Time;
            }
            else
            {
                nextIdx = 0;
                targetName = sched.Entries[0].Name;
                targetTime = sched.Entries[0].Time.AddDays(1);
            }

            TimeSpan diff = targetTime - now;
            int totalMins = (int)Math.Ceiling(diff.TotalMinutes);
            if (totalMins < 1) totalMins = 1;
            int h = totalMins / 60;
            int m = totalMins % 60;
            string cd = h > 0 ? string.Format("pas {0}h {1}m", h, m) : string.Format("pas {0}m", m);
            badgeText = string.Format("{0} \u00B7 {1}", targetName, cd);
            return nextIdx;
        }

        public static void TrimMemory()
        {
            try
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                NativeMethods.SetProcessWorkingSetSize(System.Diagnostics.Process.GetCurrentProcess().Handle, new IntPtr(-1), new IntPtr(-1));
            }
            catch { }
        }

        public static void ApplyWin11Typography(DependencyObject target)
        {
            TextOptions.SetTextFormattingMode(target, TextFormattingMode.Display);
            TextOptions.SetTextRenderingMode(target, TextRenderingMode.ClearType);
            Typography.SetNumeralAlignment(target, FontNumeralAlignment.Tabular);
            Typography.SetStylisticSet1(target, true);
        }

        private static readonly string ModeStatePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PrishtinaWeather", "preferred_mode.txt");

        public static int GetPreferredMode()
        {
            try
            {
                if (File.Exists(ModeStatePath))
                {
                    int val;
                    if (int.TryParse(File.ReadAllText(ModeStatePath).Trim(), out val) && (val == 0 || val == 1 || val == 2))
                        return val;
                }
            }
            catch { }
            return 1; // Default: Whisper Mode
        }

        public static void SavePreferredMode(int asusMode)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ModeStatePath));
                File.WriteAllText(ModeStatePath, asusMode.ToString());
            }
            catch { }
        }

        // ASUS VivoBook S5402ZA Direct Hardware Fan & Power Mode Control (0=Standard, 1=Whisper, 2=Performance)
        public static int GetAsusFanMode()
        {
            try
            {
                using (var h = NativeMethods.CreateFile(@"\\.\ATKACPI", 0xC0000000, 3, IntPtr.Zero, 3, 0, IntPtr.Zero))
                {
                    if (h.IsInvalid) return GetPreferredMode();
                    byte[] inBuf = new byte[12];
                    BitConverter.GetBytes((uint)0x53545344).CopyTo(inBuf, 0); // "DSTS"
                    BitConverter.GetBytes((uint)4).CopyTo(inBuf, 4);
                    BitConverter.GetBytes((uint)0x00110019).CopyTo(inBuf, 8);
                    byte[] outBuf = new byte[16];
                    uint ret = 0;
                    if (!NativeMethods.DeviceIoControl(h, 0x0022240C, inBuf, 12, outBuf, 16, out ret, IntPtr.Zero)) return GetPreferredMode();
                    return (int)(BitConverter.ToUInt32(outBuf, 0) & 0xFF);
                }
            }
            catch { return GetPreferredMode(); }
        }

        public static bool IsPluggedIn()
        {
            NativeMethods.SYSTEM_POWER_STATUS sps;
            if (NativeMethods.GetSystemPowerStatus(out sps))
            {
                return sps.ACLineStatus == 1;
            }
            return false;
        }

        public static void ApplyOverlayForMode(int asusMode)
        {
            try
            {
                bool onAc = IsPluggedIn();
                Guid bestPerf = new Guid("ded574b5-45a0-4f42-8737-46345c09c238"); // Best Performance
                Guid balanced = new Guid("00000000-0000-0000-0000-000000000000"); // Balanced

                Guid overlay;
                if (asusMode == 1)
                {
                    // User preference for Whisper Mode: Plugged in = Best Performance, On battery = Balanced
                    overlay = onAc ? bestPerf : balanced;
                }
                else if (asusMode == 0)
                {
                    // Standard Mode: Balanced on both AC & Battery (keeps Intel EPP cool & responsive)
                    overlay = balanced;
                }
                else
                {
                    // Performance Mode: Best Performance on both AC & Battery
                    overlay = bestPerf;
                }
                NativeMethods.PowerSetActiveOverlayScheme(ref overlay);
            }
            catch { }
        }

        public static void SetAsusFanOnly(int asusMode)
        {
            // 1 = Whisper, 0 = Standard, 2 = Performance (Max Fan)
            try
            {
                using (var h = NativeMethods.CreateFile(@"\\.\ATKACPI", 0xC0000000, 3, IntPtr.Zero, 3, 0, IntPtr.Zero))
                {
                    if (!h.IsInvalid)
                    {
                        byte[] inBuf = new byte[16];
                        BitConverter.GetBytes((uint)0x53564544).CopyTo(inBuf, 0); // "DEVS"
                        BitConverter.GetBytes((uint)8).CopyTo(inBuf, 4);
                        BitConverter.GetBytes((uint)0x00110019).CopyTo(inBuf, 8);
                        BitConverter.GetBytes((uint)asusMode).CopyTo(inBuf, 12);
                        byte[] outBuf = new byte[16];
                        uint ret = 0;
                        NativeMethods.DeviceIoControl(h, 0x0022240C, inBuf, 16, outBuf, 16, out ret, IntPtr.Zero);
                    }
                }
            }
            catch { }
        }

        public static void SetPowerAndFanMode(int asusMode, bool skipAsusFanIoctl = false)
        {
            // 1 = Whisper, 0 = Standard, 2 = Performance
            if (!skipAsusFanIoctl) SetAsusFanOnly(asusMode);

            ApplyOverlayForMode(asusMode);

            // Re-apply overlay after 600ms (in case ASUSOptimization resets it) + update powercfg asynchronously
            Task.Run(() =>
            {
                try
                {
                    Thread.Sleep(600);
                    ApplyOverlayForMode(asusMode);

                    int acMax = asusMode == 2 ? 100 : 99;
                    int dcMax = asusMode == 2 ? 100 : 99;
                    int coolPol = asusMode == 1 ? 0 : 1; // 0=Passive, 1=Active
                    int boostMode = asusMode == 2 ? 2 : 0; // 0=Disabled, 2=Aggressive
                    string sub = "54533251-82be-4824-96c1-47b60b740d00";
                    string pMax = "bc5038f7-23e0-4960-96da-33abaf5935ec";
                    string cPol = "94d3a615-a899-4ac5-ae2b-e4d8f634367f";
                    string bMod = "be337238-0d82-4146-a960-4f3749d470c7";
                    string epp  = "36687f9e-e3a5-4dbf-b1dc-15eb381c6863";
                    RunHiddenCmd("powercfg", "/setacvalueindex SCHEME_CURRENT " + sub + " " + pMax + " " + acMax);
                    RunHiddenCmd("powercfg", "/setdcvalueindex SCHEME_CURRENT " + sub + " " + pMax + " " + dcMax);
                    RunHiddenCmd("powercfg", "/setacvalueindex SCHEME_CURRENT " + sub + " " + cPol + " " + coolPol);
                    RunHiddenCmd("powercfg", "/setdcvalueindex SCHEME_CURRENT " + sub + " " + cPol + " " + coolPol);
                    RunHiddenCmd("powercfg", "/setacvalueindex SCHEME_CURRENT " + sub + " " + bMod + " " + boostMode);
                    RunHiddenCmd("powercfg", "/setdcvalueindex SCHEME_CURRENT " + sub + " " + bMod + " " + boostMode);
                    if (asusMode != 2)
                    {
                        RunHiddenCmd("powercfg", "/setacvalueindex SCHEME_CURRENT " + sub + " " + epp + " 50");
                        RunHiddenCmd("powercfg", "/setdcvalueindex SCHEME_CURRENT " + sub + " " + epp + " 60");
                    }
                    RunHiddenCmd("powercfg", "/setactive SCHEME_CURRENT");
                }
                catch { }
            });
        }

        private static void RunHiddenCmd(string exe, string args)
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = exe,
                Arguments = args,
                CreateNoWindow = true,
                UseShellExecute = false,
                WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden
            };
            using (var p = System.Diagnostics.Process.Start(psi))
            {
                if (p != null) p.WaitForExit(3000);
            }
        }

        public static double? GetLaptopTempC()
        {
            try
            {
                using (var searcher = new System.Management.ManagementObjectSearcher("SELECT Name, Temperature FROM Win32_PerfFormattedData_Counters_ThermalZoneInformation"))
                {
                    double? fallback = null;
                    foreach (System.Management.ManagementObject obj in searcher.Get())
                    {
                        string name = (obj["Name"] ?? "").ToString();
                        double k = Convert.ToDouble(obj["Temperature"]);
                        double c = Math.Round(k - 273.15, 0);
                        if (name.IndexOf("THRM", StringComparison.OrdinalIgnoreCase) >= 0) return c;
                        if (!fallback.HasValue || c > fallback.Value) fallback = c;
                    }
                    return fallback;
                }
            }
            catch { return null; }
        }

        public static void GetRamInfo(out int usedPct, out long availMB, out long totalMB)
        {
            usedPct = 0; availMB = 0; totalMB = 0;
            try
            {
                var mem = new NativeMethods.MEMORYSTATUSEX();
                if (NativeMethods.GlobalMemoryStatusEx(mem))
                {
                    usedPct = (int)mem.dwMemoryLoad;
                    availMB = (long)(mem.ullAvailPhys / (1024UL * 1024UL));
                    totalMB = (long)(mem.ullTotalPhys / (1024UL * 1024UL));
                }
            }
            catch { }
        }

        public class CleanResult
        {
            public long FreedRamMB;
            public long FreedDiskMB;
            public bool DnsFlushed;
            public string TopProcessName;
            public long TopProcessRamMB;
        }

        private static long CleanDirectorySafe(string dirPath)
        {
            long freedBytes = 0;
            try
            {
                if (!Directory.Exists(dirPath)) return 0;
                foreach (var f in Directory.GetFiles(dirPath))
                {
                    try
                    {
                        long len = new FileInfo(f).Length;
                        File.Delete(f);
                        freedBytes += len;
                    }
                    catch { }
                }
                foreach (var sub in Directory.GetDirectories(dirPath))
                {
                    try
                    {
                        var di = new DirectoryInfo(sub);
                        long subBytes = 0;
                        foreach (var sf in di.GetFiles("*", SearchOption.AllDirectories))
                        {
                            try { subBytes += sf.Length; } catch { }
                        }
                        di.Delete(true);
                        freedBytes += subBytes;
                    }
                    catch { }
                }
            }
            catch { }
            return freedBytes;
        }

        public static void QuickTrimForHibernate()
        {
            // Fast (~80ms) pre-hibernate working-set trim so hiberfil.sys is smaller -> faster hibernate & faster wake!
            const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
            const uint PROCESS_SET_QUOTA = 0x0100;
            int myPid = System.Diagnostics.Process.GetCurrentProcess().Id;
            try
            {
                foreach (var p in System.Diagnostics.Process.GetProcesses())
                {
                    IntPtr h = IntPtr.Zero;
                    try
                    {
                        if (p.Id != myPid)
                        {
                            h = NativeMethods.OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION | PROCESS_SET_QUOTA, false, p.Id);
                            if (h != IntPtr.Zero) NativeMethods.EmptyWorkingSet(h);
                        }
                    }
                    catch { }
                    finally
                    {
                        if (h != IntPtr.Zero) NativeMethods.CloseHandle(h);
                        try { p.Dispose(); } catch { }
                    }
                }
            }
            catch { }
        }

        public static CleanResult CleanRamAndCoolLaptop()
        {
            var res = new CleanResult();
            int pctBefore; long availBefore, totalBefore;
            GetRamInfo(out pctBefore, out availBefore, out totalBefore);

            // 1. Safely trim working sets of all accessible user processes & detect top RAM app (skip self to keep widget instant!)
            const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
            const uint PROCESS_SET_QUOTA = 0x0100;
            int myPid = System.Diagnostics.Process.GetCurrentProcess().Id;
            var ramByApp = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var procs = System.Diagnostics.Process.GetProcesses();
                foreach (var p in procs)
                {
                    IntPtr h = IntPtr.Zero;
                    try
                    {
                        string pname = p.ProcessName;
                        long ws = 0;
                        try { ws = p.WorkingSet64; } catch { }
                        if (p.Id != myPid &&
                            !string.IsNullOrEmpty(pname) &&
                            !pname.Equals("Idle", StringComparison.OrdinalIgnoreCase) &&
                            !pname.Equals("System", StringComparison.OrdinalIgnoreCase) &&
                            !pname.Equals("Memory Compression", StringComparison.OrdinalIgnoreCase) &&
                            !pname.Equals("svchost", StringComparison.OrdinalIgnoreCase) &&
                            !pname.Equals("Registry", StringComparison.OrdinalIgnoreCase) &&
                            !pname.Equals("dwm", StringComparison.OrdinalIgnoreCase) &&
                            !pname.Equals("MsMpEng", StringComparison.OrdinalIgnoreCase) &&
                            !pname.Equals("csrss", StringComparison.OrdinalIgnoreCase) &&
                            !pname.Equals("services", StringComparison.OrdinalIgnoreCase) &&
                            !pname.Equals("lsass", StringComparison.OrdinalIgnoreCase) &&
                            !pname.Equals("explorer", StringComparison.OrdinalIgnoreCase))
                        {
                            long prev;
                            ramByApp.TryGetValue(pname, out prev);
                            ramByApp[pname] = prev + ws;
                        }

                        if (p.Id != myPid)
                        {
                            h = NativeMethods.OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION | PROCESS_SET_QUOTA, false, p.Id);
                            if (h != IntPtr.Zero)
                            {
                                NativeMethods.EmptyWorkingSet(h);
                            }
                        }
                    }
                    catch { }
                    finally
                    {
                        if (h != IntPtr.Zero) NativeMethods.CloseHandle(h);
                        try { p.Dispose(); } catch { }
                    }
                }
            }
            catch { }
            try { GC.Collect(2, GCCollectionMode.Optimized); } catch { }

            string topName = null;
            long topBytes = 0;
            foreach (var kv in ramByApp)
            {
                if (kv.Value > topBytes)
                {
                    topBytes = kv.Value;
                    topName = kv.Key;
                }
            }
            if (!string.IsNullOrEmpty(topName))
            {
                res.TopProcessName = char.ToUpper(topName[0]) + (topName.Length > 1 ? topName.Substring(1) : "");
                res.TopProcessRamMB = topBytes / (1024L * 1024L);
            }

            // Keep own UI working set warm for instant click responsiveness

            // 2. Enforce Cool CPU Profile (Balanced + 99% CPU + Boost Off + EPP 50/60) while keeping 10s Max Fan Blast active
            SavePreferredMode(0);
            SetPowerAndFanMode(0, true);

            // 3. Enforce Silent Lid-Close & Standby Anti-Drift (AC & DC)
            try
            {
                string subBtn = "4f971e89-eebd-4455-a8de-9e59040e7347";
                string lidAct = "5ca83367-6e45-459f-a27b-476b1d01c936";
                string subNone = "fea3413e-7e05-4911-9a71-700331f1c294";
                string discStd = "68afb2d9-ee95-47a8-8f50-4115088073b1";
                string subSlp = "238c9fa8-0aad-41ed-83f4-97be242c8f20";
                string awayMd = "25dfa149-5dd1-4736-b5ab-e8a37b5b8187";
                string rtcWk  = "bd3b718a-0680-4d9d-8ab2-e1d2b4ac806d";

                RunHiddenCmd("powercfg", "/setacvalueindex SCHEME_CURRENT " + subBtn + " " + lidAct + " 2");
                RunHiddenCmd("powercfg", "/setdcvalueindex SCHEME_CURRENT " + subBtn + " " + lidAct + " 2");
                RunHiddenCmd("powercfg", "/setacvalueindex SCHEME_CURRENT " + subNone + " " + discStd + " 1");
                RunHiddenCmd("powercfg", "/setdcvalueindex SCHEME_CURRENT " + subNone + " " + discStd + " 1");
                RunHiddenCmd("powercfg", "/setacvalueindex SCHEME_CURRENT " + subSlp + " " + awayMd + " 0");
                RunHiddenCmd("powercfg", "/setdcvalueindex SCHEME_CURRENT " + subSlp + " " + awayMd + " 0");
                RunHiddenCmd("powercfg", "/setacvalueindex SCHEME_CURRENT " + subSlp + " " + rtcWk + " 0");
                RunHiddenCmd("powercfg", "/setdcvalueindex SCHEME_CURRENT " + subSlp + " " + rtcWk + " 0");
                RunHiddenCmd("powercfg", "/setactive SCHEME_CURRENT");
            }
            catch { }

            // 4. Safe junk cleanup (%TEMP%, CrashDumps, D3DSCache) + remove GoogleChromeAutoLaunch startup drift
            long diskBytes = 0;
            diskBytes += CleanDirectorySafe(Path.GetTempPath());
            string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            diskBytes += CleanDirectorySafe(Path.Combine(localApp, "CrashDumps"));
            diskBytes += CleanDirectorySafe(Path.Combine(localApp, "D3DSCache"));
            res.FreedDiskMB = diskBytes / (1024L * 1024L);

            try
            {
                using (var runKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (runKey != null)
                    {
                        foreach (var vn in runKey.GetValueNames())
                        {
                            if (vn.StartsWith("GoogleChromeAutoLaunch_", StringComparison.OrdinalIgnoreCase))
                            {
                                try { runKey.DeleteValue(vn, false); } catch { }
                            }
                        }
                    }
                }
            }
            catch { }

            Thread.Sleep(350);
            int pctAfter; long availAfter, totalAfter;
            GetRamInfo(out pctAfter, out availAfter, out totalAfter);
            res.FreedRamMB = Math.Max(0, availAfter - availBefore);
            return res;
        }
    }

    public class ForecastFlyoutWindow : Window
    {
        private readonly Action _onRefresh;
        private readonly Border _rootBorder;
        private readonly StackPanel _contentStack;
        private WeatherData _data;

        public ForecastFlyoutWindow(Action onRefresh)
        {
            _onRefresh = onRefresh;
            WindowStyle = WindowStyle.SingleBorderWindow;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            Topmost = true;
            AllowsTransparency = false;
            Background = Brushes.Transparent;
            Width = 356;
            SizeToContent = SizeToContent.Height;

            System.Windows.Shell.WindowChrome.SetWindowChrome(this, new System.Windows.Shell.WindowChrome
            {
                CaptionHeight = 0,
                CornerRadius = new CornerRadius(12),
                GlassFrameThickness = new Thickness(-1),
                ResizeBorderThickness = new Thickness(0),
                UseAeroCaptionButtons = false
            });

            _contentStack = new StackPanel { Margin = new Thickness(18, 16, 18, 18) };
            _rootBorder = new Border
            {
                CornerRadius = new CornerRadius(0),
                BorderThickness = new Thickness(0),
                Child = _contentStack
            };
            Content = _rootBorder;

            Deactivated += (s, e) => { _lastDeactivatedUtc = DateTime.UtcNow; Hide(); };
            KeyDown += (s, e) => { if (e.Key == Key.Escape) Hide(); };
        }

        private DateTime _lastDeactivatedUtc = DateTime.MinValue;
        public bool WasJustDeactivated()
        {
            return (DateTime.UtcNow - _lastDeactivatedUtc).TotalMilliseconds < 250;
        }

        private WeatherData _lastBuiltData;
        private bool? _lastBuiltDark;
        private Border _tempPill;
        private Border _tempDot;
        private TextBlock _tbTempVal;
        private TextBlock _ramBadge;
        private TextBlock _tbClean;
        private Border _prayerCard;
        private TextBlock _tbPrayerCountdown;
        private Border[] _prayerCells;
        private TextBlock[] _prayerNameTbs;
        private TextBlock[] _prayerTimeTbs;
        private Border[] _modePills;
        private TextBlock[] _modeLabels;
        private ScrollViewer _hourlyScroll;
        private bool _uiBuilt;

        private const int WM_MOUSEHWHEEL = 0x020E;

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            try
            {
                var hwnd = new WindowInteropHelper(this).Handle;
                int style = NativeMethods.GetWindowLong(hwnd, NativeMethods.GWL_STYLE);
                NativeMethods.SetWindowLong(hwnd, NativeMethods.GWL_STYLE, style & ~NativeMethods.WS_SYSMENU);
                int ex = NativeMethods.GetWindowLong(hwnd, NativeMethods.GWL_EXSTYLE);
                NativeMethods.SetWindowLong(hwnd, NativeMethods.GWL_EXSTYLE, ex | NativeMethods.WS_EX_TOOLWINDOW);
                NativeMethods.SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0,
                    NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOZORDER | NativeMethods.SWP_NOACTIVATE | NativeMethods.SWP_FRAMECHANGED);
                var src = HwndSource.FromHwnd(hwnd);
                if (src != null)
                {
                    if (src.CompositionTarget != null)
                        src.CompositionTarget.BackgroundColor = Colors.Transparent;
                    src.AddHook(WndProc);
                }

                // Extend DWM glass frame + native Win11 rounded corners + official Win11 Acrylic (DWMSBT_TRANSIENTWINDOW)
                var margins = new NativeMethods.MARGINS { Left = -1, Right = -1, Top = -1, Bottom = -1 };
                NativeMethods.DwmExtendFrameIntoClientArea(hwnd, ref margins);

                int round = NativeMethods.DWMWCP_ROUND;
                NativeMethods.DwmSetWindowAttribute(hwnd, NativeMethods.DWMWA_WINDOW_CORNER_PREFERENCE, ref round, sizeof(int));

                ApplyDwmTheme(WeatherHelper.IsTaskbarDark());
            }
            catch { }
        }

        private void ApplyDwmTheme(bool dark)
        {
            try
            {
                var hwnd = new WindowInteropHelper(this).Handle;
                if (hwnd == IntPtr.Zero) return;
                int darkVal = dark ? 1 : 0;
                NativeMethods.DwmSetWindowAttribute(hwnd, NativeMethods.DWMWA_USE_IMMERSIVE_DARK_MODE, ref darkVal, sizeof(int));
                int acrylic = NativeMethods.DWMSBT_TRANSIENTWINDOW;
                NativeMethods.DwmSetWindowAttribute(hwnd, NativeMethods.DWMWA_SYSTEMBACKDROP_TYPE, ref acrylic, sizeof(int));
            }
            catch { }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_MOUSEHWHEEL && _hourlyScroll != null && _hourlyScroll.IsMouseOver)
            {
                short delta = (short)((wParam.ToInt64() >> 16) & 0xFFFF);
                double next = _hourlyScroll.HorizontalOffset + (delta / 120.0) * 50.0;
                if (next < 0) next = 0;
                if (next > _hourlyScroll.ScrollableWidth) next = _hourlyScroll.ScrollableWidth;
                _hourlyScroll.ScrollToHorizontalOffset(next);
                handled = true;
            }
            return IntPtr.Zero;
        }

        public void UpdateData(WeatherData data)
        {
            bool changed = (_data != data);
            _data = data;
            if (changed || !_uiBuilt)
            {
                RebuildUI();
            }
        }

        public void PrewarmAsync()
        {
            Task.Run(() =>
            {
                int fm = WeatherHelper.GetAsusFanMode();
                double? tc = WeatherHelper.GetLaptopTempC();
                int rPct; long aMb, tMb;
                WeatherHelper.GetRamInfo(out rPct, out aMb, out tMb);
                var pr = WeatherHelper.FetchPrishtinaPrayers();
                Dispatcher.BeginInvoke((Action)(() =>
                {
                    _activeFanMode = fm;
                    _laptopTempC = tc;
                    _ramUsedPct = rPct;
                    _prayers = pr;
                    UpdateDynamicHeaderInPlace();
                }));
            });
        }

        private int _activeFanMode = 1;
        private double? _laptopTempC;
        private int _ramUsedPct;
        private PrayerSchedule _prayers;
        private bool _isCleaning;
        private int _coolBoostRemainingSec;
        private string _cleanResultMsg;
        private string _cleanSubMsg;
        private DispatcherTimer _cleanResetTimer;
        private DispatcherTimer _coolBoostTimer;
        private WeatherHelper.CleanResult _pendingCleanResult;

        private void UpdateDynamicHeaderInPlace()
        {
            if (!_uiBuilt) return;
            try
            {
                if (_tbTempVal != null && _tempDot != null && _tempPill != null)
                {
                    string tempStr = _laptopTempC.HasValue ? string.Format("{0:0}\u00B0C", _laptopTempC.Value) : "--\u00B0C";
                    Color tempCol = !_laptopTempC.HasValue
                        ? Color.FromRgb(156, 168, 188)
                        : (_laptopTempC.Value < 60
                            ? Color.FromRgb(74, 222, 128)
                            : (_laptopTempC.Value < 75
                                ? Color.FromRgb(251, 191, 36)
                                : Color.FromRgb(248, 113, 113)));
                    _tbTempVal.Text = tempStr;
                    _tbTempVal.Foreground = new SolidColorBrush(tempCol);
                    _tempDot.Background = new SolidColorBrush(tempCol);
                    _tempPill.Background = new SolidColorBrush(Color.FromArgb(34, tempCol.R, tempCol.G, tempCol.B));
                }
                if (_ramBadge != null)
                {
                    _ramBadge.Text = _ramUsedPct > 0 ? string.Format("RAM {0}%", _ramUsedPct) : "";
                }
                if (_prayerCard != null && _tbPrayerCountdown != null)
                {
                    string badgeText;
                    int nextIdx = WeatherHelper.GetNextPrayerInfo(_prayers, out badgeText);
                    if (nextIdx >= 0 && _prayers != null)
                    {
                        _tbPrayerCountdown.Text = badgeText;
                        _prayerCard.Visibility = Visibility.Visible;
                        bool dark = _lastBuiltDark ?? true;
                        Color goldAcc = dark ? Color.FromRgb(251, 191, 36) : Color.FromRgb(180, 118, 12);
                        var fgPrim = new SolidColorBrush(dark ? Color.FromArgb(255, 246, 249, 255) : Color.FromArgb(255, 22, 26, 35));
                        var fgMut = new SolidColorBrush(dark ? Color.FromArgb(255, 178, 190, 210) : Color.FromArgb(255, 86, 98, 118));
                        if (_prayerCells != null && _prayerNameTbs != null && _prayerTimeTbs != null)
                        {
                            for (int i = 0; i < _prayerCells.Length && i < _prayers.Entries.Count; i++)
                            {
                                bool isNext = (i == nextIdx);
                                _prayerNameTbs[i].Text = _prayers.Entries[i].Name;
                                _prayerTimeTbs[i].Text = _prayers.Entries[i].Time.ToString("HH:mm");
                                _prayerCells[i].Background = isNext
                                    ? new SolidColorBrush(Color.FromArgb(dark ? (byte)36 : (byte)28, goldAcc.R, goldAcc.G, goldAcc.B))
                                    : Brushes.Transparent;
                                _prayerCells[i].BorderThickness = new Thickness(isNext ? 1 : 0);
                                _prayerCells[i].BorderBrush = isNext
                                    ? new SolidColorBrush(Color.FromArgb(115, goldAcc.R, goldAcc.G, goldAcc.B))
                                    : Brushes.Transparent;
                                _prayerNameTbs[i].Foreground = isNext ? fgPrim : fgMut;
                                _prayerNameTbs[i].FontWeight = isNext ? FontWeights.SemiBold : FontWeights.Normal;
                                _prayerTimeTbs[i].Foreground = isNext ? new SolidColorBrush(goldAcc) : fgPrim;
                                _prayerTimeTbs[i].FontWeight = isNext ? FontWeights.SemiBold : FontWeights.Medium;
                            }
                        }
                    }
                    else
                    {
                        _prayerCard.Visibility = Visibility.Collapsed;
                    }
                }
                if (_modePills != null && _modeLabels != null)
                {
                    bool dark = _lastBuiltDark ?? true;
                    var fgMut = new SolidColorBrush(dark ? Color.FromArgb(255, 160, 172, 192) : Color.FromArgb(255, 95, 106, 124));
                    int[] codes = new[] { 1, 0, 2 };
                    Color[] accs = new[] { Color.FromRgb(56, 189, 248), Color.FromRgb(99, 145, 255), Color.FromRgb(249, 115, 22) };
                    for (int i = 0; i < 3; i++)
                    {
                        if (_modePills[i] == null || _modeLabels[i] == null) continue;
                        bool isAct = (_activeFanMode == codes[i]);
                        Color acc = accs[i];
                        _modePills[i].Background = isAct
                            ? new SolidColorBrush(Color.FromArgb(dark ? (byte)55 : (byte)40, acc.R, acc.G, acc.B))
                            : Brushes.Transparent;
                        _modePills[i].BorderThickness = new Thickness(isAct ? 1 : 0);
                        _modePills[i].BorderBrush = isAct
                            ? new SolidColorBrush(Color.FromArgb(140, acc.R, acc.G, acc.B))
                            : Brushes.Transparent;
                        _modeLabels[i].FontWeight = isAct ? FontWeights.SemiBold : FontWeights.Normal;
                        _modeLabels[i].Foreground = isAct ? new SolidColorBrush(dark ? Colors.White : acc) : fgMut;
                    }
                }
            }
            catch { }
        }

        public void ShowAboveRightTray()
        {
            // Pure in-memory reads only on UI thread — ZERO WMI, ZERO ACPI IOCTL before Show()!
            bool dark = WeatherHelper.IsTaskbarDark();
            long aMb, tMb;
            WeatherHelper.GetRamInfo(out _ramUsedPct, out aMb, out tMb);

            if (!_uiBuilt || _lastBuiltData != _data || _lastBuiltDark != dark)
            {
                RebuildUI();
                UpdateLayout();
            }
            else
            {
                UpdateDynamicHeaderInPlace();
                if (_hourlyScroll != null) _hourlyScroll.ScrollToHorizontalOffset(0);
            }

            var wa = SystemParameters.WorkArea;
            Left = wa.Right - Width - 12;
            double h = ActualHeight > 50 ? ActualHeight : 580;
            Top = wa.Bottom - h - 12;
            if (Top < wa.Top + 10) Top = wa.Top + 10;

            Show();
            ApplyDwmTheme(dark);
            Activate();
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)(() =>
            {
                if (ActualHeight > 50) Top = wa.Bottom - ActualHeight - 12;
                if (ActualWidth > 50) Left = wa.Right - ActualWidth - 12;
            }));

            // Refresh live CPU temperature, ASUS fan mode & daily prayers asynchronously (never blocks click/open!)
            Task.Run(() =>
            {
                int fm = WeatherHelper.GetAsusFanMode();
                double? tc = WeatherHelper.GetLaptopTempC();
                var pr = WeatherHelper.FetchPrishtinaPrayers();
                Dispatcher.BeginInvoke((Action)(() =>
                {
                    _activeFanMode = fm;
                    _laptopTempC = tc;
                    _prayers = pr;
                    UpdateDynamicHeaderInPlace();
                }));
            });
        }

        public void SetPreviewState(int fanMode, double tempC)
        {
            _activeFanMode = fanMode;
            _laptopTempC = tempC;
            RebuildUI();
        }

        private void RebuildUI()
        {
            bool dark = WeatherHelper.IsTaskbarDark();
            _lastBuiltData = _data;
            _lastBuiltDark = dark;
            _uiBuilt = true;
            _modePills = new Border[3];
            _modeLabels = new TextBlock[3];
            var fontFam = new FontFamily("Segoe UI Variable Text, Segoe UI");
            // Calibrated to exact Windows 11 Quick Settings Acrylic (#202020 dark):
            // 28% pure-black veil over native Win11 DWMSBT_TRANSIENTWINDOW brings #2C2C2C down to exact #202020 while keeping full real-time frosted blur!
            var bg = dark
                ? (Brush)new SolidColorBrush(Color.FromArgb(72, 0, 0, 0))
                : Brushes.Transparent;
            var cardBg = new SolidColorBrush(dark ? Color.FromArgb(14, 255, 255, 255) : Color.FromArgb(150, 255, 255, 255));
            var cardBorder = new SolidColorBrush(dark ? Color.FromArgb(18, 255, 255, 255) : Color.FromArgb(24, 0, 0, 0));
            var borderB = Brushes.Transparent;
            var fgPrim = new SolidColorBrush(dark ? Color.FromArgb(255, 248, 248, 250) : Color.FromArgb(255, 24, 24, 28));
            var fgMut = new SolidColorBrush(dark ? Color.FromArgb(255, 174, 174, 178) : Color.FromArgb(255, 92, 92, 100));
            var accentB = new SolidColorBrush(dark ? Color.FromArgb(255, 96, 185, 255) : Color.FromArgb(255, 16, 118, 214));

            ApplyDwmTheme(dark);
            _rootBorder.Background = bg;
            _rootBorder.BorderBrush = borderB;
            _contentStack.Children.Clear();

            // Header row
            var hdr = new DockPanel { Margin = new Thickness(0, 0, 0, 12) };
            var refreshBtn = new Button
            {
                Content = "\u21BB",
                FontFamily = new FontFamily("Segoe UI Symbol"),
                FontSize = 15,
                Foreground = accentB,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand,
                Padding = new Thickness(6, 2, 6, 2),
                VerticalAlignment = VerticalAlignment.Top,
                ToolTip = "P\u00EBrdit\u00EBso tani"
            };
            refreshBtn.Click += (s, e) => { if (_onRefresh != null) _onRefresh(); };
            DockPanel.SetDock(refreshBtn, Dock.Right);
            hdr.Children.Add(refreshBtn);

            var titleStack = new StackPanel();
            var tbCity = new TextBlock { Text = "Prishtin\u00EB, Kosov\u00EB", FontFamily = fontFam, FontSize = 16, FontWeight = FontWeights.SemiBold, Foreground = fgPrim };
            var tbUpd = new TextBlock { Text = _data != null ? ("P\u00EBrdit\u00EBsuar " + _data.UpdatedAt.ToString("HH:mm")) : "Duke ngarkuar...", FontFamily = fontFam, FontSize = 11.5, Foreground = fgMut, Margin = new Thickness(0, 2, 0, 0) };
            WeatherHelper.ApplyWin11Typography(tbCity);
            WeatherHelper.ApplyWin11Typography(tbUpd);
            titleStack.Children.Add(tbCity);
            titleStack.Children.Add(tbUpd);
            hdr.Children.Add(titleStack);
            _contentStack.Children.Add(hdr);

            if (_data == null) return;

            // Hero row
            var hero = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 14) };
            var heroImg = new Image { Source = WeatherHelper.GetFluentIcon(_data.WeatherCode, _data.IsDay), Width = 68, Height = 68, Margin = new Thickness(0, 0, 16, 0), VerticalAlignment = VerticalAlignment.Center };
            RenderOptions.SetBitmapScalingMode(heroImg, BitmapScalingMode.HighQuality);
            hero.Children.Add(heroImg);

            var heroRight = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            var tbBigTemp = new TextBlock { Text = string.Format("{0:0}\u00B0C", Math.Round(_data.Temp)), FontFamily = fontFam, FontSize = 36, FontWeight = FontWeights.SemiBold, Foreground = fgPrim, LineHeight = 40 };
            var tbCond = new TextBlock { Text = _data.ConditionText, FontFamily = fontFam, FontSize = 14, FontWeight = FontWeights.Medium, Foreground = fgPrim, Margin = new Thickness(0, 2, 0, 0) };
            string hlText = _data.Days.Count > 0
                ? string.Format("Ndjehet {0:0}\u00B0  \u00B7  Max: {1:0}\u00B0  Min: {2:0}\u00B0", Math.Round(_data.FeelsLike), Math.Round(_data.Days[0].MaxTemp), Math.Round(_data.Days[0].MinTemp))
                : string.Format("Ndjehet si {0:0}\u00B0C", Math.Round(_data.FeelsLike));
            var tbHl = new TextBlock { Text = hlText, FontFamily = fontFam, FontSize = 12, Foreground = fgMut, Margin = new Thickness(0, 2, 0, 0) };
            WeatherHelper.ApplyWin11Typography(tbBigTemp);
            WeatherHelper.ApplyWin11Typography(tbCond);
            WeatherHelper.ApplyWin11Typography(tbHl);
            heroRight.Children.Add(tbBigTemp);
            heroRight.Children.Add(tbCond);
            heroRight.Children.Add(tbHl);
            hero.Children.Add(heroRight);
            _contentStack.Children.Add(hero);

            // Stats pill
            var statsCard = new Border { Background = cardBg, BorderBrush = cardBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 0, 0, 8) };
            var tbStats = new TextBlock
            {
                Text = string.Format("Lag\u00EBshtia: {0}%    \u00B7    Era: {1:0} km/h", _data.Humidity, Math.Round(_data.WindKmh)),
                FontFamily = fontFam, FontSize = 12, Foreground = fgPrim, HorizontalAlignment = HorizontalAlignment.Center
            };
            WeatherHelper.ApplyWin11Typography(tbStats);
            statsCard.Child = tbStats;
            _contentStack.Children.Add(statsCard);

            // Official BIK Kosovo Prayer Times card (all 8 daily times in clean 2x4 grid, next prayer highlighted)
            if (_prayers == null) _prayers = WeatherHelper.FetchPrishtinaPrayers();
            string initPBadge;
            int initNextIdx = WeatherHelper.GetNextPrayerInfo(_prayers, out initPBadge);
            bool hasPrayer = (initNextIdx >= 0 && _prayers != null && _prayers.Entries.Count > 0);
            Color goldAcc = dark ? Color.FromRgb(251, 191, 36) : Color.FromRgb(180, 118, 12);

            _prayerCard = new Border
            {
                Background = cardBg,
                BorderBrush = cardBorder,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(10, 8, 10, 8),
                Margin = new Thickness(0, 0, 0, 10),
                Visibility = hasPrayer ? Visibility.Visible : Visibility.Collapsed
            };
            var pOuter = new StackPanel();

            var pHdr = new DockPanel { Margin = new Thickness(2, 0, 2, 6) };
            var pCountPill = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(dark ? (byte)32 : (byte)26, goldAcc.R, goldAcc.G, goldAcc.B)),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(7, 2, 7, 2),
                VerticalAlignment = VerticalAlignment.Center
            };
            _tbPrayerCountdown = new TextBlock
            {
                Text = hasPrayer ? initPBadge : "",
                FontFamily = fontFam,
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(goldAcc),
                VerticalAlignment = VerticalAlignment.Center
            };
            WeatherHelper.ApplyWin11Typography(_tbPrayerCountdown);
            pCountPill.Child = _tbPrayerCountdown;
            DockPanel.SetDock(pCountPill, Dock.Right);
            pHdr.Children.Add(pCountPill);

            var pTitleRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            var tbMoon = new TextBlock
            {
                Text = "\u263E",
                FontFamily = new FontFamily("Segoe UI Symbol"),
                FontSize = 11.5,
                Foreground = new SolidColorBrush(goldAcc),
                Margin = new Thickness(0, 0, 5, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            var tbPTitle = new TextBlock
            {
                Text = "Vaktet \u00B7 Kosov\u00EB",
                FontFamily = fontFam,
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = fgMut,
                VerticalAlignment = VerticalAlignment.Center
            };
            WeatherHelper.ApplyWin11Typography(tbPTitle);
            pTitleRow.Children.Add(tbMoon);
            pTitleRow.Children.Add(tbPTitle);
            pHdr.Children.Add(pTitleRow);
            pOuter.Children.Add(pHdr);

            // 2 columns x 4 rows compact grid (left: Imsaku..Hyrja e drekes, right: Dreka..Jacia)
            var pGrid = new Grid();
            pGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            pGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(6) });
            pGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (int r = 0; r < 4; r++)
                pGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            int count = hasPrayer ? Math.Min(8, _prayers.Entries.Count) : 8;
            _prayerCells = new Border[count];
            _prayerNameTbs = new TextBlock[count];
            _prayerTimeTbs = new TextBlock[count];

            for (int i = 0; i < count; i++)
            {
                bool isNext = hasPrayer && (i == initNextIdx);
                string pName = hasPrayer ? _prayers.Entries[i].Name : "";
                string pTime = hasPrayer ? _prayers.Entries[i].Time.ToString("HH:mm") : "";

                var cell = new Border
                {
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(6, 3, 6, 3),
                    Margin = new Thickness(0, 1, 0, 1),
                    Background = isNext
                        ? new SolidColorBrush(Color.FromArgb(dark ? (byte)36 : (byte)28, goldAcc.R, goldAcc.G, goldAcc.B))
                        : Brushes.Transparent,
                    BorderThickness = new Thickness(isNext ? 1 : 0),
                    BorderBrush = isNext
                        ? new SolidColorBrush(Color.FromArgb(115, goldAcc.R, goldAcc.G, goldAcc.B))
                        : Brushes.Transparent
                };
                var rowDock = new DockPanel();
                var tbTime = new TextBlock
                {
                    Text = pTime,
                    FontFamily = fontFam,
                    FontSize = 11.5,
                    FontWeight = isNext ? FontWeights.SemiBold : FontWeights.Medium,
                    Foreground = isNext ? new SolidColorBrush(goldAcc) : fgPrim,
                    VerticalAlignment = VerticalAlignment.Center
                };
                var tbName = new TextBlock
                {
                    Text = pName,
                    FontFamily = fontFam,
                    FontSize = 11.5,
                    FontWeight = isNext ? FontWeights.SemiBold : FontWeights.Normal,
                    Foreground = isNext ? fgPrim : fgMut,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextTrimming = TextTrimming.CharacterEllipsis
                };
                WeatherHelper.ApplyWin11Typography(tbTime);
                WeatherHelper.ApplyWin11Typography(tbName);
                DockPanel.SetDock(tbTime, Dock.Right);
                rowDock.Children.Add(tbTime);
                rowDock.Children.Add(tbName);
                cell.Child = rowDock;

                int col = i < 4 ? 0 : 2;
                int row = i < 4 ? i : (i - 4);
                Grid.SetColumn(cell, col);
                Grid.SetRow(cell, row);
                pGrid.Children.Add(cell);

                _prayerCells[i] = cell;
                _prayerNameTbs[i] = tbName;
                _prayerTimeTbs[i] = tbTime;
            }

            pOuter.Children.Add(pGrid);
            _prayerCard.Child = pOuter;
            _contentStack.Children.Add(_prayerCard);

            // Next 24 hours card (horizontally scrollable: touchpad swipe, mouse wheel, click-drag)
            _hourlyScroll = null;
            if (_data.NextHours.Count > 0)
            {
                var hCard = new Border { Background = cardBg, BorderBrush = cardBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(8, 10, 8, 7), Margin = new Thickness(0, 0, 0, 10) };
                var hOuter = new StackPanel();

                var hScroll = new ScrollViewer
                {
                    HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
                    PanningMode = PanningMode.HorizontalOnly,
                    CanContentScroll = false,
                    Cursor = Cursors.Hand,
                    Background = Brushes.Transparent
                };
                _hourlyScroll = hScroll;

                var hStack = new StackPanel { Orientation = Orientation.Horizontal };
                for (int i = 0; i < _data.NextHours.Count; i++)
                {
                    var hp = _data.NextHours[i];
                    var sp = new StackPanel { Width = 50, HorizontalAlignment = HorizontalAlignment.Center };
                    var tLbl = new TextBlock { Text = hp.Label, FontFamily = fontFam, FontSize = 11, Foreground = fgMut, HorizontalAlignment = HorizontalAlignment.Center };
                    var img = new Image { Source = WeatherHelper.GetFluentIcon(hp.Code, hp.IsDay), Width = 24, Height = 24, Margin = new Thickness(0, 5, 0, 5) };
                    RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
                    var tVal = new TextBlock { Text = string.Format("{0:0}\u00B0", Math.Round(hp.Temp)), FontFamily = fontFam, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = fgPrim, HorizontalAlignment = HorizontalAlignment.Center };
                    WeatherHelper.ApplyWin11Typography(tLbl);
                    WeatherHelper.ApplyWin11Typography(tVal);
                    sp.Children.Add(tLbl);
                    sp.Children.Add(img);
                    sp.Children.Add(tVal);
                    hStack.Children.Add(sp);
                }
                hScroll.Content = hStack;

                // Subtle 3px scroll-position pill indicator
                var trackHost = new Grid { Height = 3, Margin = new Thickness(6, 7, 6, 0) };
                var trackBg = new Border
                {
                    Background = new SolidColorBrush(dark ? Color.FromArgb(35, 255, 255, 255) : Color.FromArgb(28, 0, 0, 0)),
                    CornerRadius = new CornerRadius(1.5)
                };
                var thumbPill = new Border
                {
                    Background = new SolidColorBrush(dark ? Color.FromArgb(120, 160, 178, 206) : Color.FromArgb(120, 95, 110, 134)),
                    CornerRadius = new CornerRadius(1.5),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Width = 72
                };
                trackHost.Children.Add(trackBg);
                trackHost.Children.Add(thumbPill);

                Action updateThumb = () =>
                {
                    double tw = trackHost.ActualWidth;
                    if (tw <= 0) tw = 290;
                    double extent = hScroll.ExtentWidth;
                    double viewport = hScroll.ViewportWidth;
                    if (extent <= viewport || extent <= 0)
                    {
                        thumbPill.Width = tw;
                        thumbPill.Margin = new Thickness(0);
                        return;
                    }
                    double thumbW = Math.Max(32, tw * (viewport / extent));
                    double ratio = hScroll.ScrollableWidth > 0 ? (hScroll.HorizontalOffset / hScroll.ScrollableWidth) : 0;
                    double left = ratio * (tw - thumbW);
                    thumbPill.Width = thumbW;
                    thumbPill.Margin = new Thickness(left, 0, 0, 0);
                };

                hScroll.ScrollChanged += (s, e) => updateThumb();
                hScroll.Loaded += (s, e) => updateThumb();

                // Vertical mouse wheel over hourly strip scrolls horizontally
                hScroll.PreviewMouseWheel += (s, e) =>
                {
                    double next = hScroll.HorizontalOffset - (e.Delta / 120.0) * 50.0;
                    if (next < 0) next = 0;
                    if (next > hScroll.ScrollableWidth) next = hScroll.ScrollableWidth;
                    hScroll.ScrollToHorizontalOffset(next);
                    e.Handled = true;
                };

                // Click-and-drag horizontal scrolling
                bool isDragging = false;
                double dragStartX = 0;
                double dragStartOffset = 0;
                hScroll.PreviewMouseLeftButtonDown += (s, e) =>
                {
                    isDragging = true;
                    dragStartX = e.GetPosition(hScroll).X;
                    dragStartOffset = hScroll.HorizontalOffset;
                    hScroll.CaptureMouse();
                };
                hScroll.PreviewMouseMove += (s, e) =>
                {
                    if (!isDragging) return;
                    double dx = e.GetPosition(hScroll).X - dragStartX;
                    double next = dragStartOffset - dx;
                    if (next < 0) next = 0;
                    if (next > hScroll.ScrollableWidth) next = hScroll.ScrollableWidth;
                    hScroll.ScrollToHorizontalOffset(next);
                };
                hScroll.PreviewMouseLeftButtonUp += (s, e) =>
                {
                    if (!isDragging) return;
                    isDragging = false;
                    hScroll.ReleaseMouseCapture();
                };
                hScroll.LostMouseCapture += (s, e) => { isDragging = false; };

                hOuter.Children.Add(hScroll);
                hOuter.Children.Add(trackHost);
                hCard.Child = hOuter;
                _contentStack.Children.Add(hCard);
            }

            // 5-day forecast card
            if (_data.Days.Count > 0)
            {
                double globalMin = 999, globalMax = -999;
                foreach (var d in _data.Days) { if (d.MinTemp < globalMin) globalMin = d.MinTemp; if (d.MaxTemp > globalMax) globalMax = d.MaxTemp; }
                double span = Math.Max(1.0, globalMax - globalMin);

                var dCard = new Border { Background = cardBg, BorderBrush = cardBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(12, 8, 12, 8) };
                var dStack = new StackPanel();
                var trackBrush = new SolidColorBrush(dark ? Color.FromArgb(255, 58, 66, 82) : Color.FromArgb(255, 205, 214, 226));
                var rangeGrad = new LinearGradientBrush(Color.FromRgb(80, 185, 255), Color.FromRgb(255, 195, 70), 0);

                foreach (var d in _data.Days)
                {
                    var row = new Grid { Height = 26 };
                    row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(54) });
                    row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(30) });
                    row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(34) });
                    row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(36) });

                    var tbDay = new TextBlock { Text = d.DayName, FontFamily = fontFam, FontSize = 12.5, FontWeight = FontWeights.Medium, Foreground = fgPrim, VerticalAlignment = VerticalAlignment.Center };
                    var img = new Image { Source = WeatherHelper.GetFluentIcon(d.Code, true), Width = 20, Height = 20, VerticalAlignment = VerticalAlignment.Center };
                    RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
                    var tbMin = new TextBlock { Text = string.Format("{0:0}\u00B0", Math.Round(d.MinTemp)), FontFamily = fontFam, FontSize = 12, Foreground = fgMut, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, 8, 0) };
                    var tbMax = new TextBlock { Text = string.Format("{0:0}\u00B0", Math.Round(d.MaxTemp)), FontFamily = fontFam, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = fgPrim, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right };
                    WeatherHelper.ApplyWin11Typography(tbDay);
                    WeatherHelper.ApplyWin11Typography(tbMin);
                    WeatherHelper.ApplyWin11Typography(tbMax);

                    var barHost = new Grid { Height = 5, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 6, 0) };
                    barHost.Children.Add(new Border { Background = trackBrush, CornerRadius = new CornerRadius(3) });
                    double totalBarW = 112.0;
                    double startFrac = (d.MinTemp - globalMin) / span;
                    double endFrac = (d.MaxTemp - globalMin) / span;
                    double leftPx = Math.Max(0, startFrac * totalBarW);
                    double fillPx = Math.Max(10, (endFrac - startFrac) * totalBarW);
                    if (leftPx + fillPx > totalBarW) leftPx = Math.Max(0, totalBarW - fillPx);
                    barHost.Children.Add(new Border
                    {
                        Background = rangeGrad,
                        CornerRadius = new CornerRadius(3),
                        HorizontalAlignment = HorizontalAlignment.Left,
                        Width = fillPx,
                        Margin = new Thickness(leftPx, 0, 0, 0)
                    });

                    Grid.SetColumn(tbDay, 0);
                    Grid.SetColumn(img, 1);
                    Grid.SetColumn(tbMin, 2);
                    Grid.SetColumn(barHost, 3);
                    Grid.SetColumn(tbMax, 4);
                    row.Children.Add(tbDay);
                    row.Children.Add(img);
                    row.Children.Add(tbMin);
                    row.Children.Add(barHost);
                    row.Children.Add(tbMax);
                    dStack.Children.Add(row);
                }
                dCard.Child = dStack;
                _contentStack.Children.Add(dCard);
            }

            // Bottom Power & Thermal Control Card (closest to cursor above taskbar)
            var pwrCard = new Border
            {
                Background = cardBg,
                BorderBrush = cardBorder,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(12, 10, 12, 10),
                Margin = new Thickness(0, 10, 0, 0)
            };
            var pwrStack = new StackPanel();

            // Header row: "Power & Fan" + Live Temp pill
            var pwrHdr = new DockPanel { Margin = new Thickness(2, 0, 2, 8) };
            var tbPwrLbl = new TextBlock
            {
                Text = "Modi i Laptopit",
                FontFamily = fontFam,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Foreground = fgMut,
                VerticalAlignment = VerticalAlignment.Center
            };
            WeatherHelper.ApplyWin11Typography(tbPwrLbl);

            string tempStr = _laptopTempC.HasValue ? string.Format("{0:0}\u00B0C", _laptopTempC.Value) : "--\u00B0C";
            Color tempCol = !_laptopTempC.HasValue
                ? Color.FromRgb(156, 168, 188)
                : (_laptopTempC.Value < 60
                    ? Color.FromRgb(74, 222, 128)    // Cool emerald
                    : (_laptopTempC.Value < 75
                        ? Color.FromRgb(251, 191, 36) // Warm amber
                        : Color.FromRgb(248, 113, 113))); // Hot coral

            _tempPill = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(34, tempCol.R, tempCol.G, tempCol.B)),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(8, 2, 8, 2),
                VerticalAlignment = VerticalAlignment.Center
            };
            var tempRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            _tempDot = new Border
            {
                Width = 6, Height = 6, CornerRadius = new CornerRadius(3),
                Background = new SolidColorBrush(tempCol),
                Margin = new Thickness(0, 0, 5, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            tempRow.Children.Add(_tempDot);
            _tbTempVal = new TextBlock
            {
                Text = tempStr,
                FontFamily = fontFam,
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(tempCol),
                VerticalAlignment = VerticalAlignment.Center
            };
            WeatherHelper.ApplyWin11Typography(_tbTempVal);
            tempRow.Children.Add(_tbTempVal);
            _tempPill.Child = tempRow;
            DockPanel.SetDock(_tempPill, Dock.Right);
            pwrHdr.Children.Add(_tempPill);
            pwrHdr.Children.Add(tbPwrLbl);
            pwrStack.Children.Add(pwrHdr);

            // Segmented 3-Mode Selector (Whisper | Standard | Performance)
            var segBg = new Border
            {
                Background = new SolidColorBrush(dark ? Color.FromArgb(72, 0, 0, 0) : Color.FromArgb(36, 0, 0, 0)),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(3)
            };
            var segGrid = new Grid();
            segGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            segGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            segGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var modeDefs = new[]
            {
                new { Name = "I Qet\u00EB",         Code = 1, Accent = Color.FromRgb(56, 189, 248) }, // Cool sky blue
                new { Name = "Standard",          Code = 0, Accent = Color.FromRgb(99, 145, 255) }, // Crisp blue
                new { Name = "Performanc\u00EB",  Code = 2, Accent = Color.FromRgb(249, 115, 22) }  // Vibrant amber-orange
            };

            for (int i = 0; i < modeDefs.Length; i++)
            {
                var md = modeDefs[i];
                bool isActive = (_activeFanMode == md.Code);
                var pill = new Border
                {
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(4, 7, 4, 7),
                    Cursor = Cursors.Hand,
                    Background = isActive
                        ? new SolidColorBrush(Color.FromArgb(dark ? (byte)55 : (byte)40, md.Accent.R, md.Accent.G, md.Accent.B))
                        : Brushes.Transparent,
                    BorderThickness = new Thickness(isActive ? 1 : 0),
                    BorderBrush = isActive ? new SolidColorBrush(Color.FromArgb(140, md.Accent.R, md.Accent.G, md.Accent.B)) : Brushes.Transparent
                };

                var tbM = new TextBlock
                {
                    Text = md.Name,
                    FontFamily = fontFam,
                    FontSize = 12,
                    FontWeight = isActive ? FontWeights.SemiBold : FontWeights.Normal,
                    Foreground = isActive ? new SolidColorBrush(dark ? Colors.White : md.Accent) : fgMut,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                WeatherHelper.ApplyWin11Typography(tbM);
                pill.Child = tbM;

                int modeCode = md.Code;
                Color modeAcc = md.Accent;
                pill.MouseEnter += (s, e) =>
                {
                    if (_activeFanMode != modeCode)
                        pill.Background = new SolidColorBrush(dark ? Color.FromArgb(18, 255, 255, 255) : Color.FromArgb(14, 0, 0, 0));
                };
                pill.MouseLeave += (s, e) =>
                {
                    if (_activeFanMode != modeCode)
                        pill.Background = Brushes.Transparent;
                };
                pill.MouseLeftButtonUp += (s, e) =>
                {
                    if (_coolBoostTimer != null)
                    {
                        _coolBoostTimer.Stop();
                        _coolBoostRemainingSec = 0;
                        _isCleaning = false;
                    }
                    _activeFanMode = modeCode;
                    WeatherHelper.SavePreferredMode(modeCode);
                    WeatherHelper.SetPowerAndFanMode(modeCode);
                    UpdateDynamicHeaderInPlace();
                };

                _modePills[i] = pill;
                _modeLabels[i] = tbM;
                Grid.SetColumn(pill, i);
                segGrid.Children.Add(pill);
            }

            segBg.Child = segGrid;
            pwrStack.Children.Add(segBg);

            // Manual 1-Click RAM Clean & Cool Button
            Color coolAcc = !string.IsNullOrEmpty(_cleanResultMsg)
                ? Color.FromRgb(74, 222, 128)   // Success emerald
                : Color.FromRgb(56, 189, 248);  // Cool cyan-blue
            var cleanBtn = new Border
            {
                Margin = new Thickness(0, 8, 0, 0),
                CornerRadius = new CornerRadius(7),
                Padding = new Thickness(11, 7, 11, 7),
                Cursor = _isCleaning ? Cursors.Wait : Cursors.Hand,
                Background = new SolidColorBrush(Color.FromArgb(
                    !string.IsNullOrEmpty(_cleanResultMsg) ? (byte)36 : (dark ? (byte)28 : (byte)22),
                    coolAcc.R, coolAcc.G, coolAcc.B)),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush(Color.FromArgb(
                    !string.IsNullOrEmpty(_cleanResultMsg) ? (byte)130 : (byte)75,
                    coolAcc.R, coolAcc.G, coolAcc.B))
            };
            var cleanOuter = new StackPanel();
            var cleanDock = new DockPanel();
            _ramBadge = new TextBlock
            {
                Text = _ramUsedPct > 0 ? string.Format("RAM {0}%", _ramUsedPct) : "",
                FontFamily = fontFam,
                FontSize = 11,
                FontWeight = FontWeights.Medium,
                Foreground = !string.IsNullOrEmpty(_cleanResultMsg) ? new SolidColorBrush(coolAcc) : fgMut,
                VerticalAlignment = VerticalAlignment.Center
            };
            WeatherHelper.ApplyWin11Typography(_ramBadge);
            DockPanel.SetDock(_ramBadge, Dock.Right);
            cleanDock.Children.Add(_ramBadge);

            string btnText = _isCleaning
                ? (_coolBoostRemainingSec > 0
                    ? string.Format("\u2744  Ventilatori MAX \u00B7 {0}s...", _coolBoostRemainingSec)
                    : "Duke pastruar & ftohur...")
                : (!string.IsNullOrEmpty(_cleanResultMsg)
                    ? _cleanResultMsg
                    : "\u2744  Pastro RAM & Ftoh");
            _tbClean = new TextBlock
            {
                Text = btnText,
                FontFamily = fontFam,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Foreground = !string.IsNullOrEmpty(_cleanResultMsg)
                    ? new SolidColorBrush(coolAcc)
                    : new SolidColorBrush(dark ? Color.FromRgb(224, 242, 254) : Color.FromRgb(14, 116, 144)),
                VerticalAlignment = VerticalAlignment.Center
            };
            WeatherHelper.ApplyWin11Typography(_tbClean);
            cleanDock.Children.Add(_tbClean);
            cleanOuter.Children.Add(cleanDock);

            if (!string.IsNullOrEmpty(_cleanSubMsg) && !_isCleaning)
            {
                var tbSub = new TextBlock
                {
                    Text = _cleanSubMsg,
                    FontFamily = fontFam,
                    FontSize = 10.5,
                    Foreground = fgMut,
                    Margin = new Thickness(0, 3, 0, 0),
                    TextTrimming = TextTrimming.CharacterEllipsis
                };
                WeatherHelper.ApplyWin11Typography(tbSub);
                cleanOuter.Children.Add(tbSub);
            }
            cleanBtn.Child = cleanOuter;
            cleanBtn.ToolTip = "Pastron RAM, mbeturinat, aktivizon ftohjen dhe rregullat e gjumit.";

            cleanBtn.MouseEnter += (s, e) =>
            {
                if (!_isCleaning && string.IsNullOrEmpty(_cleanResultMsg))
                    cleanBtn.Background = new SolidColorBrush(Color.FromArgb(dark ? (byte)48 : (byte)36, coolAcc.R, coolAcc.G, coolAcc.B));
            };
            cleanBtn.MouseLeave += (s, e) =>
            {
                if (!_isCleaning && string.IsNullOrEmpty(_cleanResultMsg))
                    cleanBtn.Background = new SolidColorBrush(Color.FromArgb(dark ? (byte)28 : (byte)22, coolAcc.R, coolAcc.G, coolAcc.B));
            };
            cleanBtn.MouseLeftButtonUp += (s, e) =>
            {
                if (_isCleaning) return;
                _isCleaning = true;
                _coolBoostRemainingSec = 25;
                _pendingCleanResult = null;
                _cleanResultMsg = null;
                _cleanSubMsg = null;
                if (_cleanResetTimer != null) _cleanResetTimer.Stop();
                if (_coolBoostTimer != null) _coolBoostTimer.Stop();
                RebuildUI();

                // Kick off 10-second High-Speed Fan Cooling Burst immediately + run RAM/junk cleanup in background
                Task.Run(() =>
                {
                    WeatherHelper.SetAsusFanOnly(2); // Ramp ASUS fan to Performance/Max while CPU stays throttled cool
                    var res = WeatherHelper.CleanRamAndCoolLaptop();
                    int newRamPct; long aMb, tMb;
                    WeatherHelper.GetRamInfo(out newRamPct, out aMb, out tMb);
                    double? newTemp = WeatherHelper.GetLaptopTempC();
                    Dispatcher.BeginInvoke((Action)(() =>
                    {
                        _pendingCleanResult = res;
                        _ramUsedPct = newRamPct;
                        _laptopTempC = newTemp;
                        UpdateDynamicHeaderInPlace();
                    }));
                });

                _coolBoostTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.0) };
                _coolBoostTimer.Tick += (bs, be) =>
                {
                    _coolBoostRemainingSec--;
                    if (_coolBoostRemainingSec > 0)
                    {
                        if (_tbClean != null)
                            _tbClean.Text = string.Format("\u2744  Ventilatori MAX \u00B7 {0}s...", _coolBoostRemainingSec);
                        // Refresh live CPU temp every 2 seconds during the cooling blast
                        if (_coolBoostRemainingSec % 2 == 0)
                        {
                            Task.Run(() =>
                            {
                                double? tNow = WeatherHelper.GetLaptopTempC();
                                Dispatcher.BeginInvoke((Action)(() =>
                                {
                                    _laptopTempC = tNow;
                                    UpdateDynamicHeaderInPlace();
                                }));
                            });
                        }
                        return;
                    }

                    // 10 seconds done — revert ASUS fan cleanly back to Standard cool mode
                    _coolBoostTimer.Stop();
                    Task.Run(() =>
                    {
                        WeatherHelper.SetAsusFanOnly(0);
                        double? finalTemp = WeatherHelper.GetLaptopTempC();
                        int finalRamPct; long aMb, tMb;
                        WeatherHelper.GetRamInfo(out finalRamPct, out aMb, out tMb);
                        Dispatcher.BeginInvoke((Action)(() =>
                        {
                            _isCleaning = false;
                            _activeFanMode = 0; // Standard active cool
                            _laptopTempC = finalTemp;
                            _ramUsedPct = finalRamPct;

                            var res = _pendingCleanResult ?? new WeatherHelper.CleanResult();
                            string mainLine = res.FreedRamMB >= 10
                                ? string.Format("\u2713 +{0} MB RAM \u00B7 Ftohje OK", res.FreedRamMB)
                                : "\u2713 RAM & Ftohje OK";
                            _cleanResultMsg = mainLine;

                            var parts = new List<string>();
                            if (res.FreedDiskMB > 0) parts.Add(string.Format("Temp -{0} MB", res.FreedDiskMB));
                            if (!string.IsNullOrEmpty(res.TopProcessName))
                            {
                                string ramStr = res.TopProcessRamMB >= 1024
                                    ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.0} GB", res.TopProcessRamMB / 1024.0)
                                    : string.Format("{0} MB", res.TopProcessRamMB);
                                parts.Add(string.Format("Top: {0} ({1})", res.TopProcessName, ramStr));
                            }
                            parts.Add("Gjumi OK");
                            _cleanSubMsg = string.Join(" \u00B7 ", parts);
                            RebuildUI();

                            if (_cleanResetTimer != null) _cleanResetTimer.Stop();
                            _cleanResetTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(6.0) };
                            _cleanResetTimer.Tick += (ts, te) =>
                            {
                                _cleanResetTimer.Stop();
                                _cleanResultMsg = null;
                                _cleanSubMsg = null;
                                long a2, t2;
                                WeatherHelper.GetRamInfo(out _ramUsedPct, out a2, out t2);
                                RebuildUI();
                                Task.Run(() =>
                                {
                                    double? tc = WeatherHelper.GetLaptopTempC();
                                    Dispatcher.BeginInvoke((Action)(() =>
                                    {
                                        _laptopTempC = tc;
                                        UpdateDynamicHeaderInPlace();
                                    }));
                                });
                            };
                            _cleanResetTimer.Start();
                        }));
                    });
                };
                _coolBoostTimer.Start();
            };
            pwrStack.Children.Add(cleanBtn);

            pwrCard.Child = pwrStack;
            _contentStack.Children.Add(pwrCard);
        }
    }

    public class TrayWeatherHost : IDisposable
    {
        private readonly Dispatcher _dispatcher;
        private readonly System.Windows.Forms.NotifyIcon _notifyIcon;
        private readonly System.Windows.Forms.ContextMenuStrip _ctxMenu;
        private readonly System.Windows.Forms.ToolStripMenuItem _ctxHeader;
        private readonly DispatcherTimer _refreshTimer;
        private ForecastFlyoutWindow _flyout;
        private WeatherData _current;
        private bool _isFetching;
        private bool _acrylicEnabled = true;
        private IntPtr _fgHook = IntPtr.Zero;
        private NativeMethods.WinEventDelegate _winEventCb;
        private System.Drawing.Icon _currentTrayIcon;
        private bool _disposed;

        public TrayWeatherHost(Dispatcher dispatcher)
        {
            _dispatcher = dispatcher;

            // Context menu on right-click (Albanian)
            _ctxMenu = new System.Windows.Forms.ContextMenuStrip();
            _ctxHeader = new System.Windows.Forms.ToolStripMenuItem("Prishtin\u00EB \u2014 Duke ngarkuar...") { Enabled = false };
            var miShow = new System.Windows.Forms.ToolStripMenuItem("Shfaq Parashikimin");
            miShow.Click += (s, e) => _dispatcher.BeginInvoke((Action)ToggleFlyout);
            var miRefresh = new System.Windows.Forms.ToolStripMenuItem("P\u00EBrdit\u00EBso Tani");
            miRefresh.Click += (s, e) => _dispatcher.BeginInvoke((Action)RefreshAsync);
            var miGlass = new System.Windows.Forms.ToolStripMenuItem("Xham i tejduksh\u00EBm (Explorer)") { CheckOnClick = true, Checked = true };
            miGlass.Click += (s, e) =>
            {
                _acrylicEnabled = miGlass.Checked;
                int bt = _acrylicEnabled ? NativeMethods.DWMSBT_TRANSIENTWINDOW : NativeMethods.DWMSBT_MAINWINDOW;
                Task.Run(() => ApplyExplorerBackdropAll(bt));
            };
            var miExit = new System.Windows.Forms.ToolStripMenuItem("Mbylle");
            miExit.Click += (s, e) => _dispatcher.BeginInvoke((Action)(() => Application.Current.Shutdown()));

            _ctxMenu.Items.Add(_ctxHeader);
            _ctxMenu.Items.Add(new System.Windows.Forms.ToolStripSeparator());
            _ctxMenu.Items.Add(miShow);
            _ctxMenu.Items.Add(miRefresh);
            _ctxMenu.Items.Add(miGlass);
            _ctxMenu.Items.Add(new System.Windows.Forms.ToolStripSeparator());
            _ctxMenu.Items.Add(miExit);

            _currentTrayIcon = WeatherHelper.CreateTrayIcon(3, DateTime.Now.Hour >= 6 && DateTime.Now.Hour < 19);
            _notifyIcon = new System.Windows.Forms.NotifyIcon
            {
                Icon = _currentTrayIcon,
                Text = "PrishtinaWeather",
                ContextMenuStrip = _ctxMenu,
                Visible = true
            };
            _notifyIcon.MouseClick += (s, e) =>
            {
                if (e.Button == System.Windows.Forms.MouseButtons.Left)
                    _dispatcher.BeginInvoke((Action)ToggleFlyout);
            };

            // Auto-pin the icon directly into the visible Windows 11 tray next to Spotify
            Task.Run(() =>
            {
                Thread.Sleep(1500);
                WeatherHelper.PromoteTrayIconInWin11();
            });

            // Auto-refresh every 15 minutes
            _refreshTimer = new DispatcherTimer(DispatcherPriority.Normal, _dispatcher) { Interval = TimeSpan.FromMinutes(15) };
            _refreshTimer.Tick += (s, e) => RefreshAsync();
            _refreshTimer.Start();

            SystemEvents.PowerModeChanged += OnPowerModeChanged;
            SystemEvents.SessionSwitch += OnSessionSwitch;
            NetworkChange.NetworkAvailabilityChanged += OnNetworkChanged;

            StartExplorerAcrylicHook();
            RefreshAsync();
        }

        private void OnPowerModeChanged(object s, PowerModeChangedEventArgs e)
        {
            if (e.Mode == PowerModes.Suspend)
            {
                // Trim background RAM working sets right before hibernation -> smaller hiberfil.sys -> faster wake!
                Task.Run(() => WeatherHelper.QuickTrimForHibernate());
            }
            if (e.Mode == PowerModes.Resume)
            {
                _dispatcher.BeginInvoke((Action)RefreshAsync);
                // ASUS BIOS/EC often resets fan mode to Performance on sleep wake — restore user's preferred mode cleanly!
                Task.Run(() =>
                {
                    Thread.Sleep(1500);
                    WeatherHelper.SetPowerAndFanMode(WeatherHelper.GetPreferredMode());
                });
            }
            if (e.Mode == PowerModes.StatusChange)
            {
                // Re-sync AC/Battery Windows Power Mode overlay automatically on plug/unplug
                Task.Run(() => { Thread.Sleep(500); WeatherHelper.ApplyOverlayForMode(WeatherHelper.GetPreferredMode()); });
            }
        }

        private void OnSessionSwitch(object s, SessionSwitchEventArgs e)
        {
            if (e.Reason == SessionSwitchReason.SessionUnlock)
            {
                Task.Run(() =>
                {
                    Thread.Sleep(1000);
                    int pref = WeatherHelper.GetPreferredMode();
                    if (WeatherHelper.GetAsusFanMode() != pref)
                        WeatherHelper.SetPowerAndFanMode(pref);
                });
            }
        }

        private void OnNetworkChanged(object s, NetworkAvailabilityEventArgs e)
        {
            if (e.IsAvailable) _dispatcher.BeginInvoke((Action)RefreshAsync);
        }

        private void StartExplorerAcrylicHook()
        {
            try
            {
                Task.Run(() => ApplyExplorerBackdropAll(NativeMethods.DWMSBT_TRANSIENTWINDOW));
                _winEventCb = new NativeMethods.WinEventDelegate((hook, evt, hwnd, idObj, idChild, thread, time) =>
                {
                    if (!_acrylicEnabled || hwnd == IntPtr.Zero || idObj != 0) return;
                    IntPtr target = hwnd;
                    Task.Run(() => TryApplyExplorerBackdrop(target, NativeMethods.DWMSBT_TRANSIENTWINDOW));
                });
                // ONLY hook EVENT_SYSTEM_FOREGROUND (never EVENT_OBJECT_SHOW)
                _fgHook = NativeMethods.SetWinEventHook(NativeMethods.EVENT_SYSTEM_FOREGROUND, NativeMethods.EVENT_SYSTEM_FOREGROUND, IntPtr.Zero, _winEventCb, 0, 0, NativeMethods.WINEVENT_OUTOFCONTEXT);
            }
            catch { }
        }

        private static void TryApplyExplorerBackdrop(IntPtr hwnd, int backdropType)
        {
            try
            {
                var sb = new System.Text.StringBuilder(64);
                if (NativeMethods.GetClassName(hwnd, sb, 64) > 0 && sb.ToString() == "CabinetWClass")
                {
                    int val = backdropType;
                    NativeMethods.DwmSetWindowAttribute(hwnd, NativeMethods.DWMWA_SYSTEMBACKDROP_TYPE, ref val, sizeof(int));
                }
            }
            catch { }
        }

        private static void ApplyExplorerBackdropAll(int backdropType)
        {
            try
            {
                NativeMethods.EnumWindows((h, lp) =>
                {
                    if (NativeMethods.IsWindowVisible(h)) TryApplyExplorerBackdrop(h, backdropType);
                    return true;
                }, IntPtr.Zero);
            }
            catch { }
        }

        private void ToggleFlyout()
        {
            if (_flyout == null)
            {
                _flyout = new ForecastFlyoutWindow(RefreshAsync);
            }
            if (_flyout.IsVisible)
            {
                _flyout.Hide();
            }
            else if (_flyout.WasJustDeactivated())
            {
                // User clicked the tray icon while flyout was open; Deactivated already hid it
                return;
            }
            else
            {
                _flyout.UpdateData(_current);
                _flyout.ShowAboveRightTray();
            }
        }

        public void ApplyData(WeatherData wd)
        {
            _current = wd;
            if (wd == null || _disposed) return;

            _ctxHeader.Text = string.Format("Prishtin\u00EB: {0:0.0}\u00B0C ({1})", wd.Temp, wd.ConditionText);
            string tip = string.Format("Prishtin\u00EB: {0:0}\u00B0C \u00B7 {1}", Math.Round(wd.Temp), wd.ConditionText);
            if (tip.Length > 63) tip = tip.Substring(0, 63);
            _notifyIcon.Text = tip;

            try
            {
                var nextIcon = WeatherHelper.CreateTrayIcon(wd.WeatherCode, wd.IsDay);
                var oldIcon = _currentTrayIcon;
                _currentTrayIcon = nextIcon;
                _notifyIcon.Icon = nextIcon;
                if (oldIcon != null) oldIcon.Dispose();
            }
            catch { }

            // Pre-warm flyout once in background so even the very first click opens instantaneously!
            if (_flyout == null)
            {
                _flyout = new ForecastFlyoutWindow(RefreshAsync);
                _flyout.UpdateData(wd);
                _flyout.PrewarmAsync();
            }
            else
            {
                _flyout.UpdateData(wd);
            }
        }

        private void RefreshAsync()
        {
            if (_isFetching || _disposed) return;
            _isFetching = true;
            Task.Run(() =>
            {
                try { return WeatherHelper.FetchPrishtinaWeather(); }
                catch { return null; }
            }).ContinueWith(t =>
            {
                _dispatcher.BeginInvoke((Action)(() =>
                {
                    _isFetching = false;
                    if (_disposed) return;
                    var wd = t.Result;
                    if (wd == null)
                    {
                        if (_current == null)
                        {
                            var retry = new DispatcherTimer(DispatcherPriority.Normal, _dispatcher) { Interval = TimeSpan.FromSeconds(10) };
                            retry.Tick += (s, e) => { retry.Stop(); RefreshAsync(); };
                            retry.Start();
                        }
                        return;
                    }
                    ApplyData(wd);
                }));
            });
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            try { _refreshTimer.Stop(); } catch { }
            try { SystemEvents.PowerModeChanged -= OnPowerModeChanged; } catch { }
            try { SystemEvents.SessionSwitch -= OnSessionSwitch; } catch { }
            try { NetworkChange.NetworkAvailabilityChanged -= OnNetworkChanged; } catch { }
            if (_fgHook != IntPtr.Zero)
            {
                try { NativeMethods.UnhookWinEvent(_fgHook); } catch { }
                _fgHook = IntPtr.Zero;
            }
            try
            {
                _notifyIcon.Visible = false;
                _notifyIcon.Dispose();
            }
            catch { }
            try { if (_currentTrayIcon != null) _currentTrayIcon.Dispose(); } catch { }
            try { _ctxMenu.Dispose(); } catch { }
        }
    }

    public static class Program
    {
        private static Mutex _mutex;

        [STAThread]
        public static void Main(string[] args)
        {
            try { NativeMethods.SetProcessDpiAwarenessContext(NativeMethods.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2); } catch { }

            if (args.Length >= 2 && args[0].Equals("--preview", StringComparison.OrdinalIgnoreCase))
            {
                RenderPreviews(args[1]);
                return;
            }

            bool createdNew;
            _mutex = new Mutex(true, "Local\\PrishtinaWeatherTaskbar_SingleInstance", out createdNew);
            if (!createdNew) return;

            // Keep Intel GPU completely untouched & slash RAM (~166 MB -> ~20-40 MB) for this static widget
            RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;

            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            using (var host = new TrayWeatherHost(app.Dispatcher))
            {
                app.Exit += (s, e) => host.Dispose();
                app.Run();
            }
            GC.KeepAlive(_mutex);
        }

        private static void RenderPreviews(string outDir)
        {
            Directory.CreateDirectory(outDir);
            WeatherData wd = WeatherHelper.FetchPrishtinaWeather();
            var fontFam = new FontFamily("Segoe UI Variable Text, Segoe UI");

            // Render a 2x-DPI crisp simulated Windows 11 taskbar strip comparing our left widget vs clock
            var strip = new Grid { Width = 540, Height = 48, Background = new SolidColorBrush(Color.FromRgb(18, 30, 44)) };
            var dock = new DockPanel { LastChildFill = false, VerticalAlignment = VerticalAlignment.Center };

            // Left widget
            var pill = new Border
            {
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(10, 4, 12, 4),
                Margin = new Thickness(10, 0, 0, 0),
                Background = new SolidColorBrush(Color.FromArgb(18, 255, 255, 255))
            };
            var row = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            var img = new Image { Source = WeatherHelper.GetFluentIcon(wd.WeatherCode, wd.IsDay), Width = 24, Height = 24, Margin = new Thickness(0, 0, 9, 0) };
            RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
            var st = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            var t1 = new TextBlock { Text = string.Format("{0:0}\u00B0C", Math.Round(wd.Temp)), FontFamily = fontFam, FontSize = 12, Foreground = Brushes.White, LineStackingStrategy = LineStackingStrategy.BlockLineHeight, LineHeight = 16 };
            var t2 = new TextBlock { Text = wd.ConditionText, FontFamily = fontFam, FontSize = 11.5, Foreground = new SolidColorBrush(Color.FromArgb(215, 215, 224, 236)), LineStackingStrategy = LineStackingStrategy.BlockLineHeight, LineHeight = 15, Margin = new Thickness(0, 1, 0, 0) };
            WeatherHelper.ApplyWin11Typography(t1);
            WeatherHelper.ApplyWin11Typography(t2);
            st.Children.Add(t1);
            st.Children.Add(t2);
            row.Children.Add(img);
            row.Children.Add(st);
            pill.Child = row;
            DockPanel.SetDock(pill, Dock.Left);
            dock.Children.Add(pill);

            // Right simulated clock for exact side-by-side typography verification
            var clk = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) };
            var c1 = new TextBlock { Text = DateTime.Now.ToString("HH:mm"), FontFamily = fontFam, FontSize = 12, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Right, LineStackingStrategy = LineStackingStrategy.BlockLineHeight, LineHeight = 16 };
            var c2 = new TextBlock { Text = DateTime.Now.ToString("dd-MMM-yy"), FontFamily = fontFam, FontSize = 12, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Right, LineStackingStrategy = LineStackingStrategy.BlockLineHeight, LineHeight = 16 };
            WeatherHelper.ApplyWin11Typography(c1);
            WeatherHelper.ApplyWin11Typography(c2);
            clk.Children.Add(c1);
            clk.Children.Add(c2);
            DockPanel.SetDock(clk, Dock.Right);
            dock.Children.Add(clk);

            strip.Children.Add(dock);
            strip.Measure(new Size(540, 48));
            strip.Arrange(new Rect(0, 0, 540, 48));
            strip.UpdateLayout();

            var rtb = new RenderTargetBitmap(1080, 96, 192, 192, PixelFormats.Pbgra32);
            rtb.Render(strip);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(rtb));
            using (var fs = File.Create(Path.Combine(outDir, "left_widget_preview.png")))
                enc.Save(fs);

            // Also render the updated flyout popup with bottom Power & Thermal switcher
            var fly = new ForecastFlyoutWindow(null);
            fly.UpdateData(wd);
            fly.SetPreviewState(WeatherHelper.GetAsusFanMode(), WeatherHelper.GetLaptopTempC() ?? 48);
            fly.Measure(new Size(356, double.PositiveInfinity));
            fly.Arrange(new Rect(0, 0, 356, fly.DesiredSize.Height));
            fly.UpdateLayout();
            var el = (FrameworkElement)fly.Content;
            el.Measure(new Size(356, double.PositiveInfinity));
            el.Arrange(new Rect(0, 0, 356, el.DesiredSize.Height));
            el.UpdateLayout();
            int fw = (int)Math.Ceiling(el.ActualWidth * 2);
            int fh = (int)Math.Ceiling(el.ActualHeight * 2);
            var rtb2 = new RenderTargetBitmap(Math.Max(1, fw), Math.Max(1, fh), 192, 192, PixelFormats.Pbgra32);
            rtb2.Render(el);
            var enc2 = new PngBitmapEncoder();
            enc2.Frames.Add(BitmapFrame.Create(rtb2));
            using (var fs2 = File.Create(Path.Combine(outDir, "flyout_v2_preview.png")))
                enc2.Save(fs2);
        }
    }
}
