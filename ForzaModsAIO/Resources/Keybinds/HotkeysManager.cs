// Resources - Hotkey Manager
// Created by Voll
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Forza_Mods_AIO.Resources.Keybinds;

public delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

public class GlobalHotkey
{
    public int Modifier { get; set; }
    public int Key { get; set; }
    public Action? Callback { get; set; }
    public Func<bool>? CanExecute { get; set; }
    public bool IsPressed { get; set; }
    public int Interval { get; set; } = 100;
}

public static class HotkeysManager
{
    public static List<GlobalHotkey> Hotkeys { get; } = new();
    private static IntPtr _hookId = IntPtr.Zero;
    private static LowLevelKeyboardProc? _proc;

    public static void SetupSystemHook()
    {
        _proc = HookCallback;
        _hookId = SetHook(_proc);
    }

    public static void ShutdownSystemHook()
    {
        if (_hookId != IntPtr.Zero)
        {
            UnhookWindowsHookEx(_hookId);
            _hookId = IntPtr.Zero;
        }
    }

    public static void AddHotkey(GlobalHotkey hotkey)
    {
        if (!CheckIfTheSameHotkeyExists(hotkey))
            Hotkeys.Add(hotkey);
    }

    public static void RemoveHotkey(GlobalHotkey hotkey)
    {
        Hotkeys.Remove(hotkey);
    }

    public static bool CheckIfTheSameHotkeyExists(GlobalHotkey hotkey)
    {
        return Hotkeys.Any(h => h.Key == hotkey.Key && h.Modifier == hotkey.Modifier);
    }

    private static void CheckHotkeys(int keyCode, bool isKeyDown)
    {
        foreach (var hotkey in Hotkeys)
        {
            if (hotkey.Key == keyCode)
            {
                hotkey.IsPressed = isKeyDown;
                if (isKeyDown && (hotkey.CanExecute?.Invoke() ?? true))
                {
                    hotkey.Callback?.Invoke();
                }
            }
        }
    }

    private static IntPtr SetHook(LowLevelKeyboardProc proc)
    {
        using var curProcess = Process.GetCurrentProcess();
        using var curModule = curProcess.MainModule!;
        return SetWindowsHookEx(13, proc, GetModuleHandle(curModule.ModuleName!), 0);
    }

    private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            int vkCode = Marshal.ReadInt32(lParam);
            bool isKeyDown = (int)wParam == 0x0100;
            bool isKeyUp = (int)wParam == 0x0101;

            if (isKeyDown || isKeyUp)
                CheckHotkeys(vkCode, isKeyDown);
        }

        return CallNextHookEx(_hookId, nCode, wParam, lParam);
    }

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr GetModuleHandle(string lpModuleName);
}
