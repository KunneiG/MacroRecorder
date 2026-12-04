using System;
using System.Diagnostics;
using MacroRecorder.Native;

namespace MacroRecorder.Services;

public class MouseHookService
{
    private IntPtr _hookId = IntPtr.Zero;
    private readonly Win32.LowLevelProc _proc;

    public event Action<int, int, int, string>? MouseAction; // msg, x, y, button

    public MouseHookService()
    {
        _proc = HookCallback;
    }

    public void Start()
    {
        using var curProcess = Process.GetCurrentProcess();
        using var curModule = curProcess.MainModule!;
        _hookId = Win32.SetWindowsHookEx(Win32.WH_MOUSE_LL, _proc, Win32.GetModuleHandle(curModule.ModuleName!), 0);
    }

    public void Stop()
    {
        if (_hookId != IntPtr.Zero)
        {
            Win32.UnhookWindowsHookEx(_hookId);
            _hookId = IntPtr.Zero;
        }
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            var data = System.Runtime.InteropServices.Marshal.PtrToStructure<Win32.MSLLHOOKSTRUCT>(lParam);
            int msg = wParam.ToInt32();
            string btn = "";

            if (msg == Win32.WM_LBUTTONDOWN || msg == Win32.WM_LBUTTONUP) btn = "Left";
            else if (msg == Win32.WM_RBUTTONDOWN || msg == Win32.WM_RBUTTONUP) btn = "Right";

            MouseAction?.Invoke(msg, data.pt.X, data.pt.Y, btn);
        }
        return Win32.CallNextHookEx(_hookId, nCode, wParam, lParam);
    }
}