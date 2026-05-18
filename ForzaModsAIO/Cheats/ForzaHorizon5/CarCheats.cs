// Cheats - FH5 Car Cheats
// Created by Voll
using Memory;
using Memory.Types;

namespace Forza_Mods_AIO.Cheats.ForzaHorizon5;

public static class CarCheatsOffsets
{
    public const int SpeedOffset = 0x4;
    public const int AccelOffset = 0x8;
    public const int GravityOffset = 0xC;
    public const int WaypointXOffset = 0x10;
    public const int WaypointYOffset = 0x14;
    public const int WaypointZOffset = 0x18;
}

public class CarCheats : ICheatsBase, IRevertBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _localPlayerDetour;
    private Detour? _racePtrDetour;
    private Detour? _accelDetour;
    private Detour? _gravityDetour;
    private Detour? _waypointDetour;
    private Detour? _freezeAiDetour;
    private Detour? _noWaterDragDetour;
    private Detour? _noClipDetour;

    public async Task CheatLocalPlayer()
    {
        var addr = await CheatsUtilities.SmartAobScan("48 8B 05 ?? ?? ?? ?? 48 8B 88 ?? ?? ?? ?? 48 85 C9 74 ?? E8 ?? ?? ?? ?? 48 8B F8", "Local Player");
        if (addr == 0) return;
        // Resolved in a code cave to extract player pointer
        _localPlayerDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 7);
    }

    public async Task CheatRacePtr()
    {
        var addr = await CheatsUtilities.SmartAobScan("48 8B 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8B D8 48 85 C0 74", "Race Pointer");
        if (addr == 0) return;
        _racePtrDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 7);
    }

    public async Task CheatAccel()
    {
        var addr = await CheatsUtilities.SmartAobScan("F3 0F 10 81 ?? ?? ?? ?? F3 0F 59 C1 C3", "Acceleration");
        if (addr == 0) return;
        _accelDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8);
    }

    public async Task CheatGravity()
    {
        var addr = await CheatsUtilities.SmartAobScan("F3 44 0F 10 05 ?? ?? ?? ?? F3 44 0F 59 C0", "Gravity");
        if (addr == 0) return;
        _gravityDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 9);
    }

    public async Task CheatWaypoint()
    {
        var addr = await CheatsUtilities.SmartAobScan("F3 0F 10 87 ?? ?? ?? ?? F3 0F 10 8F ?? ?? ?? ?? 0F 2F C8", "Waypoint");
        if (addr == 0) return;
        _waypointDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8);
    }

    public async Task CheatFreezeAi()
    {
        var addr = await CheatsUtilities.SmartAobScan("F3 0F 11 43 ?? F3 0F 10 44 24 ?? F3 0F 11 43 ?? F3 0F 10 44 24 ?? F3 0F 11 43", "Freeze AI");
        if (addr == 0) return;
        _freezeAiDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90 }, 5);
    }

    public async Task CheatNoWaterDrag()
    {
        var addr = await CheatsUtilities.SmartAobScan("F3 0F 10 83 ?? ?? ?? ?? F3 0F 58 C1 F3 0F 11 83", "No Water Drag");
        if (addr == 0) return;
        _noWaterDragDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8);
    }

    public async Task CheatNoClip()
    {
        var addr = await CheatsUtilities.SmartAobScan("F3 0F 10 80 ?? ?? ?? ?? F3 0F 58 C2 F3 0F 11 80", "No Clip");
        if (addr == 0) return;
        _noClipDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8);
    }

    public void Cleanup()
    {
        _localPlayerDetour?.Destroy();
        _racePtrDetour?.Destroy();
        _accelDetour?.Destroy();
        _gravityDetour?.Destroy();
        _waypointDetour?.Destroy();
        _freezeAiDetour?.Destroy();
        _noWaterDragDetour?.Destroy();
        _noClipDetour?.Destroy();
    }

    public void Reset()
    {
        _localPlayerDetour?.UnHook();
        _racePtrDetour?.UnHook();
        _accelDetour?.UnHook();
        _gravityDetour?.UnHook();
        _waypointDetour?.UnHook();
        _freezeAiDetour?.UnHook();
        _noWaterDragDetour?.UnHook();
        _noClipDetour?.UnHook();
    }

    public void Revert() => Reset();
    public void Continue()
    {
        _localPlayerDetour?.Hook();
        _racePtrDetour?.Hook();
        _accelDetour?.Hook();
    }
}
