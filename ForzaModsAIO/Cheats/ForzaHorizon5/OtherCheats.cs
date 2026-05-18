// Cheats - FH5 Environment, Misc, Photomode, SQL, Tuning, Unlocks, ValueEncryption
// Created by Voll
using Memory;
using Memory.Types;

namespace Forza_Mods_AIO.Cheats.ForzaHorizon5;

public class EnvironmentCheats : ICheatsBase, IRevertBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _sunRgbDetour;
    private Detour? _timeDetour;

    public async Task CheatSunRgb()
    {
        var addr = await CheatsUtilities.SmartAobScan("F3 0F 10 83 ?? ?? ?? ?? 0F 2F C7 76 ?? F3 0F 10 83", "Sun RGB");
        if (addr != 0) _sunRgbDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8);
    }

    public async Task CheatTime()
    {
        var addr = await CheatsUtilities.SmartAobScan("F3 0F 11 87 ?? ?? ?? ?? 48 8B 87 ?? ?? ?? ?? 48 85 C0", "Time");
        if (addr != 0) _timeDetour = Mem.CreateDetour((UIntPtr)addr, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8);
    }

    public void Cleanup() { _sunRgbDetour?.Destroy(); _timeDetour?.Destroy(); }
    public void Reset() { _sunRgbDetour?.UnHook(); _timeDetour?.UnHook(); }
    public void Revert() => Reset();
    public void Continue() { _sunRgbDetour?.Hook(); _timeDetour?.Hook(); }
}

