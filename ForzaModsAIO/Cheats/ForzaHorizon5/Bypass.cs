// Cheats - FH5 Bypass (CRC/Anti-Cheat)
// Created by Voll
using Memory;
using Memory.Types;

namespace Forza_Mods_AIO.Cheats.ForzaHorizon5;

public class Bypass : ICheatsBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _crcDetour;

    public async Task DisableCrcChecks()
    {
        var addr = await CheatsUtilities.SmartAobScan("41 8B 44 24 ?? 89 43 ?? 41 8B 44 24 ?? 89 43", "CRC Bypass");
        if (addr == 0) return;

        var nopBytes = new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 };
        _crcDetour = Mem.CreateDetour((UIntPtr)addr, nopBytes, nopBytes.Length);
        _crcDetour.Hook();
    }

    public void Cleanup()
    {
        _crcDetour?.Destroy();
        _crcDetour = null;
    }

    public void Reset()
    {
        _crcDetour?.UnHook();
    }
}
