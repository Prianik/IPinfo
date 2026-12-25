using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Text;
using System.Threading;

namespace IpInfoWidget
{
    internal static class Native
    {
        // Window styles / constants
        public const int GWL_EXSTYLE = -20;
        public const int GWLP_HWNDPARENT = -8;
        public const int WS_EX_TOPMOST = 0x00000008;
        public const int WS_EX_TRANSPARENT = 0x00000020;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_LAYERED = 0x00080000;
        public const int WS_EX_NOACTIVATE = 0x08000000;
        public const int WS_POPUP = unchecked((int)0x80000000);

        public const int SW_SHOWNOACTIVATE = 4;
        public const int SW_RESTORE = 9;

        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_SHOWWINDOW = 0x0040;
        public const uint SWP_HIDEWINDOW = 0x0080;
        public const uint SWP_NOOWNERZORDER = 0x0200;

        public const uint GW_HWNDPREV = 3;
        public const uint GW_OWNER = 4;
        public const uint GA_ROOT = 2;

        public const uint WM_DESTROY = 0x0002;
        public const uint WM_SIZE = 0x0005;
        public const uint WM_CLOSE = 0x0010;
        public const uint WM_SHOWWINDOW = 0x0018;
        public const uint WM_SETTINGCHANGE = 0x001A;
        public const uint WM_MOUSEACTIVATE = 0x0021;
        public const uint WM_WINDOWPOSCHANGING = 0x0046;
        public const uint WM_DISPLAYCHANGE = 0x007E;
        public const uint WM_NCHITTEST = 0x0084;
        public const uint WM_SYSCOMMAND = 0x0112;
        public const uint WM_TIMER = 0x0113;
        public const uint WM_POWERBROADCAST = 0x0218;
        public const uint WM_DPICHANGED = 0x02E0;
        public const uint WM_APP_REASSERT = 0x8001;

        public const int SIZE_MINIMIZED = 1;
        public const int SC_MINIMIZE = 0xF020;
        public const int MA_NOACTIVATE = 3;
        public const int HTTRANSPARENT = -1;
        public const int PBT_APMRESUMEAUTOMATIC = 0x0012;

        public const uint SPI_GETWORKAREA = 0x0030;

        public const uint EVENT_SYSTEM_FOREGROUND = 0x0003;
        public const uint EVENT_SYSTEM_MINIMIZESTART = 0x0016;
        public const uint EVENT_SYSTEM_MINIMIZEEND = 0x0017;
        public const uint WINEVENT_OUTOFCONTEXT = 0x0000;
        public const uint WINEVENT_SKIPOWNPROCESS = 0x0002;

        public const int ULW_ALPHA = 2;
        public const byte AC_SRC_OVER = 0;
        public const byte AC_SRC_ALPHA = 1;

        public const uint DESKTOP_WORKER_MESSAGE = 0x052C;
        public const uint SMTO_ABORTIFHUNG = 0x0002;
        public const uint PROCESS_TERMINATE = 0x0001;
        public const uint PROCESS_SYNCHRONIZE = 0x00100000;

        // Service constants
        public const uint SC_MANAGER_ALL_ACCESS = 0xF003F;
        public const uint SERVICE_ALL_ACCESS = 0xF01FF;
        public const uint SERVICE_WIN32_OWN_PROCESS = 0x00000010;
        public const uint SERVICE_AUTO_START = 2;
        public const uint SERVICE_NO_CHANGE = 0xFFFFFFFF;
        public const uint SERVICE_ERROR_NORMAL = 1;
        public const uint SERVICE_CONTROL_STOP = 1;
        public const uint SERVICE_STOPPED = 1;
        public const uint SERVICE_STOP_PENDING = 3;
        public const uint SERVICE_RUNNING = 4;
        public const uint SERVICE_CONFIG_DESCRIPTION = 1;
        public const uint SERVICE_CONFIG_FAILURE_ACTIONS = 2;
        public const uint SERVICE_QUERY_STATUS = 0x0004;
        public const uint SERVICE_STOP = 0x0020;
        public const uint DELETE = 0x00010000;
        public const int ERROR_ACCESS_DENIED = 5;
        public const int ERROR_SERVICE_ALREADY_RUNNING = 1056;
        public const int ERROR_SERVICE_DOES_NOT_EXIST = 1060;
        public const int ERROR_SERVICE_MARKED_FOR_DELETE = 1072;
        public const int ERROR_SERVICE_EXISTS = 1073;
        public const uint WAIT_TIMEOUT_CODE = 0x00000102;

        public const uint TOKEN_ADJUST_PRIVILEGES = 0x0020;
        public const uint TOKEN_QUERY = 0x0008;
        public const uint SE_PRIVILEGE_ENABLED = 0x00000002;

        // Delegates
        public delegate IntPtr WndProcDelegate(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);
        public delegate void WinEventDelegate(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime);
        public delegate bool EnumWindowsDelegate(IntPtr hwnd, IntPtr lParam);

        public static int LowWord(IntPtr value)
        {
            return (int)((long)value & 0xFFFF);
        }

        public static int HiWord(IntPtr value)
        {
            return (int)(((long)value >> 16) & 0xFFFF);
        }

