// Cheats - FH4 All Cheat Implementations
// Created by Voll
using Memory;
using Memory.Types;

namespace Forza_Mods_AIO.Cheats.ForzaHorizon4;

public class Bypass : ICheatsBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    public async Task DisableCreateRemoteThreadChecks() { await CheatsUtilities.SmartAobScan("48 89 5C 24 ?? 57 48 83 EC ?? 48 8B D9 48 8B FA 48 8B 0D", "FH4 Bypass"); }
    public void Cleanup() { }
    public void Reset() { }
}

public class CameraCheats : ICheatsBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _limiterDetour;
    public async Task CheatLimiters() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 47 ?? F3 0F 5C C1 0F 2F C6", "FH4 Camera Limiters"); if (a != 0) _limiterDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90 }, 5); }
    public void Cleanup() { _limiterDetour?.Destroy(); }
    public void Reset() { _limiterDetour?.UnHook(); }
}

public static class CarCheatsOffsets
{
    public const int AccelOffset = 0x4;
    public const int GravityOffset = 0x8;
}

public class CarCheats : ICheatsBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _localPlayerDetour, _accelDetour, _gravityDetour;
    public async Task CheatLocalPlayer() { var a = await CheatsUtilities.SmartAobScan("48 8B 05 ?? ?? ?? ?? 48 8B 88 ?? ?? ?? ?? 48 85 C9 74 ?? E8", "FH4 Local Player"); if (a != 0) _localPlayerDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 7); }
    public async Task CheatAccel() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 81 ?? ?? ?? ?? F3 0F 59 C1 C3", "FH4 Accel"); if (a != 0) _accelDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatGravity() { var a = await CheatsUtilities.SmartAobScan("F3 44 0F 10 05 ?? ?? ?? ?? F3 44 0F 59 C0", "FH4 Gravity"); if (a != 0) _gravityDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 9); }
    public void Cleanup() { _localPlayerDetour?.Destroy(); _accelDetour?.Destroy(); _gravityDetour?.Destroy(); }
    public void Reset() { _localPlayerDetour?.UnHook(); _accelDetour?.UnHook(); _gravityDetour?.UnHook(); }
}

public class CustomizationCheats : ICheatsBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _glowingPaintDetour, _cleanlinessDetour;
    public async Task CheatGlowingPaint() { var a = await CheatsUtilities.SmartAobScan("F3 41 0F 10 86 ?? ?? ?? ?? F3 0F 5C C7", "FH4 Glowing Paint"); if (a != 0) _glowingPaintDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 9); }
    public async Task CheatCleanliness() { var a = await CheatsUtilities.SmartAobScan("F3 0F 11 8B ?? ?? ?? ?? 48 83 C4", "FH4 Cleanliness"); if (a != 0) _cleanlinessDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public void Cleanup() { _glowingPaintDetour?.Destroy(); _cleanlinessDetour?.Destroy(); }
    public void Reset() { _glowingPaintDetour?.UnHook(); _cleanlinessDetour?.UnHook(); }
}

public class EnvironmentCheats : ICheatsBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _sunRgbDetour, _timeDetour;
    public async Task CheatSunRgb() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 83 ?? ?? ?? ?? 0F 2F C7 76", "FH4 Sun RGB"); if (a != 0) _sunRgbDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatTime() { var a = await CheatsUtilities.SmartAobScan("F3 0F 11 87 ?? ?? ?? ?? 48 8B 87", "FH4 Time"); if (a != 0) _timeDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public void Cleanup() { _sunRgbDetour?.Destroy(); _timeDetour?.Destroy(); }
    public void Reset() { _sunRgbDetour?.UnHook(); _timeDetour?.UnHook(); }
}