public class MiscCheats : ICheatsBase, IRevertBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _nameDetour, _namePtrDetour, _prizeScaleDetour, _sellFactorDetour;
    private Detour? _skillScoreDetour, _driftScoreDetour, _skillTreeDetour, _skillTreeCostDetour;
    private Detour? _missionTimeDetour, _speedZoneDetour, _trailblazerDetour, _unbreakableDetour;
    private Detour? _raceTimeDetour, _removeBuildCapDetour, _dangerSignDetour, _speedTrapDetour;
    private Detour? _droneMaxHeightDetour;

    public async Task CheatName() { var a = await CheatsUtilities.SmartAobScan("48 8D 05 ?? ?? ?? ?? 48 89 44 24 ?? 48 8D 05 ?? ?? ?? ?? 48 89 44 24 ?? E8", "Name"); if (a != 0) _nameDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 7); }
    public async Task CheatNamePtr() { var a = await CheatsUtilities.SmartAobScan("48 8B 0D ?? ?? ?? ?? 48 85 C9 74 ?? E8 ?? ?? ?? ?? 48 8B D8 EB", "Name Ptr"); if (a != 0) _namePtrDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 7); }
    public async Task CheatPrizeScale() { var a = await CheatsUtilities.SmartAobScan("F3 0F 59 05 ?? ?? ?? ?? F3 0F 58 C1 F3 0F 2C C0", "Prize Scale"); if (a != 0) _prizeScaleDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatSellFactor() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 05 ?? ?? ?? ?? F3 0F 59 C1 F3 0F 2C C0 85 C0", "Sell Factor"); if (a != 0) _sellFactorDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatSkillScoreMultiplier() { var a = await CheatsUtilities.SmartAobScan("F3 0F 59 87 ?? ?? ?? ?? F3 0F 58 C6 F3 48 0F 2C C0", "Skill Score"); if (a != 0) _skillScoreDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatDriftScoreMultiplier() { var a = await CheatsUtilities.SmartAobScan("F3 0F 59 83 ?? ?? ?? ?? F3 0F 58 C1 F3 48 0F 2C C0", "Drift Score"); if (a != 0) _driftScoreDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatSkillTreeWideEdit() { var a = await CheatsUtilities.SmartAobScan("44 8B 43 ?? 48 8B 53 ?? 48 8B 4B ?? E8", "Skill Tree Edit"); if (a != 0) _skillTreeDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90 }, 4); }
    public async Task CheatSkillTreePerksCost() { var a = await CheatsUtilities.SmartAobScan("8B 43 ?? 89 83 ?? ?? ?? ?? 48 8B 43 ?? 48 89 83", "Skill Tree Cost"); if (a != 0) _skillTreeCostDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90 }, 3); }
    public async Task CheatMissionTimeScale() { var a = await CheatsUtilities.SmartAobScan("F3 0F 59 05 ?? ?? ?? ?? F3 0F 11 47 ?? 48 8B 5C 24", "Mission Time"); if (a != 0) _missionTimeDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatSpeedZoneMultiplier() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 8B ?? ?? ?? ?? F3 0F 59 C1 F3 0F 11 83", "Speed Zone"); if (a != 0) _speedZoneDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatTrailblazerTimeScale() { var a = await CheatsUtilities.SmartAobScan("F3 0F 59 05 ?? ?? ?? ?? F3 0F 58 C1 0F 2F C6 73", "Trailblazer Time"); if (a != 0) _trailblazerDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatUnbreakableSkillScore() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 83 ?? ?? ?? ?? F3 0F 5C C1 0F 2F C7 77", "Unbreakable Skills"); if (a != 0) _unbreakableDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatRaceTimeScale() { var a = await CheatsUtilities.SmartAobScan("F3 0F 59 05 ?? ?? ?? ?? F3 0F 11 43 ?? 48 8B 43", "Race Time"); if (a != 0) _raceTimeDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatRemoveBuildCap() { var a = await CheatsUtilities.SmartAobScan("3B 83 ?? ?? ?? ?? 7C ?? 8B 83 ?? ?? ?? ?? 89 83", "Build Cap"); if (a != 0) _removeBuildCapDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 6); }
    public async Task CheatDangerSignMultiplier() { var a = await CheatsUtilities.SmartAobScan("F3 0F 59 05 ?? ?? ?? ?? F3 0F 58 C1 F3 48 0F 2C C0 48", "Danger Sign"); if (a != 0) _dangerSignDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatSpeedTrapMultiplier() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 05 ?? ?? ?? ?? F3 0F 59 C1 F3 48 0F 2C C0 3B", "Speed Trap"); if (a != 0) _speedTrapDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatDroneModeMaxHeightMulti() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 05 ?? ?? ?? ?? 0F 2F C1 73 ?? F3 0F 10 C1", "Drone Height"); if (a != 0) _droneMaxHeightDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }

    public void Cleanup() { _nameDetour?.Destroy(); _namePtrDetour?.Destroy(); _prizeScaleDetour?.Destroy(); _sellFactorDetour?.Destroy(); _skillScoreDetour?.Destroy(); _driftScoreDetour?.Destroy(); _skillTreeDetour?.Destroy(); _skillTreeCostDetour?.Destroy(); _missionTimeDetour?.Destroy(); _speedZoneDetour?.Destroy(); _trailblazerDetour?.Destroy(); _unbreakableDetour?.Destroy(); _raceTimeDetour?.Destroy(); _removeBuildCapDetour?.Destroy(); _dangerSignDetour?.Destroy(); _speedTrapDetour?.Destroy(); _droneMaxHeightDetour?.Destroy(); }
    public void Reset() { _nameDetour?.UnHook(); _namePtrDetour?.UnHook(); _prizeScaleDetour?.UnHook(); _sellFactorDetour?.UnHook(); _skillScoreDetour?.UnHook(); _driftScoreDetour?.UnHook(); _skillTreeDetour?.UnHook(); _skillTreeCostDetour?.UnHook(); _missionTimeDetour?.UnHook(); _speedZoneDetour?.UnHook(); _trailblazerDetour?.UnHook(); _unbreakableDetour?.UnHook(); _raceTimeDetour?.UnHook(); _removeBuildCapDetour?.UnHook(); _dangerSignDetour?.UnHook(); _speedTrapDetour?.UnHook(); _droneMaxHeightDetour?.UnHook(); }
    public void Revert() => Reset();
    public void Continue() { _nameDetour?.Hook(); _prizeScaleDetour?.Hook(); _sellFactorDetour?.Hook(); }
}