        // Structs
        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
            public POINT(int x, int y) { X = x; Y = y; }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE
        {
            public int CX;
            public int CY;
            public SIZE(int cx, int cy) { CX = cx; CY = cy; }
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct WNDCLASSEX
        {
            public uint cbSize;
            public uint style;
            public IntPtr lpfnWndProc;
            public int cbClsExtra;
            public int cbWndExtra;
            public IntPtr hInstance;
            public IntPtr hIcon;
            public IntPtr hCursor;
            public IntPtr hbrBackground;
            public string lpszMenuName;
            public string lpszClassName;
            public IntPtr hIconSm;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSG
        {
            public IntPtr hwnd;
            public uint message;
            public IntPtr wParam;
            public IntPtr lParam;
            public uint time;
            public POINT pt;
            public uint lPrivate;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct WINDOWPOS
        {
            public IntPtr hwnd;
            public IntPtr hwndInsertAfter;
            public int x;
            public int y;
            public int cx;
            public int cy;
            public uint flags;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MIB_IPFORWARDROW
        {
            public uint dwForwardDest;
            public uint dwForwardMask;
            public uint dwForwardPolicy;
            public uint dwForwardNextHop;
            public uint dwForwardIfIndex;
            public uint dwForwardType;
            public uint dwForwardProto;
            public uint dwForwardAge;
            public uint dwForwardNextHopAS;
            public uint dwForwardMetric1;
            public uint dwForwardMetric2;
            public uint dwForwardMetric3;
            public uint dwForwardMetric4;
            public uint dwForwardMetric5;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SERVICE_STATUS
        {
            public uint dwServiceType;
            public uint dwCurrentState;
            public uint dwControlsAccepted;
            public uint dwWin32ExitCode;
            public uint dwServiceSpecificExitCode;
            public uint dwCheckPoint;
            public uint dwWaitHint;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct SERVICE_DESCRIPTION
        {
            [MarshalAs(UnmanagedType.LPWStr)]
            public string lpDescription;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SC_ACTION
        {
            public uint Type;
            public uint Delay;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SERVICE_FAILURE_ACTIONS
        {
            public uint dwResetPeriod;
            public IntPtr lpRebootMsg;
            public IntPtr lpCommandLine;
            public uint cActions;
            public IntPtr lpsaActions;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct LUID
        {
            public uint LowPart;
            public int HighPart;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct LUID_AND_ATTRIBUTES
        {
            public LUID Luid;
            public uint Attributes;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct TOKEN_PRIVILEGES
        {
            public uint PrivilegeCount;
            public LUID_AND_ATTRIBUTES Privileges;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct STARTUPINFO
        {
            public int cb;
            public string lpReserved;
            public string lpDesktop;
            public string lpTitle;
            public int dwX;
            public int dwY;
            public int dwXSize;
            public int dwYSize;
            public int dwXCountChars;
            public int dwYCountChars;
            public int dwFillAttribute;
            public int dwFlags;
            public short wShowWindow;
            public short cbReserved2;
            public IntPtr lpReserved2;
            public IntPtr hStdInput;
            public IntPtr hStdOutput;
            public IntPtr hStdError;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct PROCESS_INFORMATION
        {
            public IntPtr hProcess;
            public IntPtr hThread;
            public int dwProcessId;
            public int dwThreadId;
        }

        // user32
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "RegisterClassExW")]
        public static extern ushort RegisterClassEx(ref WNDCLASSEX wc);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "CreateWindowExW")]
        public static extern IntPtr CreateWindowEx(int exStyle, string className, string windowName, int style, int x, int y, int width, int height, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);

        [DllImport("user32.dll")]
        public static extern IntPtr DefWindowProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool DestroyWindow(IntPtr hwnd);

        [DllImport("user32.dll")]
        public static extern int GetMessage(out MSG msg, IntPtr hwnd, uint min, uint max);

        [DllImport("user32.dll")]
        public static extern bool TranslateMessage(ref MSG msg);

        [DllImport("user32.dll")]
        public static extern IntPtr DispatchMessage(ref MSG msg);

        [DllImport("user32.dll")]
        public static extern void PostQuitMessage(int code);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "PostMessageW")]
        public static extern bool PostMessage(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hwnd, int cmd);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int cx, int cy, uint flags);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hwnd);

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hwnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindow(IntPtr hwnd, uint cmd);

        [DllImport("user32.dll")]
        public static extern int GetWindowLong(IntPtr hwnd, int index);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetClassNameW")]
        public static extern int GetClassName(IntPtr hwnd, StringBuilder sb, int maxCount);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize, IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int flags);

        [DllImport("user32.dll")]
        public static extern IntPtr GetDC(IntPtr hwnd);

        [DllImport("user32.dll")]
        public static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern UIntPtr SetTimer(IntPtr hwnd, UIntPtr id, uint elapse, IntPtr timerProc);

        [DllImport("user32.dll")]
        public static extern bool KillTimer(IntPtr hwnd, UIntPtr id);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "SystemParametersInfoW")]
        public static extern bool SystemParametersInfo(uint action, uint param, out RECT rect, uint winIni);

        [DllImport("user32.dll")]
        public static extern int GetSystemMetrics(int index);

        [DllImport("user32.dll")]
        public static extern IntPtr SetWinEventHook(uint eventMin, uint eventMax, IntPtr hmodWinEventProc, WinEventDelegate lpfnWinEventProc, uint idProcess, uint idThread, uint flags);

        [DllImport("user32.dll")]
        public static extern bool UnhookWinEvent(IntPtr hWinEventHook);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "FindWindowW")]
        public static extern IntPtr FindWindow(string className, string windowName);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "FindWindowExW")]
        public static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string className, string windowName);

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsDelegate callback, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern IntPtr GetAncestor(IntPtr hwnd, uint flags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "SetWindowLongPtrW")]
        public static extern IntPtr SetWindowLongPtr(IntPtr hwnd, int index, IntPtr newValue);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "SendMessageTimeoutW")]
        public static extern IntPtr SendMessageTimeout(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam, uint flags, uint timeout, out IntPtr result);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr value);

        [DllImport("user32.dll")]
        public static extern int GetDpiForWindow(IntPtr hwnd);

        [DllImport("user32.dll")]
        public static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint flags);

        // shcore (Windows 8.1+)
        [DllImport("shcore.dll")]
        public static extern int SetProcessDpiAwareness(int value);

        [DllImport("shcore.dll")]
        public static extern int GetDpiForMonitor(IntPtr hmonitor, int dpiType, out uint dpiX, out uint dpiY);

        // gdi32
        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateCompatibleDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        public static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr obj);

        [DllImport("gdi32.dll")]
        public static extern int GetDeviceCaps(IntPtr hdc, int index);

        // iphlpapi
        [DllImport("iphlpapi.dll")]
        public static extern uint GetBestRoute(uint dwDestAddr, uint dwSourceAddr, out MIB_IPFORWARDROW bestRoute);

        [DllImport("iphlpapi.dll")]
        public static extern uint GetIpAddrTable(IntPtr pIpAddrTable, ref int pdwSize, bool bOrder);

        // kernel32
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "GetModuleHandleW")]
        public static extern IntPtr GetModuleHandle(string moduleName);

        [DllImport("kernel32.dll")]
        public static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(uint desiredAccess, bool inheritHandle, uint processId);

        [DllImport("kernel32.dll")]
        public static extern bool SetProcessWorkingSetSize(IntPtr process, IntPtr minimumWorkingSetSize, IntPtr maximumWorkingSetSize);

        [DllImport("kernel32.dll")]
        public static extern IntPtr GetStdHandle(int index);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool AttachConsole(int processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CloseHandle(IntPtr handle);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern uint WaitForSingleObject(IntPtr handle, uint milliseconds);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool TerminateProcess(IntPtr process, uint exitCode);

        [DllImport("kernel32.dll")]
        public static extern uint WTSGetActiveConsoleSessionId();

        // advapi32
        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool OpenProcessToken(IntPtr process, uint desiredAccess, out IntPtr token);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "LookupPrivilegeValueW")]
        public static extern bool LookupPrivilegeValue(string systemName, string name, out LUID luid);

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool AdjustTokenPrivileges(IntPtr token, bool disableAll, ref TOKEN_PRIVILEGES newState, int bufferLength, IntPtr previousState, IntPtr returnLength);

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool DuplicateTokenEx(IntPtr existingToken, uint desiredAccess, IntPtr tokenAttributes, int impersonationLevel, int tokenType, out IntPtr newToken);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "CreateProcessAsUserW")]
        public static extern bool CreateProcessAsUser(IntPtr token, string applicationName, StringBuilder commandLine, IntPtr processAttributes, IntPtr threadAttributes, bool inheritHandles, uint creationFlags, IntPtr environment, string currentDirectory, ref STARTUPINFO startupInfo, out PROCESS_INFORMATION processInformation);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "OpenSCManagerW")]
        public static extern IntPtr OpenSCManager(string machineName, string databaseName, uint desiredAccess);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "CreateServiceW")]
        public static extern IntPtr CreateService(IntPtr scm, string serviceName, string displayName, uint desiredAccess, uint serviceType, uint startType, uint errorControl, string binaryPathName, string loadOrderGroup, IntPtr tagId, string dependencies, string serviceStartName, string password);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "OpenServiceW")]
        public static extern IntPtr OpenService(IntPtr scm, string serviceName, uint desiredAccess);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "StartServiceW")]
        public static extern bool StartService(IntPtr service, int numArgs, IntPtr args);

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool ControlService(IntPtr service, uint control, out SERVICE_STATUS status);

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool DeleteService(IntPtr service);

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool CloseServiceHandle(IntPtr handle);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "ChangeServiceConfigW")]
        public static extern bool ChangeServiceConfig(IntPtr service, uint serviceType, uint startType, uint errorControl, string binaryPathName, string loadOrderGroup, IntPtr tagId, string dependencies, string serviceStartName, string password, string displayName);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "ChangeServiceConfig2W")]
        public static extern bool ChangeServiceConfig2(IntPtr service, uint infoLevel, IntPtr info);

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool QueryServiceStatus(IntPtr service, out SERVICE_STATUS status);

        // wtsapi32
        [DllImport("wtsapi32.dll", SetLastError = true)]
        public static extern bool WTSQueryUserToken(int sessionId, out IntPtr token);

        // userenv
        [DllImport("userenv.dll", SetLastError = true)]
        public static extern bool CreateEnvironmentBlock(out IntPtr environment, IntPtr token, bool inherit);

        [DllImport("userenv.dll", SetLastError = true)]
        public static extern bool DestroyEnvironmentBlock(IntPtr environment);

        public static void TrimWorkingSet()
        {
            try
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                SetProcessWorkingSetSize(GetCurrentProcess(), new IntPtr(-1), new IntPtr(-1));
            }
            catch
            {
            }
        }
    }

    internal sealed class InfoRow
    {
        public readonly string Label;
        public readonly string Value;
        public readonly Color Color;
        public readonly bool ExtraGap;

        public InfoRow(string label, string value, Color color, bool extraGap)
        {
            Label = label;
            Value = value;
            Color = color;
            ExtraGap = extraGap;
        }
    }

    internal static class InfoData
    {
        public static readonly Color Teal = Color.FromArgb(255, 80, 200, 210);
        public static readonly Color Yellow = Color.FromArgb(255, 255, 235, 0);

        private const string HostStoragePath = @"C:\ProgramData\aspia\host_storage.ini";

        public static List<InfoRow> Collect()
        {
            List<InfoRow> rows = new List<InfoRow>();
            rows.Add(new InfoRow("Computer", Environment.MachineName, Teal, false));
            rows.Add(new InfoRow("User", Environment.UserName, Teal, false));
            rows.Add(new InfoRow("IP address", GetPrimaryIPv4(), Yellow, false));
            string hostId = ReadHostId();
            if (hostId != null)
            {
                rows.Add(new InfoRow("ID", hostId, Teal, true));
            }
            return rows;
        }

        private static bool IsUsableIPv4(uint address)
        {
            if (address == 0) return false;
            byte first = (byte)(address & 0xFF);
            byte second = (byte)((address >> 8) & 0xFF);
            if (first == 127) return false;              // loopback 127.0.0.0/8
            if (first == 169 && second == 254) return false; // APIPA 169.254.0.0/16
            return true;
        }

        private static string FormatIPv4(uint address)
        {
            return ((address) & 0xFF).ToString() + "." +
                   ((address >> 8) & 0xFF).ToString() + "." +
                   ((address >> 16) & 0xFF).ToString() + "." +
                   ((address >> 24) & 0xFF).ToString();
        }

        public static string GetPrimaryIPv4()
        {
            uint bestIfIndex = 0;
            try
            {
                Native.MIB_IPFORWARDROW route;
                if (Native.GetBestRoute(0, 0, out route) == 0)
                {
                    bestIfIndex = route.dwForwardIfIndex;
                }
            }
            catch
            {
            }

            string tableFallback = null;
            IntPtr buffer = IntPtr.Zero;
            try
            {
                int size = 0;
                Native.GetIpAddrTable(IntPtr.Zero, ref size, false);
                if (size > 0)
                {
                    buffer = Marshal.AllocHGlobal(size);
                    if (Native.GetIpAddrTable(buffer, ref size, false) == 0)
                    {
                        int count = Marshal.ReadInt32(buffer);
                        const int rowSize = 24; // MIB_IPADDRROW
                        for (int i = 0; i < count; i++)
                        {
                            IntPtr row = new IntPtr(buffer.ToInt64() + 4 + i * rowSize);
                            uint address = unchecked((uint)Marshal.ReadInt32(row, 0));
                            uint ifIndex = unchecked((uint)Marshal.ReadInt32(row, 4));
                            if (!IsUsableIPv4(address)) continue;
                            if (bestIfIndex != 0 && ifIndex == bestIfIndex)
                            {
                                return FormatIPv4(address);
                            }
                            if (tableFallback == null)
                            {
                                tableFallback = FormatIPv4(address);
                            }
                        }
                    }
                }
            }
            catch
            {
            }
            finally
            {
                if (buffer != IntPtr.Zero) Marshal.FreeHGlobal(buffer);
            }

            // Fallback: active non-loopback, non-APIPA IPv4 adapters.
            string firstCandidate = null;
            string matchingCandidate = null;
            try
            {
                NetworkInterface[] adapters = NetworkInterface.GetAllNetworkInterfaces();
                for (int i = 0; i < adapters.Length; i++)
                {
                    NetworkInterface adapter = adapters[i];
                    if (adapter.OperationalStatus != OperationalStatus.Up) continue;
                    if (adapter.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    if (adapter.NetworkInterfaceType == NetworkInterfaceType.Tunnel) continue;
                    UnicastIPAddressInformationCollection addresses = adapter.GetIPProperties().UnicastAddresses;
                    bool sameAsDefaultRoute = false;
                    if (bestIfIndex != 0)
                    {
                        try
                        {
                            IPv4InterfaceProperties v4 = adapter.GetIPProperties().GetIPv4Properties();
                            sameAsDefaultRoute = v4 != null && (uint)v4.Index == bestIfIndex;
                        }
                        catch
                        {
                        }
                    }
                    foreach (UnicastIPAddressInformation unicast in addresses)
                    {
                        if (unicast.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                        byte[] bytes = unicast.Address.GetAddressBytes();
                        if (bytes.Length != 4) continue;
                        if (bytes[0] == 127) continue;
                        if (bytes[0] == 169 && bytes[1] == 254) continue;
                        string candidate = bytes[0] + "." + bytes[1] + "." + bytes[2] + "." + bytes[3];
                        if (sameAsDefaultRoute && matchingCandidate == null)
                        {
                            matchingCandidate = candidate;
                        }
                        if (firstCandidate == null)
                        {
                            firstCandidate = candidate;
                        }
                    }
                }
            }
            catch
            {
            }

            if (matchingCandidate != null) return matchingCandidate;
            if (tableFallback != null) return tableFallback;
            if (firstCandidate != null) return firstCandidate;
            return "0.0.0.0";
        }

        public static string ReadHostId()
        {
            try
            {
                if (!File.Exists(HostStoragePath)) return null;
                string section = string.Empty;
                using (FileStream stream = new FileStream(HostStoragePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8, true))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        line = line.Trim();
                        if (line.Length == 0) continue;
                        if (line[0] == ';' || line[0] == '#') continue;
                        if (line[0] == '[')
                        {
                            int close = line.IndexOf(']');
                            section = close > 0 ? line.Substring(1, close - 1).Trim() : string.Empty;
                            continue;
                        }
                        if (!string.Equals(section, "General", StringComparison.OrdinalIgnoreCase)) continue;
                        int eq = line.IndexOf('=');
                        if (eq <= 0) continue;
                        string key = line.Substring(0, eq).Trim();
                        if (!string.Equals(key, "host_id", StringComparison.OrdinalIgnoreCase)) continue;
                        string value = line.Substring(eq + 1).Trim();
                        if (value.Length >= 2 &&
                            ((value[0] == '"' && value[value.Length - 1] == '"') ||
                             (value[0] == '\'' && value[value.Length - 1] == '\'')))
                        {
                            value = value.Substring(1, value.Length - 2).Trim();
                        }
                        if (value.Length == 0) return null;
                        return value;
                    }
                }
            }
            catch
            {
            }
            return null;
        }
    }

    internal sealed class WidgetWindow
    {
        private const string ClassName = "IpInfoWidgetClass";
        private const string WindowTitle = "IPInfoWidget";

        private const uint TIMER_UPDATE = 1;
        private const uint TIMER_WATCHDOG = 2;
        private const uint UPDATE_INTERVAL_MS = 5 * 60 * 1000;
        private const uint WATCHDOG_INTERVAL_MS = 500;

        private readonly bool _shadow;
        private readonly Native.WndProcDelegate _wndProcDelegate;
        private readonly Native.WinEventDelegate _winEventDelegate;

        private IntPtr _hwnd;
        private IntPtr _instance;
        private Bitmap _bitmap;
        private int _dpiX = 96;
        private int _dpiY = 96;
        private bool _timersStarted;
        private bool _needsPlacement;
        private bool _closing;
        private IntPtr _hookForeground;
        private IntPtr _hookMinimize;
        private List<InfoRow> _rows;
        private static IntPtr _desktopHost;
        private static IntPtr _requestedWorkerForProgman;

        public WidgetWindow(bool shadow)
        {
            _shadow = shadow;
            _wndProcDelegate = new Native.WndProcDelegate(WndProc);
            _winEventDelegate = new Native.WinEventDelegate(OnWinEvent);
        }

        public void Run()
        {
            _instance = Native.GetModuleHandle(null);
            RegisterWindowClass();

            // React immediately when the desktop is raised (Win+D) or windows are minimized.
            _hookForeground = Native.SetWinEventHook(Native.EVENT_SYSTEM_FOREGROUND, Native.EVENT_SYSTEM_FOREGROUND,
                IntPtr.Zero, _winEventDelegate, 0, 0, Native.WINEVENT_OUTOFCONTEXT | Native.WINEVENT_SKIPOWNPROCESS);
            _hookMinimize = Native.SetWinEventHook(Native.EVENT_SYSTEM_MINIMIZESTART, Native.EVENT_SYSTEM_MINIMIZEEND,
                IntPtr.Zero, _winEventDelegate, 0, 0, Native.WINEVENT_OUTOFCONTEXT | Native.WINEVENT_SKIPOWNPROCESS);

            while (!_closing)
            {
                if (!CreateWidgetWindow())
                {
                    Thread.Sleep(500);
                    continue;
                }

                Native.MSG msg;
                while (Native.GetMessage(out msg, IntPtr.Zero, 0, 0) > 0)
                {
                    Native.TranslateMessage(ref msg);
                    Native.DispatchMessage(ref msg);
                }

                if (_hwnd != IntPtr.Zero)
                {
                    IntPtr old = _hwnd;
                    _hwnd = IntPtr.Zero;
                    Native.DestroyWindow(old);
                }
                DisposeBitmap();
                if (!_closing)
                {
                    // Explorer may be restarting: wait for the new desktop to appear.
                    Thread.Sleep(300);
                }
            }

            if (_hookForeground != IntPtr.Zero)
            {
                Native.UnhookWinEvent(_hookForeground);
                _hookForeground = IntPtr.Zero;
            }
            if (_hookMinimize != IntPtr.Zero)
            {
                Native.UnhookWinEvent(_hookMinimize);
                _hookMinimize = IntPtr.Zero;
            }
            DisposeBitmap();
        }

        private void RegisterWindowClass()
        {
            Native.WNDCLASSEX wc = new Native.WNDCLASSEX();
            wc.cbSize = (uint)Marshal.SizeOf(typeof(Native.WNDCLASSEX));
            wc.style = 0;
            wc.lpfnWndProc = Marshal.GetFunctionPointerForDelegate(_wndProcDelegate);
            wc.hInstance = _instance;
            wc.lpszClassName = ClassName;
            if (Native.RegisterClassEx(ref wc) == 0)
            {
                int regErr = Marshal.GetLastWin32Error();
                if (regErr != 1410) // ERROR_CLASS_ALREADY_EXISTS
                {
                    throw new InvalidOperationException("RegisterClassEx failed: " + regErr);
                }
            }
        }

        private bool CreateWidgetWindow()
        {
            IntPtr host = FindDesktopHost();
            if (host == IntPtr.Zero) return false;

            // No WS_EX_TOPMOST: the widget lives in the desktop owner group, so normal windows cover it.
            int exStyle = Native.WS_EX_TOOLWINDOW | Native.WS_EX_LAYERED |
                          Native.WS_EX_TRANSPARENT | Native.WS_EX_NOACTIVATE;
            IntPtr hwnd = Native.CreateWindowEx(exStyle, ClassName, WindowTitle, Native.WS_POPUP,
                                                0, 0, 1, 1, IntPtr.Zero, IntPtr.Zero, _instance, IntPtr.Zero);
            if (hwnd == IntPtr.Zero) return false;

            _hwnd = hwnd;
            _timersStarted = false;
            _needsPlacement = true;
            Native.SetWindowLongPtr(_hwnd, Native.GWLP_HWNDPARENT, host);

            GetCurrentDpi(hwnd, out _dpiX, out _dpiY);
            UpdateDataAndRender();

            Native.SetTimer(hwnd, new UIntPtr(TIMER_UPDATE), UPDATE_INTERVAL_MS, IntPtr.Zero);
            Native.SetTimer(hwnd, new UIntPtr(TIMER_WATCHDOG), WATCHDOG_INTERVAL_MS, IntPtr.Zero);
            _timersStarted = true;
            return true;
        }

        private void DisposeBitmap()
        {
            if (_bitmap != null)
            {
                _bitmap.Dispose();
                _bitmap = null;
            }
        }

        private void OnWinEvent(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime)
        {
            if (_hwnd != IntPtr.Zero)
            {
                Native.PostMessage(_hwnd, Native.WM_APP_REASSERT, IntPtr.Zero, IntPtr.Zero);
            }
        }

        private IntPtr WndProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            try
            {
                switch (msg)
                {
                    case Native.WM_WINDOWPOSCHANGING:
                        {
                            // Show Desktop must never hide the widget; z-order is managed by
                            // owning the window to the desktop (no WS_EX_TOPMOST).
                            Native.WINDOWPOS pos = (Native.WINDOWPOS)Marshal.PtrToStructure(lParam, typeof(Native.WINDOWPOS));
                            if ((pos.flags & Native.SWP_HIDEWINDOW) != 0)
                            {
                                pos.flags &= ~Native.SWP_HIDEWINDOW;
                                Marshal.StructureToPtr(pos, lParam, false);
                            }
                            return IntPtr.Zero;
                        }

                    case Native.WM_SYSCOMMAND:
                        if ((Native.LowWord(wParam) & 0xFFF0) == Native.SC_MINIMIZE)
                        {
                            return IntPtr.Zero;
                        }
                        break;

                    case Native.WM_MOUSEACTIVATE:
                        return new IntPtr(Native.MA_NOACTIVATE);

                    case Native.WM_NCHITTEST:
                        return new IntPtr(Native.HTTRANSPARENT);

                    case Native.WM_SHOWWINDOW:
                        if (wParam == IntPtr.Zero)
                        {
                            PostReassert();
                        }
                        return IntPtr.Zero;

                    case Native.WM_SIZE:
                        if (Native.LowWord(wParam) == Native.SIZE_MINIMIZED)
                        {
                            PostReassert();
                        }
                        return IntPtr.Zero;

                    case Native.WM_TIMER:
                        {
                            uint timerId = (uint)((long)wParam & 0xFFFFFFFF);
                            if (timerId == TIMER_UPDATE)
                            {
                                UpdateDataAndRender();
                            }
                            else if (timerId == TIMER_WATCHDOG)
                            {
                                EnsureDesktopPlacement();
                            }
                            return IntPtr.Zero;
                        }

                    case Native.WM_APP_REASSERT:
                        EnsureDesktopPlacement();
                        return IntPtr.Zero;

                    case Native.WM_DPICHANGED:
                        {
                            int newDpiX = Native.LowWord(wParam);
                            int newDpiY = Native.HiWord(wParam);
                            if (newDpiX > 0 && newDpiY > 0)
                            {
                                _dpiX = newDpiX;
                                _dpiY = newDpiY;
                            }
                            else
                            {
                                GetCurrentDpi(hwnd, out _dpiX, out _dpiY);
                            }
                            RenderAndPlace();
                            return IntPtr.Zero;
                        }

                    case Native.WM_DISPLAYCHANGE:
                    case Native.WM_SETTINGCHANGE:
                        RefreshEnvironment();
                        return IntPtr.Zero;

                    case Native.WM_POWERBROADCAST:
                        if (Native.LowWord(wParam) == Native.PBT_APMRESUMEAUTOMATIC)
                        {
                            UpdateDataAndRender();
                        }
                        return IntPtr.Zero;

                    case Native.WM_CLOSE:
                        _closing = true;
                        Native.DestroyWindow(hwnd);
                        return IntPtr.Zero;

                    case Native.WM_DESTROY:
                        if (_timersStarted)
                        {
                            Native.KillTimer(hwnd, new UIntPtr(TIMER_UPDATE));
                            Native.KillTimer(hwnd, new UIntPtr(TIMER_WATCHDOG));
                            _timersStarted = false;
                        }
                        if (_hwnd == hwnd) _hwnd = IntPtr.Zero;
                        Native.PostQuitMessage(0);
                        return IntPtr.Zero;
                }
            }
            catch
            {
                // Keep the message loop alive.
            }
            return Native.DefWindowProc(hwnd, msg, wParam, lParam);
        }

        private void PostReassert()
        {
            if (_hwnd != IntPtr.Zero)
            {
                Native.PostMessage(_hwnd, Native.WM_APP_REASSERT, IntPtr.Zero, IntPtr.Zero);
            }
        }

        private void UpdateDataAndRender()
        {
            try
            {
                _rows = InfoData.Collect();
                RenderAndPlace();
                Native.TrimWorkingSet();
            }
            catch
            {
            }
        }

        private void RefreshEnvironment()
        {
            try
            {
                int dx, dy;
                GetCurrentDpi(_hwnd, out dx, out dy);
                if (dx != _dpiX || dy != _dpiY)
                {
                    _dpiX = dx;
                    _dpiY = dy;
                    RenderAndPlace();
                }
                else
                {
                    PlaceCurrent();
                }
            }
            catch
            {
            }
        }

        private static void GetCurrentDpi(IntPtr hwnd, out int dx, out int dy)
        {
            dx = 96;
            dy = 96;
            try
            {
                int d = Native.GetDpiForWindow(hwnd);
                if (d > 0)
                {
                    dx = d;
                    dy = d;
                    return;
                }
            }
            catch (EntryPointNotFoundException)
            {
            }
            catch (DllNotFoundException)
            {
            }

            try
            {
                IntPtr monitor = Native.MonitorFromWindow(hwnd, 2); // MONITOR_DEFAULTTONEAREST
                uint mx, my;
                if (monitor != IntPtr.Zero && Native.GetDpiForMonitor(monitor, 0, out mx, out my) == 0 && mx > 0 && my > 0)
                {
                    dx = (int)mx;
                    dy = (int)my;
                    return;
                }
            }
            catch (EntryPointNotFoundException)
            {
            }
            catch (DllNotFoundException)
            {
            }

            IntPtr dc = Native.GetDC(IntPtr.Zero);
            if (dc != IntPtr.Zero)
            {
                int x = Native.GetDeviceCaps(dc, 88); // LOGPIXELSX
                int y = Native.GetDeviceCaps(dc, 90); // LOGPIXELSY
                Native.ReleaseDC(IntPtr.Zero, dc);
                if (x > 0) dx = x;
                if (y > 0) dy = y;
            }
        }

        private static Native.RECT GetWorkArea()
        {
            Native.RECT area;
            if (Native.SystemParametersInfo(Native.SPI_GETWORKAREA, 0, out area, 0) &&
                area.Right > area.Left && area.Bottom > area.Top)
            {
                return area;
            }
            Native.RECT fallback = new Native.RECT();
            fallback.Left = 0;
            fallback.Top = 0;
            fallback.Right = Native.GetSystemMetrics(0);
            fallback.Bottom = Native.GetSystemMetrics(1);
            return fallback;
        }

        private void RenderAndPlace()
        {
            Bitmap rendered = RenderBitmap();
            if (rendered == null) return;
            if (_bitmap != null) _bitmap.Dispose();
            _bitmap = rendered;
            PlaceCurrent();
        }

        private void PlaceCurrent()
        {
            if (_bitmap == null || _hwnd == IntPtr.Zero) return;

            Native.RECT work = GetWorkArea();
            int marginRight = (int)Math.Round(10.0 * _dpiX / 25.4);
            int marginBottom = (int)Math.Round(20.0 * _dpiY / 25.4);
            int x = work.Right - marginRight - _bitmap.Width;
            int y = work.Bottom - marginBottom - _bitmap.Height;
            if (x < work.Left) x = work.Left;
            if (y < work.Top) y = work.Top;

            ApplyLayered(_bitmap, x, y);
            EnsureDesktopPlacement();
        }

        private void ApplyLayered(Bitmap bitmap, int x, int y)
        {
            IntPtr screenDc = Native.GetDC(IntPtr.Zero);
            if (screenDc == IntPtr.Zero) return;
            IntPtr memDc = Native.CreateCompatibleDC(screenDc);
            if (memDc == IntPtr.Zero)
            {
                Native.ReleaseDC(IntPtr.Zero, screenDc);
                return;
            }
            IntPtr hBitmap = IntPtr.Zero;
            IntPtr oldObject = IntPtr.Zero;
            try
            {
                hBitmap = bitmap.GetHbitmap(Color.FromArgb(0));
                oldObject = Native.SelectObject(memDc, hBitmap);

                Native.POINT dst = new Native.POINT(x, y);
                Native.SIZE size = new Native.SIZE(bitmap.Width, bitmap.Height);
                Native.POINT src = new Native.POINT(0, 0);
                Native.BLENDFUNCTION blend = new Native.BLENDFUNCTION();
                blend.BlendOp = Native.AC_SRC_OVER;
                blend.BlendFlags = 0;
                blend.SourceConstantAlpha = 255;
                blend.AlphaFormat = Native.AC_SRC_ALPHA;
                Native.UpdateLayeredWindow(_hwnd, screenDc, ref dst, ref size, memDc, ref src, 0, ref blend, Native.ULW_ALPHA);
            }
            finally
            {
                if (oldObject != IntPtr.Zero) Native.SelectObject(memDc, oldObject);
                if (hBitmap != IntPtr.Zero) Native.DeleteObject(hBitmap);
                Native.DeleteDC(memDc);
                Native.ReleaseDC(IntPtr.Zero, screenDc);
            }
        }

        private Bitmap RenderBitmap()
        {
            if (_rows == null || _rows.Count == 0) return null;

            float fontPx = (float)(14.0 * _dpiY / 72.0);
            using (Font font = new Font("Segoe UI", fontPx, FontStyle.Regular, GraphicsUnit.Pixel))
            using (StringFormat sfMeasure = StringFormat.GenericTypographic)
            using (Bitmap scratch = new Bitmap(1, 1, PixelFormat.Format32bppPArgb))
            using (Graphics measureGraphics = Graphics.FromImage(scratch))
            {
                measureGraphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                float labelWidth = 0f;
                float valueWidth = 0f;
                for (int i = 0; i < _rows.Count; i++)
                {
                    InfoRow row = _rows[i];
                    SizeF labelSize = measureGraphics.MeasureString(row.Label, font, 10000, sfMeasure);
                    SizeF valueSize = measureGraphics.MeasureString(row.Value, font, 10000, sfMeasure);
                    if (labelSize.Width > labelWidth) labelWidth = labelSize.Width;
                    if (valueSize.Width > valueWidth) valueWidth = valueSize.Width;
                }

                int columnGap = (int)Math.Round(18.0 * _dpiX / 96.0);
                int valueX = (int)Math.Ceiling(labelWidth) + columnGap;
                int rowPitch = (int)Math.Round(fontPx * 1.18);
                int idGap = (int)Math.Round(fontPx * 0.48);
                int shadowOffset = _shadow ? Math.Max(1, (int)Math.Round(_dpiX / 96.0)) : 0;
                float lineHeight = font.GetHeight(measureGraphics);

                int lastRowY = 0;
                int cursorY = 0;
                for (int i = 0; i < _rows.Count; i++)
                {
                    if (_rows[i].ExtraGap) cursorY += idGap;
                    lastRowY = cursorY;
                    cursorY += rowPitch;
                }

                int width = valueX + (int)Math.Ceiling(valueWidth) + 4 + shadowOffset;
                int height = lastRowY + (int)Math.Ceiling(lineHeight) + 4 + shadowOffset;
                if (width < 8) width = 8;
                if (height < 8) height = 8;

                using (Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppPArgb))
                using (Graphics g = Graphics.FromImage(bitmap))
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
                using (StringFormat sfDraw = StringFormat.GenericTypographic)
                {
                    g.Clear(Color.FromArgb(0, 0, 0, 0));
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    cursorY = 0;
                    for (int i = 0; i < _rows.Count; i++)
                    {
                        InfoRow row = _rows[i];
                        if (row.ExtraGap) cursorY += idGap;

                        if (_shadow)
                        {
                            g.DrawString(row.Label, font, shadowBrush, (float)shadowOffset, (float)(cursorY + shadowOffset), sfDraw);
                            g.DrawString(row.Value, font, shadowBrush, (float)(valueX + shadowOffset), (float)(cursorY + shadowOffset), sfDraw);
                        }
                        using (SolidBrush brush = new SolidBrush(row.Color))
                        {
                            g.DrawString(row.Label, font, brush, 0f, (float)cursorY, sfDraw);
                            g.DrawString(row.Value, font, brush, (float)valueX, (float)cursorY, sfDraw);
                        }
                        cursorY += rowPitch;
                    }

                    // Crop the transparent padding so the visible text edge lands exactly
                    // at the configured screen margins.
                    int minX = width, minY = height, maxX = -1, maxY = -1;
                    for (int py = 0; py < height; py++)
                    {
                        for (int px = 0; px < width; px++)
                        {
                            if (bitmap.GetPixel(px, py).A != 0)
                            {
                                if (px < minX) minX = px;
                                if (px > maxX) maxX = px;
                                if (py < minY) minY = py;
                                if (py > maxY) maxY = py;
                            }
                        }
                    }
                    if (maxX < 0) return null;
                    Rectangle crop = new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1);
                    return bitmap.Clone(crop, PixelFormat.Format32bppPArgb);
                }
            }
        }

        private static string GetClassNameString(IntPtr hwnd)
        {
            StringBuilder sb = new StringBuilder(64);
            int len = Native.GetClassName(hwnd, sb, sb.Capacity);
            return len > 0 ? sb.ToString() : string.Empty;
        }

        private static IntPtr FindVisibleDesktopHostWindow()
        {
            IntPtr found = IntPtr.Zero;
            Native.EnumWindows(delegate(IntPtr hwnd, IntPtr lParam)
            {
                if (!Native.IsWindowVisible(hwnd)) return true;
                string cls = GetClassNameString(hwnd);
                if (cls != "WorkerW" && cls != "Progman") return true;
                if (Native.FindWindowEx(hwnd, IntPtr.Zero, "SHELLDLL_DefView", null) != IntPtr.Zero)
                {
                    found = hwnd;
                    return false;
                }
                return true;
            }, IntPtr.Zero);
            return found;
        }

        private static IntPtr FindDesktopHost()
        {
            // Windows 11 / classic layout: Progman hosts SHELLDLL_DefView directly.
            // Windows 8/10: a top-level WorkerW may host SHELLDLL_DefView instead.
            IntPtr host = _desktopHost;
            if (host != IntPtr.Zero &&
                Native.FindWindowEx(host, IntPtr.Zero, "SHELLDLL_DefView", null) != IntPtr.Zero)
            {
                return host;
            }

            IntPtr progman = Native.FindWindow("Progman", null);
            if (progman != IntPtr.Zero &&
                Native.FindWindowEx(progman, IntPtr.Zero, "SHELLDLL_DefView", null) != IntPtr.Zero)
            {
                _desktopHost = progman;
                return progman;
            }

            host = FindVisibleDesktopHostWindow();
            if (host != IntPtr.Zero)
            {
                _desktopHost = host;
                return host;
            }

            // Ask Progman to spawn its wallpaper WorkerW on systems where it is not there yet.
            if (progman != IntPtr.Zero && _requestedWorkerForProgman != progman)
            {
                _requestedWorkerForProgman = progman;
                IntPtr unused;
                Native.SendMessageTimeout(progman, Native.DESKTOP_WORKER_MESSAGE, IntPtr.Zero, IntPtr.Zero,
                                          Native.SMTO_ABORTIFHUNG, 1000, out unused);
                host = FindVisibleDesktopHostWindow();
                if (host != IntPtr.Zero)
                {
                    _desktopHost = host;
                    return host;
                }
            }

            _desktopHost = progman;
            return progman;
        }

        private static bool IsAbove(IntPtr hwnd, IntPtr reference)
        {
            if (hwnd == IntPtr.Zero || reference == IntPtr.Zero || hwnd == reference) return false;
            IntPtr current = reference;
            int guard = 0;
            while (guard++ < 4096)
            {
                current = Native.GetWindow(current, Native.GW_HWNDPREV);
                if (current == IntPtr.Zero) return false;
                if (current == hwnd) return true;
            }
            return false;
        }

        private static bool IsDesktopShellWindow(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return false;
            string cls = GetClassNameString(hwnd);
            return cls == "Progman" || cls == "WorkerW";
        }

        private void PlaceAboveWindow(IntPtr target)
        {
            if (_hwnd == IntPtr.Zero || target == IntPtr.Zero) return;

            IntPtr prev = Native.GetWindow(target, Native.GW_HWNDPREV);
            if (prev == _hwnd) return;

            IntPtr insertAfter;
            if (prev == IntPtr.Zero ||
                (Native.GetWindowLong(prev, Native.GWL_EXSTYLE) & Native.WS_EX_TOPMOST) != 0)
            {
                // Target is the highest non-topmost window, so HWND_TOP stays just above it
                // without entering the topmost band.
                insertAfter = IntPtr.Zero;
            }
            else
            {
                insertAfter = prev;
            }

            Native.SetWindowPos(_hwnd, insertAfter, 0, 0, 0, 0,
                Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE |
                Native.SWP_SHOWWINDOW | Native.SWP_NOOWNERZORDER);
        }

        private void EnsureDesktopPlacement()
        {
            if (_hwnd == IntPtr.Zero) return;

            IntPtr host = FindDesktopHost();
            if (host == IntPtr.Zero)
            {
                if (!Native.IsWindowVisible(_hwnd))
                {
                    Native.ShowWindow(_hwnd, Native.SW_SHOWNOACTIVATE);
                }
                return;
            }

            bool ownerChanged = Native.GetWindow(_hwnd, Native.GW_OWNER) != host;
            if (ownerChanged)
            {
                Native.SetWindowLongPtr(_hwnd, Native.GWLP_HWNDPARENT, host);
            }

            bool iconic = Native.IsIconic(_hwnd);
            bool hidden = !Native.IsWindowVisible(_hwnd);
            if (iconic)
            {
                Native.ShowWindow(_hwnd, Native.SW_RESTORE);
            }
            else if (hidden)
            {
                Native.ShowWindow(_hwnd, Native.SW_SHOWNOACTIVATE);
            }

            // Win+D raises the desktop root and the owned widget above the desktop,
            // but after the second Win+D the root drops back to the bottom while an
            // owned window may stay high in the Z order and cover restored inactive
            // windows. Keep the widget immediately above the desktop root at all
            // times: visible on the desktop, below every normal window.
            IntPtr foregroundRoot = Native.GetAncestor(Native.GetForegroundWindow(), Native.GA_ROOT);
            IntPtr target = host;
            if (foregroundRoot != IntPtr.Zero && foregroundRoot != host &&
                IsDesktopShellWindow(foregroundRoot) && IsAbove(foregroundRoot, host))
            {
                target = foregroundRoot;
            }

            if (_needsPlacement || ownerChanged ||
                Native.GetWindow(target, Native.GW_HWNDPREV) != _hwnd)
            {
                PlaceAboveWindow(target);
                _needsPlacement = false;
            }
        }
    }

    internal static class ServiceInstaller
    {
        public const string ServiceName = "IPInfoWidget";
        private const string DisplayName = "IPInfo Widget";
        private const string Description = "Displays computer name, current user, IPv4 address and Aspia host ID on the desktop.";

        private static bool _consoleReady;

        public static void InitConsole()
        {
            if (_consoleReady) return;
            _consoleReady = true;
            IntPtr handle = Native.GetStdHandle(-11); // STD_OUTPUT_HANDLE
            if (handle == IntPtr.Zero || handle == new IntPtr(-1))
            {
                Native.AttachConsole(-1); // ATTACH_PARENT_PROCESS
            }
        }

        public static void Out(string text)
        {
            InitConsole();
            try { Console.WriteLine(text); } catch { }
        }

        public static string GetExePath()
        {
            return Process.GetCurrentProcess().MainModule.FileName;
        }

        private static int Fail(string operation, int errorCode)
        {
            string message = "ERROR: " + operation + " failed (" + errorCode + "): " +
                             new Win32Exception(errorCode).Message;
            if (errorCode == Native.ERROR_ACCESS_DENIED)
            {
                message += Environment.NewLine + "Run this command as Administrator.";
            }
            Out(message);
            return 1;
        }

        public static int Install()
        {
            IntPtr scm = Native.OpenSCManager(null, null, Native.SC_MANAGER_ALL_ACCESS);
            if (scm == IntPtr.Zero)
            {
                return Fail("OpenSCManager", Marshal.GetLastWin32Error());
            }
            IntPtr service = IntPtr.Zero;
            try
            {
                string binaryPath = "\"" + GetExePath() + "\"";
                bool existed = false;
                service = Native.CreateService(scm, ServiceName, DisplayName, Native.SERVICE_ALL_ACCESS,
                    Native.SERVICE_WIN32_OWN_PROCESS, Native.SERVICE_AUTO_START, Native.SERVICE_ERROR_NORMAL,
                    binaryPath, null, IntPtr.Zero, null, null, null);
                if (service == IntPtr.Zero)
                {
                    int err = Marshal.GetLastWin32Error();
                    if (err == Native.ERROR_SERVICE_EXISTS)
                    {
                        existed = true;
                        service = Native.OpenService(scm, ServiceName, Native.SERVICE_ALL_ACCESS);
                        if (service == IntPtr.Zero)
                        {
                            return Fail("OpenService", Marshal.GetLastWin32Error());
                        }
                        StopServiceAndWait(service);
                        if (!Native.ChangeServiceConfig(service, Native.SERVICE_NO_CHANGE, Native.SERVICE_AUTO_START,
                                Native.SERVICE_NO_CHANGE, binaryPath, null, IntPtr.Zero, null, null, null, DisplayName))
                        {
                            return Fail("ChangeServiceConfig", Marshal.GetLastWin32Error());
                        }
                    }
                    else
                    {
                        return Fail("CreateService", err);
                    }
                }

                SetDescription(service, Description);
                SetFailureActions(service);

                if (!Native.StartService(service, 0, IntPtr.Zero))
                {
                    int err = Marshal.GetLastWin32Error();
                    if (err != Native.ERROR_SERVICE_ALREADY_RUNNING)
                    {
                        return Fail("StartService", err);
                    }
                }
                if (!WaitForState(service, Native.SERVICE_RUNNING, 15000))
                {
                    Out("ERROR: The service did not reach the running state.");
                    return 1;
                }
                Out(existed ? "Service updated and started." : "Service installed and started.");
                return 0;
            }
            finally
            {
                if (service != IntPtr.Zero) Native.CloseServiceHandle(service);
                Native.CloseServiceHandle(scm);
            }
        }

        public static int Uninstall()
        {
            IntPtr scm = Native.OpenSCManager(null, null, Native.SC_MANAGER_ALL_ACCESS);
            if (scm == IntPtr.Zero)
            {
                return Fail("OpenSCManager", Marshal.GetLastWin32Error());
            }
            try
            {
                IntPtr service = Native.OpenService(scm, ServiceName, Native.SERVICE_STOP | Native.DELETE | Native.SERVICE_QUERY_STATUS);
                if (service == IntPtr.Zero)
                {
                    int err = Marshal.GetLastWin32Error();
                    if (err == Native.ERROR_SERVICE_DOES_NOT_EXIST)
                    {
                        Out("Service is not installed.");
                        return 0;
                    }
                    return Fail("OpenService", err);
                }
                StopServiceAndWait(service);
                bool deleted = Native.DeleteService(service);
                int deleteError = Marshal.GetLastWin32Error();
                Native.CloseServiceHandle(service);
                if (!deleted && deleteError != Native.ERROR_SERVICE_MARKED_FOR_DELETE)
                {
                    return Fail("DeleteService", deleteError);
                }

                // Wait until the SCM has fully removed the service.
                for (int i = 0; i < 100; i++)
                {
                    IntPtr probe = Native.OpenService(scm, ServiceName, Native.SERVICE_QUERY_STATUS);
                    if (probe == IntPtr.Zero) break;
                    Native.CloseServiceHandle(probe);
                    Thread.Sleep(100);
                }
                Out("Service uninstalled.");
                return 0;
            }
            finally
            {
                Native.CloseServiceHandle(scm);
            }
        }

        private static void SetDescription(IntPtr service, string description)
        {
            Native.SERVICE_DESCRIPTION data = new Native.SERVICE_DESCRIPTION();
            data.lpDescription = description;
            int size = Marshal.SizeOf(typeof(Native.SERVICE_DESCRIPTION));
            IntPtr ptr = Marshal.AllocHGlobal(size);
            Marshal.WriteIntPtr(ptr, IntPtr.Zero);
            try
            {
                Marshal.StructureToPtr(data, ptr, false);
                Native.ChangeServiceConfig2(service, Native.SERVICE_CONFIG_DESCRIPTION, ptr);
            }
            catch
            {
            }
            finally
            {
                Marshal.DestroyStructure(ptr, typeof(Native.SERVICE_DESCRIPTION));
                Marshal.FreeHGlobal(ptr);
            }
        }

        private static void SetFailureActions(IntPtr service)
        {
            const int actionCount = 3;
            int actionSize = Marshal.SizeOf(typeof(Native.SC_ACTION));
            int actionsSize = Marshal.SizeOf(typeof(Native.SERVICE_FAILURE_ACTIONS));
            IntPtr actionsPtr = Marshal.AllocHGlobal(actionSize * actionCount);
            IntPtr dataPtr = Marshal.AllocHGlobal(actionsSize);
            try
            {
                uint[] delays = new uint[] { 5000, 10000, 30000 };
                for (int i = 0; i < actionCount; i++)
                {
                    Native.SC_ACTION action = new Native.SC_ACTION();
                    action.Type = 1; // SC_ACTION_RESTART
                    action.Delay = delays[i];
                    Marshal.StructureToPtr(action, new IntPtr(actionsPtr.ToInt64() + i * actionSize), false);
                }
                Native.SERVICE_FAILURE_ACTIONS data = new Native.SERVICE_FAILURE_ACTIONS();
                data.dwResetPeriod = 0;
                data.lpRebootMsg = IntPtr.Zero;
                data.lpCommandLine = IntPtr.Zero;
                data.cActions = actionCount;
                data.lpsaActions = actionsPtr;
                Marshal.StructureToPtr(data, dataPtr, false);
                Native.ChangeServiceConfig2(service, Native.SERVICE_CONFIG_FAILURE_ACTIONS, dataPtr);
            }
            catch
            {
            }
            finally
            {
                Marshal.FreeHGlobal(dataPtr);
                Marshal.FreeHGlobal(actionsPtr);
            }
        }

        private static void StopServiceAndWait(IntPtr service)
        {
            Native.SERVICE_STATUS status;
            if (!Native.QueryServiceStatus(service, out status)) return;
            if (status.dwCurrentState == Native.SERVICE_STOPPED) return;
            if (status.dwCurrentState != Native.SERVICE_STOP_PENDING)
            {
                Native.SERVICE_STATUS dummy;
                Native.ControlService(service, Native.SERVICE_CONTROL_STOP, out dummy);
            }
            WaitForState(service, Native.SERVICE_STOPPED, 15000);
        }

        private static bool WaitForState(IntPtr service, uint desiredState, int timeoutMs)
        {
            int waited = 0;
            while (true)
            {
                Native.SERVICE_STATUS status;
                if (!Native.QueryServiceStatus(service, out status)) return false;
                if (status.dwCurrentState == desiredState) return true;
                if (status.dwCurrentState == Native.SERVICE_STOPPED && desiredState != Native.SERVICE_STOPPED) return false;
                if (waited >= timeoutMs) return false;
                Thread.Sleep(150);
                waited += 150;
            }
        }
    }

    internal sealed class IpInfoService : ServiceBase
    {
        private readonly object _sync = new object();
        private IntPtr _process = IntPtr.Zero;
        private int _sessionId = -1;
        private Timer _monitor;
        private bool _stopping;

        public IpInfoService()
        {
            ServiceName = ServiceInstaller.ServiceName;
            CanStop = true;
            CanShutdown = true;
            CanHandleSessionChangeEvent = true;
            AutoLog = false;
        }

        protected override void OnStart(string[] args)
        {
            EnablePrivilege("SeTcbPrivilege");
            EnablePrivilege("SeAssignPrimaryTokenPrivilege");
            EnablePrivilege("SeIncreaseQuotaPrivilege");
            lock (_sync)
            {
                _stopping = false;
                RestartGui();
            }
            _monitor = new Timer(MonitorTick, null, 2000, 2000);
            Native.TrimWorkingSet();
        }

        protected override void OnStop()
        {
            StopAll();
        }

        protected override void OnShutdown()
        {
            StopAll();
        }

        private void StopAll()
        {
            Timer timer = Interlocked.Exchange(ref _monitor, null);
            if (timer != null) timer.Dispose();
            lock (_sync)
            {
                _stopping = true;
                KillGui();
            }
        }

        protected override void OnSessionChange(SessionChangeDescription changeDescription)
        {
            int reason = (int)changeDescription.Reason;
            lock (_sync)
            {
                if (_stopping) return;
                if (reason == 7 || reason == 8) // SessionLock / SessionUnlock
                {
                    EnsureGui();
                }
                else
                {
                    RestartGui();
                }
            }
        }

        private void MonitorTick(object state)
        {
            lock (_sync)
            {
                if (_stopping) return;
                EnsureGui();
            }
        }

        private void EnsureGui()
        {
            int activeSession = (int)Native.WTSGetActiveConsoleSessionId();
            if (activeSession <= 0)
            {
                KillGui();
                return;
            }
            if (IsGuiRunning() && activeSession == _sessionId) return;
            KillGui();
            if (!AdoptExistingGui(activeSession))
            {
                StartGui(activeSession);
            }
        }

        private void RestartGui()
        {
            KillGui();
            int activeSession = (int)Native.WTSGetActiveConsoleSessionId();
            if (activeSession > 0 && !AdoptExistingGui(activeSession))
            {
                StartGui(activeSession);
            }
        }

        private bool AdoptExistingGui(int sessionId)
        {
            try
            {
                int selfPid = Process.GetCurrentProcess().Id;
                string processName = Process.GetCurrentProcess().ProcessName;
                Process[] processes = Process.GetProcessesByName(processName);
                for (int i = 0; i < processes.Length; i++)
                {
                    Process process = processes[i];
                    try
                    {
                        if (process.Id == selfPid) continue;
                        int processSession;
                        try
                        {
                            processSession = process.SessionId;
                        }
                        catch
                        {
                            continue;
                        }
                        if (processSession != sessionId) continue;

                        IntPtr handle = Native.OpenProcess(Native.PROCESS_SYNCHRONIZE | Native.PROCESS_TERMINATE,
                            false, (uint)process.Id);
                        if (handle != IntPtr.Zero)
                        {
                            _process = handle;
                            _sessionId = sessionId;
                            return true;
                        }
                    }
                    catch
                    {
                    }
                    finally
                    {
                        process.Dispose();
                    }
                }
            }
            catch
            {
            }
            return false;
        }

        private bool IsGuiRunning()
        {
            if (_process == IntPtr.Zero) return false;
            uint wait = Native.WaitForSingleObject(_process, 0);
            if (wait == Native.WAIT_TIMEOUT_CODE) return true;
            Native.CloseHandle(_process);
            _process = IntPtr.Zero;
            _sessionId = -1;
            return false;
        }

        private void KillGui()
        {
            if (_process != IntPtr.Zero)
            {
                Native.TerminateProcess(_process, 0);
                Native.WaitForSingleObject(_process, 3000);
                Native.CloseHandle(_process);
                _process = IntPtr.Zero;
            }
            _sessionId = -1;
        }

        private bool StartGui(int sessionId)
        {
            IntPtr userToken = IntPtr.Zero;
            if (!Native.WTSQueryUserToken(sessionId, out userToken)) return false;

            IntPtr duplicatedToken = IntPtr.Zero;
            IntPtr environment = IntPtr.Zero;
            try
            {
                if (!Native.DuplicateTokenEx(userToken, 0x02000000, IntPtr.Zero, 2, 1, out duplicatedToken))
                {
                    return false;
                }

                string exePath = ServiceInstaller.GetExePath();
                bool hasEnvironment = Native.CreateEnvironmentBlock(out environment, duplicatedToken, false);

                Native.STARTUPINFO startup = new Native.STARTUPINFO();
                startup.cb = Marshal.SizeOf(typeof(Native.STARTUPINFO));
                startup.lpDesktop = "winsta0\\default";

                Native.PROCESS_INFORMATION processInfo;
                StringBuilder commandLine = new StringBuilder("\"" + exePath + "\" --gui");
                uint flags = 0x00000400 | 0x00000200; // CREATE_UNICODE_ENVIRONMENT | CREATE_NEW_PROCESS_GROUP

                bool created = Native.CreateProcessAsUser(duplicatedToken, exePath, commandLine,
                    IntPtr.Zero, IntPtr.Zero, false, flags,
                    hasEnvironment ? environment : IntPtr.Zero,
                    Path.GetDirectoryName(exePath), ref startup, out processInfo);
                if (!created) return false;

                Native.CloseHandle(processInfo.hThread);
                _process = processInfo.hProcess;
                _sessionId = sessionId;
                return true;
            }
            finally
            {
                if (environment != IntPtr.Zero) Native.DestroyEnvironmentBlock(environment);
                if (duplicatedToken != IntPtr.Zero) Native.CloseHandle(duplicatedToken);
                Native.CloseHandle(userToken);
            }
        }

        private static void EnablePrivilege(string privilegeName)
        {
            IntPtr token = IntPtr.Zero;
            if (!Native.OpenProcessToken(Native.GetCurrentProcess(), Native.TOKEN_ADJUST_PRIVILEGES | Native.TOKEN_QUERY, out token))
            {
                return;
            }
            try
            {
                Native.LUID luid;
                if (!Native.LookupPrivilegeValue(null, privilegeName, out luid)) return;
                Native.TOKEN_PRIVILEGES privileges = new Native.TOKEN_PRIVILEGES();
                privileges.PrivilegeCount = 1;
                privileges.Privileges.Luid = luid;
                privileges.Privileges.Attributes = Native.SE_PRIVILEGE_ENABLED;
                Native.AdjustTokenPrivileges(token, false, ref privileges, 0, IntPtr.Zero, IntPtr.Zero);
            }
            finally
            {
                Native.CloseHandle(token);
            }
        }
    }

    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            bool gui = false;
            bool shadow = false;
            bool install = false;
            bool uninstall = false;
            bool help = false;

            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i].ToLowerInvariant();
                if (arg == "--gui") gui = true;
                else if (arg == "--shadow") shadow = true;
                else if (arg == "install" || arg == "-install" || arg == "/install") install = true;
                else if (arg == "uninstall" || arg == "-uninstall" || arg == "/uninstall") uninstall = true;
                else if (arg == "--help" || arg == "-help" || arg == "/?" || arg == "-h") help = true;
            }

            if (install) return ServiceInstaller.Install();
            if (uninstall) return ServiceInstaller.Uninstall();
            if (help)
            {
                PrintUsage();
                return 0;
            }
            if (gui || shadow) return RunWidget(shadow);

            if (args.Length == 0)
            {
                if (Process.GetCurrentProcess().SessionId == 0)
                {
                    try
                    {
                        ServiceBase.Run(new IpInfoService());
                        return 0;
                    }
                    catch (Exception ex)
                    {
                        ServiceInstaller.Out("Service error: " + ex.Message);
                        return 1;
                    }
                }
                return RunWidget(false);
            }

            PrintUsage();
            return 2;
        }

        private static void PrintUsage()
        {
            ServiceInstaller.Out("IPInfo Widget");
            ServiceInstaller.Out("  ipinfo.exe install     Install and start the Windows service (Administrator)");
            ServiceInstaller.Out("  ipinfo.exe uninstall   Stop and remove the Windows service (Administrator)");
            ServiceInstaller.Out("  ipinfo.exe --gui       Show the desktop widget (add --shadow for a soft text shadow)");
            ServiceInstaller.Out("  ipinfo.exe             Same as --gui when started interactively");
            ServiceInstaller.Out("Only one widget instance is allowed per user session.");
        }

        private static int RunWidget(bool shadow)
        {
            if (Process.GetCurrentProcess().SessionId == 0)
            {
                ServiceInstaller.Out("ERROR: GUI must run in an interactive user session.");
                return 1;
            }

            Mutex instanceMutex = null;
            bool owned = false;
            try
            {
                // One widget per user session: never allow a second copy to start.
                instanceMutex = new Mutex(false, "Local\\IPInfoWidgetGuiInstance");
                try
                {
                    owned = instanceMutex.WaitOne(0, false);
                }
                catch (AbandonedMutexException)
                {
                    owned = true;
                }
                if (!owned)
                {
                    ServiceInstaller.Out("IPInfo Widget is already running.");
                    return 0;
                }

                EnableDpiAwareness();
                WidgetWindow widget = new WidgetWindow(shadow);
                widget.Run();
                return 0;
            }
            catch (UnauthorizedAccessException)
            {
                ServiceInstaller.Out("IPInfo Widget is already running.");
                return 0;
            }
            catch (Exception ex)
            {
                try
                {
                    File.WriteAllText(Path.Combine(Path.GetTempPath(), "ipinfo_widget_error.log"), ex.ToString());
                }
                catch
                {
                }
                return 1;
            }
            finally
            {
                if (instanceMutex != null)
                {
                    try
                    {
                        if (owned) instanceMutex.ReleaseMutex();
                    }
                    catch
                    {
                    }
                    instanceMutex.Dispose();
                }
            }
        }

        private static void EnableDpiAwareness()
        {
            try
            {
                if (Native.SetProcessDpiAwarenessContext(new IntPtr(-4))) return; // PER_MONITOR_AWARE_V2
            }
            catch (EntryPointNotFoundException)
            {
            }
            catch (DllNotFoundException)
            {
            }

            try
            {
                if (Native.SetProcessDpiAwareness(2) == 0) return; // PROCESS_PER_MONITOR_DPI_AWARE
            }
            catch (EntryPointNotFoundException)
            {
            }
            catch (DllNotFoundException)
            {
            }

            try
            {
                Native.SetProcessDPIAware();
            }
            catch (EntryPointNotFoundException)
            {
            }
            catch (DllNotFoundException)
            {
            }
        }
    }
}
