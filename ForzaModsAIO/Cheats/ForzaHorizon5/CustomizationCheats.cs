// Cheats - FH5 Customization Cheats
// Created by Voll
using Memory;
using Memory.Types;

namespace Forza_Mods_AIO.Cheats.ForzaHorizon5;

public class CustomizationCheats : ICheatsBase, IRevertBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _glowingPaintDetour;
    private Detour? _headlightColourDetour;
    private Detour? _cleanlinessDetour;
    private Detour? _forceLodDetour;
    private Detour? _forceLodCameraDetour;
    private Detour? _backfireTimeDetour;

    public async Task CheatGlowingPaint()
    {
        var addr = await CheatsUtilities.SmartAobScan("F3 41 0F 10 86 ?? ?? ?? ?? F3 0F 5C C7", "Glowing Paint");
        if (addr != 0) _glowingPaintDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 9);
    }

    public async Task CheatHeadlightColour()
    {
        var addr = await CheatsUtilities.SmartAobScan("F3 0F 10 83 ?? ?? ?? ?? F3 0F 11 87", "Headlight Colour");
        if (addr != 0) _headlightColourDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8);
    }

    public async Task CheatCleanliness()
    {
        var addr = await CheatsUtilities.SmartAobScan("F3 0F 11 8B ?? ?? ?? ?? 48 83 C4 ?? 5B C3", "Cleanliness");
        if (addr != 0) _cleanlinessDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8);
    }

    public async Task CheatForceLod()
    {
        var addr = await CheatsUtilities.SmartAobScan("89 83 ?? ?? ?? ?? 48 8B 5C 24 ?? 48 83 C4", "Force LOD");
        if (addr != 0) _forceLodDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 6);
    }

    public async Task CheatForceLodCameraPtr()
    {
        var addr = await CheatsUtilities.SmartAobScan("48 8B 05 ?? ?? ?? ?? 48 8B 48 ?? E8 ?? ?? ?? ?? 84 C0", "LOD Camera");
        if (addr != 0) _forceLodCameraDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 7);
    }

    public async Task CheatBackfireTime()
    {
        var addr = await CheatsUtilities.SmartAobScan("F3 0F 10 89 ?? ?? ?? ?? F3 0F 5C C8 0F 2F CF", "Backfire Time");
        if (addr != 0) _backfireTimeDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8);
    }

    public void Cleanup() { _glowingPaintDetour?.Destroy(); _headlightColourDetour?.Destroy(); _cleanlinessDetour?.Destroy(); _forceLodDetour?.Destroy(); _forceLodCameraDetour?.Destroy(); _backfireTimeDetour?.Destroy(); }
    public void Reset() { _glowingPaintDetour?.UnHook(); _headlightColourDetour?.UnHook(); _cleanlinessDetour?.UnHook(); _forceLodDetour?.UnHook(); _forceLodCameraDetour?.UnHook(); _backfireTimeDetour?.UnHook(); }
    public void Revert() => Reset();
    public void Continue() { _glowingPaintDetour?.Hook(); _headlightColourDetour?.Hook(); }
}
