// Cheats - Cheat Utilities
// Created by Voll
using System.Windows;
using Memory;
using Memory.Types;

namespace Forza_Mods_AIO.Cheats;

public static class CheatsUtilities
{
    private static Mem Mem => Resources.MemorySingleton.GetInstance();

    /// <summary>
    /// Performs an AoB scan with error handling and result caching.
    /// </summary>
    public static async Task<long> SmartAobScan(string signature, string cheatName, bool showError = true)
    {
        try
        {
            var results = await Mem.AoBScan(signature);
            var first = results.FirstOrDefault();
            if (first == 0 && showError)
            {
                ShowError(cheatName, "Pattern not found");
            }
            return first;
        }
        catch (Exception ex)
        {
            if (showError)
                ShowError(cheatName, ex.Message);
            return 0;
        }
    }

    /// <summary>
    /// Scans a specific memory range.
    /// </summary>
    public static async Task<long> ScanRange(long start, long end, string signature)
    {
        try
        {
            var results = await Mem.AoBScan(start, end, signature);
            return results.FirstOrDefault();
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// Shows an error message box.
    /// </summary>
    public static void ShowError(string cheatName, string message)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            MessageBox.Show($"[{cheatName}] Error: {message}", "Forza Mods EDR by Voll",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        });
    }

    /// <summary>
    /// Frees allocated memory.
    /// </summary>
    public static void Free(UIntPtr address)
    {
        if (address != UIntPtr.Zero)
        {
            Imps.VirtualFreeEx(Mem.MProc.Handle, address, 0, 0x8000);
        }
    }

    /// <summary>
    /// Calculates a detour from source to target.
    /// </summary>
    public static byte[] CalculateDetour(UIntPtr from, UIntPtr to, DetourType type = DetourType.Jump)
    {
        return Mem.CalculateDetour(from, to, type);
    }
}