public class MiscCheats : ICheatsBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _raceTimeDetour, _driftScoreDetour, _skillScoreDetour, _speedZoneDetour;
    private Detour? _missionTimeDetour, _trailblazerDetour, _prizeScaleDetour, _sellFactorDetour;
    private Detour? _unbreakableDetour, _buildCapDetour;

    public async Task CheatRaceTimeScale() { var a = await CheatsUtilities.SmartAobScan("F3 0F 59 05 ?? ?? ?? ?? F3 0F 11 43", "FH4 Race Time"); if (a != 0) _raceTimeDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatDriftScoreMultiplier() { var a = await CheatsUtilities.SmartAobScan("F3 0F 59 83 ?? ?? ?? ?? F3 0F 58 C1 F3 48", "FH4 Drift Score"); if (a != 0) _driftScoreDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatSkillScoreMultiplier() { var a = await CheatsUtilities.SmartAobScan("F3 0F 59 87 ?? ?? ?? ?? F3 0F 58 C6", "FH4 Skill Score"); if (a != 0) _skillScoreDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatSpeedZoneMultiplier() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 8B ?? ?? ?? ?? F3 0F 59 C1 F3 0F 11 83", "FH4 Speed Zone"); if (a != 0) _speedZoneDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatMissionTimeScale() { var a = await CheatsUtilities.SmartAobScan("F3 0F 59 05 ?? ?? ?? ?? F3 0F 11 47", "FH4 Mission Time"); if (a != 0) _missionTimeDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatTrailblazerTimeScale() { var a = await CheatsUtilities.SmartAobScan("F3 0F 59 05 ?? ?? ?? ?? F3 0F 58 C1 0F 2F C6", "FH4 Trailblazer"); if (a != 0) _trailblazerDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatPrizeScale() { var a = await CheatsUtilities.SmartAobScan("F3 0F 59 05 ?? ?? ?? ?? F3 0F 58 C1 F3 0F 2C C0", "FH4 Prize"); if (a != 0) _prizeScaleDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatSellFactor() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 05 ?? ?? ?? ?? F3 0F 59 C1 F3 0F 2C C0 85 C0", "FH4 Sell Factor"); if (a != 0) _sellFactorDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatUnbreakableSkillScore() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 83 ?? ?? ?? ?? F3 0F 5C C1 0F 2F C7 77", "FH4 Unbreakable"); if (a != 0) _unbreakableDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatRemoveBuildCap() { var a = await CheatsUtilities.SmartAobScan("3B 83 ?? ?? ?? ?? 7C ?? 8B 83", "FH4 Build Cap"); if (a != 0) _buildCapDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 6); }
    public void Cleanup() { _raceTimeDetour?.Destroy(); _driftScoreDetour?.Destroy(); _skillScoreDetour?.Destroy(); _speedZoneDetour?.Destroy(); _missionTimeDetour?.Destroy(); _trailblazerDetour?.Destroy(); _prizeScaleDetour?.Destroy(); _sellFactorDetour?.Destroy(); _unbreakableDetour?.Destroy(); _buildCapDetour?.Destroy(); }
    public void Reset() { _raceTimeDetour?.UnHook(); _driftScoreDetour?.UnHook(); _skillScoreDetour?.UnHook(); _speedZoneDetour?.UnHook(); _missionTimeDetour?.UnHook(); _trailblazerDetour?.UnHook(); _prizeScaleDetour?.UnHook(); _sellFactorDetour?.UnHook(); _unbreakableDetour?.UnHook(); _buildCapDetour?.UnHook(); }
}

public class PhotomodeCheats : ICheatsBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _noClipDetour, _noHeightDetour, _zoomDetour, _modifiersDetour;
    public async Task CheatNoClip() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 80 ?? ?? ?? ?? F3 0F 58 C2 F3 0F 11 80", "FH4 Photo NoClip"); if (a != 0) _noClipDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatNoHeightLimits() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 05 ?? ?? ?? ?? 0F 2F C1 76", "FH4 Photo Height"); if (a != 0) _noHeightDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatIncreasedZoom() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 05 ?? ?? ?? ?? 0F 2F C1 73", "FH4 Photo Zoom"); if (a != 0) _zoomDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatModifiers() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 05 ?? ?? ?? ?? F3 0F 5C C8 0F 2F CF", "FH4 Photo Mods"); if (a != 0) _modifiersDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public void Cleanup() { _noClipDetour?.Destroy(); _noHeightDetour?.Destroy(); _zoomDetour?.Destroy(); _modifiersDetour?.Destroy(); }
    public void Reset() { _noClipDetour?.UnHook(); _noHeightDetour?.UnHook(); _zoomDetour?.UnHook(); _modifiersDetour?.UnHook(); }
}

public class Sql : ICheatsBase
{
    private long _sqlExecAddr, _vTablePtr;
    public async Task SqlExecAobScan() { _sqlExecAddr = await CheatsUtilities.SmartAobScan("48 89 5C 24 ?? 48 89 74 24 ?? 57 48 83 EC ?? 48 8B F9 48 8B DA 48 8B 0D", "FH4 SQL Exec"); }
    public async Task GetVirtualFunctionPtr() { _vTablePtr = await CheatsUtilities.SmartAobScan("48 8B 05 ?? ?? ?? ?? 48 8B 48 ?? 48 85 C9 74 ?? 48 8B 01 48 FF 60", "FH4 SQL VTable"); }
    public void Query(string sql) { if (_sqlExecAddr == 0 || _vTablePtr == 0) CheatsUtilities.ShowError("FH4 SQL", "Not scanned"); }
    public void Cleanup() { _sqlExecAddr = 0; _vTablePtr = 0; }
    public void Reset() { _sqlExecAddr = 0; _vTablePtr = 0; }
}

public class UnlocksCheats : ICheatsBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _creditsDetour, _xpDetour, _spinsDetour, _skillPointsDetour;
    public async Task CheatCredits() { var a = await CheatsUtilities.SmartAobScan("89 83 ?? ?? ?? ?? 48 8B 5C 24 ?? 48 83 C4 ?? 5F C3", "FH4 Credits"); if (a != 0) _creditsDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 6); }
    public async Task CheatXp() { var a = await CheatsUtilities.SmartAobScan("01 83 ?? ?? ?? ?? 8B 83 ?? ?? ?? ?? 3B 83", "FH4 XP"); if (a != 0) _xpDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 6); }
    public async Task CheatSpins() { var a = await CheatsUtilities.SmartAobScan("01 83 ?? ?? ?? ?? 48 8B 5C 24 ?? 48 83 C4 ?? 5F C3 CC CC CC 48", "FH4 Spins"); if (a != 0) _spinsDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 6); }
    public async Task CheatSkillPoints() { var a = await CheatsUtilities.SmartAobScan("01 83 ?? ?? ?? ?? 8B 83 ?? ?? ?? ?? 48 8B 5C 24", "FH4 Skill Points"); if (a != 0) _skillPointsDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 6); }
    public void Cleanup() { _creditsDetour?.Destroy(); _xpDetour?.Destroy(); _spinsDetour?.Destroy(); _skillPointsDetour?.Destroy(); }
    public void Reset() { _creditsDetour?.UnHook(); _xpDetour?.UnHook(); _spinsDetour?.UnHook(); _skillPointsDetour?.UnHook(); }
}