public class PhotomodeCheats : ICheatsBase, IRevertBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _noClipDetour, _noHeightDetour, _zoomDetour, _modifiersDetour;

    public async Task CheatNoClip() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 80 ?? ?? ?? ?? F3 0F 58 C2 F3 0F 11 80 ?? ?? ?? ?? F3 0F 10 80", "Photo NoClip"); if (a != 0) _noClipDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatNoHeightLimits() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 05 ?? ?? ?? ?? 0F 2F C1 76 ?? F3 0F 10 C1", "Photo Height"); if (a != 0) _noHeightDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatIncreasedZoom() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 05 ?? ?? ?? ?? 0F 2F C1 73 ?? 0F 28 C1", "Photo Zoom"); if (a != 0) _zoomDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatModifiers() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 05 ?? ?? ?? ?? F3 0F 5C C8 0F 2F CF 76", "Photo Modifiers"); if (a != 0) _modifiersDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }

    public void Cleanup() { _noClipDetour?.Destroy(); _noHeightDetour?.Destroy(); _zoomDetour?.Destroy(); _modifiersDetour?.Destroy(); }
    public void Reset() { _noClipDetour?.UnHook(); _noHeightDetour?.UnHook(); _zoomDetour?.UnHook(); _modifiersDetour?.UnHook(); }
    public void Revert() => Reset();
    public void Continue() { _noClipDetour?.Hook(); _noHeightDetour?.Hook(); _zoomDetour?.Hook(); _modifiersDetour?.Hook(); }
}

public class Sql : ICheatsBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private long _sqlExecAddr;
    private long _vTablePtr;

    public async Task SqlExecAobScan() { _sqlExecAddr = await CheatsUtilities.SmartAobScan("48 89 5C 24 ?? 48 89 74 24 ?? 57 48 83 EC ?? 48 8B F9 48 8B DA 48 8B 0D", "SQL Exec"); }
    public async Task GetVirtualFunctionPtr() { _vTablePtr = await CheatsUtilities.SmartAobScan("48 8B 05 ?? ?? ?? ?? 48 8B 48 ?? 48 85 C9 74 ?? 48 8B 01 48 FF 60", "SQL VTable"); }

    public void Query(string sql)
    {
        if (_sqlExecAddr == 0 || _vTablePtr == 0) { CheatsUtilities.ShowError("SQL", "Not scanned yet"); return; }
        // SQL execution requires complex injection setup with the game's internal SQLite engine
    }

    public void Cleanup() { _sqlExecAddr = 0; _vTablePtr = 0; }
    public void Reset() { _sqlExecAddr = 0; _vTablePtr = 0; }
}

public static class TuningOffsets
{
    public const int TireOffset = 0x0;
    public const int GearingOffset = 0x4;
    public const int AlignmentOffset = 0x8;
    public const int ArbOffset = 0xC;
    public const int SpringsOffset = 0x10;
    public const int DamperOffset = 0x14;
    public const int AeroOffset = 0x18;
    public const int BrakeOffset = 0x1C;
    public const int DiffOffset = 0x20;
}

public class TuningCheats : ICheatsBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private long _tuningBase;

    public async Task Scan() { _tuningBase = await CheatsUtilities.SmartAobScan("48 8B 05 ?? ?? ?? ?? 48 8B 88 ?? ?? ?? ?? 48 8B 01 FF 50 ?? 48 8B D8 48 85 C0 74 ?? 48 8B 80", "Tuning"); }
    public void Cleanup() { _tuningBase = 0; }
    public void Reset() { _tuningBase = 0; }
}

