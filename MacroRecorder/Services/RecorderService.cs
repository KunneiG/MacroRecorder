using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using MacroRecorder.Models;
using MacroRecorder.Native;

namespace MacroRecorder.Services;

public class RecorderService
{
    private readonly MouseHookService _mouseHook = new();
    private readonly KeyboardHookService _keyboardHook = new();

    private Stopwatch _stopwatch = new();
    private long _lastEventTime = 0;
    public bool IsRecording { get; private set; }

    public ObservableCollection<InputEvent> Events { get; } = new();

    public RecorderService()
    {
        _mouseHook.MouseAction += OnMouseAction;
        _keyboardHook.KeyAction += OnKeyAction;
    }

    public void Start()
    {
        Events.Clear();
        _stopwatch.Restart();
        _lastEventTime = 0;
        IsRecording = true;

        _mouseHook.Start();
        _keyboardHook.Start();
    }

    public void Stop()
    {
        if (!IsRecording) return;
        IsRecording = false;
        _stopwatch.Stop();
        _mouseHook.Stop();
        _keyboardHook.Stop();
    }

    private void OnMouseAction(int msg, int x, int y, string btn)
    {
        if (!IsRecording) return;

        string type = msg switch
        {
            Win32.WM_MOUSEMOVE => "MouseMove",
            Win32.WM_LBUTTONDOWN or Win32.WM_RBUTTONDOWN => "MouseDown",
            Win32.WM_LBUTTONUP or Win32.WM_RBUTTONUP => "MouseUp",
            _ => ""
        };

        if (!string.IsNullOrEmpty(type))
            AddEvent(new InputEvent { Type = type, X = x, Y = y, KeyOrButton = btn });
    }

    private void OnKeyAction(int msg, string key)
    {
        if (!IsRecording) return;

        // Остановка по F9 (игнорируем, если это событие отпускания)
        if (key == "F9" && (msg == Win32.WM_KEYDOWN || msg == Win32.WM_SYSKEYDOWN))
        {
            Application.Current.Dispatcher.Invoke(Stop);
            return;
        }

        string type = msg switch
        {
            Win32.WM_KEYDOWN or Win32.WM_SYSKEYDOWN => "KeyDown",
            Win32.WM_KEYUP or Win32.WM_SYSKEYUP => "KeyUp",
            _ => ""
        };

        if (!string.IsNullOrEmpty(type))
            AddEvent(new InputEvent { Type = type, KeyOrButton = key });
    }

    private void AddEvent(InputEvent ev)
    {
        long currentTime = _stopwatch.ElapsedMilliseconds;
        ev.DelayMs = currentTime - _lastEventTime;
        _lastEventTime = currentTime;
        Application.Current.Dispatcher.Invoke(() => Events.Add(ev));
    }
}