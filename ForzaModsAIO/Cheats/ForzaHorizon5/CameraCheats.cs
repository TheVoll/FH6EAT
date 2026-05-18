// Cheats - FH5 Camera Cheats
// Created by Voll
using Memory;
using Memory.Types;

namespace Forza_Mods_AIO.Cheats.ForzaHorizon5;

public class CameraCheats : ICheatsBase, IRevertBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _limiterDetour;
    private Detour? _cameraDetour;

    public async Task CheatLimiters()
    {
        var addr = await CheatsUtilities.SmartAobScan("F3 0F 10 47 ?? F3 0F 5C C1 0F 2F C6", "Camera Limiters");
        if (addr == 0) return;
        _limiterDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90 }, 5);
    }

    public async Task CheatCamera()
    {
        var addr = await CheatsUtilities.SmartAobScan("F3 0F 11 4B ?? F3 0F 10 4C 24 ?? F3 0F 11 4B ?? F3 0F 10 4C 24", "Camera");
        if (addr == 0) return;
        _cameraDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90 }, 5);
    }

    public void Cleanup()
    {
        _limiterDetour?.Destroy();
        _cameraDetour?.Destroy();
    }

    public void Reset()
    {
        _limiterDetour?.UnHook();
        _cameraDetour?.UnHook();
    }

    public void Revert() => Reset();
    public void Continue()
    {
        _limiterDetour?.Hook();
        _cameraDetour?.Hook();
    }
}