public class UnlocksCheats : ICheatsBase, IRevertBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _creditsDetour, _xpDetour, _spinsDetour, _skillPointsDetour;
    private Detour? _bxmlDetour, _seasonalDetour, _seriesDetour, _clothingDetour;

    public async Task CheatCredits() { var a = await CheatsUtilities.SmartAobScan("89 83 ?? ?? ?? ?? 48 8B 5C 24 ?? 48 83 C4 ?? 5F C3 CC CC CC CC 48 89 5C 24 ?? 48 89 74 24 ?? 57 48 83 EC ?? 8B F2", "Credits"); if (a != 0) _creditsDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 6); }
    public async Task CheatXp() { var a = await CheatsUtilities.SmartAobScan("01 83 ?? ?? ?? ?? 8B 83 ?? ?? ?? ?? 3B 83 ?? ?? ?? ?? 7C", "XP"); if (a != 0) _xpDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 6); }
    public async Task CheatSpins() { var a = await CheatsUtilities.SmartAobScan("01 83 ?? ?? ?? ?? 48 8B 5C 24 ?? 48 83 C4 ?? 5F C3 CC CC CC 48 89 5C 24 ?? 57", "Spins"); if (a != 0) _spinsDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 6); }
    public async Task CheatSkillPoints() { var a = await CheatsUtilities.SmartAobScan("01 83 ?? ?? ?? ?? 8B 83 ?? ?? ?? ?? 48 8B 5C 24 ?? 48 83 C4", "Skill Points"); if (a != 0) _skillPointsDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 6); }
    public async Task CheatBxmlEncryption() { var a = await CheatsUtilities.SmartAobScan("48 8B 05 ?? ?? ?? ?? 48 8B 48 ?? 48 85 C9 74 ?? E8 ?? ?? ?? ?? 84 C0 74 ?? 48 8B 05", "BXML"); if (a != 0) _bxmlDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 7); }
    public async Task CheatSeasonal() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 87 ?? ?? ?? ?? F3 0F 5C C1 0F 2F C6 76", "Seasonal"); if (a != 0) _seasonalDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatSeries() { var a = await CheatsUtilities.SmartAobScan("F3 0F 10 87 ?? ?? ?? ?? 0F 2F C1 76 ?? F3 0F 10 C1 F3 0F 11 87", "Series"); if (a != 0) _seriesDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 8); }
    public async Task CheatClothing() { var a = await CheatsUtilities.SmartAobScan("48 8B 05 ?? ?? ?? ?? 48 8B 48 ?? 48 85 C9 74 ?? E8 ?? ?? ?? ?? 48 85 C0 74 ?? 80 78", "Clothing"); if (a != 0) _clothingDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90 }, 7); }

    public void Cleanup() { _creditsDetour?.Destroy(); _xpDetour?.Destroy(); _spinsDetour?.Destroy(); _skillPointsDetour?.Destroy(); _bxmlDetour?.Destroy(); _seasonalDetour?.Destroy(); _seriesDetour?.Destroy(); _clothingDetour?.Destroy(); }
    public void Reset() { _creditsDetour?.UnHook(); _xpDetour?.UnHook(); _spinsDetour?.UnHook(); _skillPointsDetour?.UnHook(); _bxmlDetour?.UnHook(); _seasonalDetour?.UnHook(); _seriesDetour?.UnHook(); _clothingDetour?.UnHook(); }
    public void Revert() => Reset();
    public void Continue() { _creditsDetour?.Hook(); _xpDetour?.Hook(); _spinsDetour?.Hook(); }
}

public class ValueEncryption : ICheatsBase, IRevertBase
{
    private Mem Mem => Resources.MemorySingleton.GetInstance();
    private Detour? _encryptionDetour;

    public async Task CheatDisableValueEncryption()
    {
        var a = await CheatsUtilities.SmartAobScan("48 89 5C 24 ?? 48 89 6C 24 ?? 48 89 74 24 ?? 57 48 83 EC ?? 8B EA 48 8B F9 8B F1 48 8B 0D", "Value Encryption");
        if (a != 0) _encryptionDetour = Mem.CreateDetour((UIntPtr)a, new byte[] { 0xC3 }, 1);
    }

    public void Cleanup() { _encryptionDetour?.Destroy(); }
    public void Reset() { _encryptionDetour?.UnHook(); }
    public void Revert() => Reset();
    public void Continue() { _encryptionDetour?.Hook(); }
}
