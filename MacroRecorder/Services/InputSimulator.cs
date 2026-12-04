using MacroRecorder.Native;
using MacroRecorder.Models;
using System;
using System.Windows;
using System.Windows.Input;

namespace MacroRecorder.Services;

public static class InputSimulator
{
    public static void Execute(InputEvent ev)
    {
        int screenWidth = (int)SystemParameters.PrimaryScreenWidth;
        int screenHeight = (int)SystemParameters.PrimaryScreenHeight;

        // Нормализация координат для абсолютного позиционирования (0..65535)
        int nx = ev.X * 65535 / screenWidth;
        int ny = ev.Y * 65535 / screenHeight;

        var inputs = new System.Collections.Generic.List<Win32.INPUT>();

        switch (ev.Type)
        {
            case "MouseMove":
                inputs.Add(CreateMouseInput(Win32.MOUSEEVENTF_MOVE | Win32.MOUSEEVENTF_ABSOLUTE, nx, ny));
                break;
            case "MouseDown":
                inputs.Add(CreateMouseInput(Win32.MOUSEEVENTF_MOVE | Win32.MOUSEEVENTF_ABSOLUTE | (ev.KeyOrButton == "Left" ? Win32.MOUSEEVENTF_LEFTDOWN : Win32.MOUSEEVENTF_RIGHTDOWN), nx, ny));
                break;
            case "MouseUp":
                inputs.Add(CreateMouseInput(Win32.MOUSEEVENTF_MOVE | Win32.MOUSEEVENTF_ABSOLUTE | (ev.KeyOrButton == "Left" ? Win32.MOUSEEVENTF_LEFTUP : Win32.MOUSEEVENTF_RIGHTUP), nx, ny));
                break;
            case "KeyDown":
                inputs.Add(CreateKeyboardInput(ParseKey(ev.KeyOrButton), false));
                break;
            case "KeyUp":
                inputs.Add(CreateKeyboardInput(ParseKey(ev.KeyOrButton), true));
                break;
        }

        if (inputs.Count > 0)
            Win32.SendInput((uint)inputs.Count, inputs.ToArray(), System.Runtime.InteropServices.Marshal.SizeOf<Win32.INPUT>());
    }

    private static Win32.INPUT CreateMouseInput(uint flags, int x, int y) =>
        new() { type = Win32.INPUT_MOUSE, U = new Win32.InputUnion { mi = new Win32.MOUSEINPUT { dwFlags = flags, dx = x, dy = y } } };

    private static Win32.INPUT CreateKeyboardInput(ushort vk, bool keyUp) =>
        new() { type = Win32.INPUT_KEYBOARD, U = new Win32.InputUnion { ki = new Win32.KEYBDINPUT { wVk = vk, dwFlags = keyUp ? Win32.KEYEVENTF_KEYUP : 0 } } };

    private static ushort ParseKey(string keyStr)
    {
        if (Enum.TryParse<Key>(keyStr, out var key))
        {
            return (ushort)KeyInterop.VirtualKeyFromKey(key);
        }

        if (keyStr.Length == 1)
            return (ushort)char.ToUpper(keyStr[0]);

        return 0;
    }
}