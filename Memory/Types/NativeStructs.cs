// Memory Library - Native Structures and Enums
// Created by Voll
using System.Runtime.InteropServices;

namespace Memory.Types;

[StructLayout(LayoutKind.Sequential)]
public struct SystemInfo
{
    public ushort ProcessorArchitecture;
    public ushort _reserved;
    public uint PageSize;
    public IntPtr MinimumApplicationAddress;
    public IntPtr MaximumApplicationAddress;
    public IntPtr ActiveProcessorMask;
    public uint NumberOfProcessors;
    public uint ProcessorType;
    public uint AllocationGranularity;
    public ushort ProcessorLevel;
    public ushort ProcessorRevision;
}

[StructLayout(LayoutKind.Sequential)]
public struct MemoryBasicInformation32
{
    public uint BaseAddress;
    public uint AllocationBase;
    public uint AllocationProtect;
    public uint RegionSize;
    public uint State;
    public uint Protect;
    public uint Type;
}

[StructLayout(LayoutKind.Sequential)]
public struct MemoryBasicInformation64
{
    public ulong BaseAddress;
    public ulong AllocationBase;
    public uint AllocationProtect;
    public uint Alignment1;
    public ulong RegionSize;
    public uint State;
    public uint Protect;
    public uint Type;
    public uint Alignment2;
}

[StructLayout(LayoutKind.Sequential)]
public struct MemoryBasicInformation
{
    public IntPtr BaseAddress;
    public IntPtr AllocationBase;
    public uint AllocationProtect;
    public IntPtr RegionSize;
    public uint State;
    public uint Protect;
    public uint Type;
}

[Flags]
public enum MemoryProtection : uint
{
    Execute = 0x10,
    ExecuteRead = 0x20,
    ExecuteReadWrite = 0x40,
    ExecuteWriteCopy = 0x80,
    NoAccess = 0x01,
    ReadOnly = 0x02,
    ReadWrite = 0x04,
    WriteCopy = 0x08,
    GuardModifierFlag = 0x100,
    NoCacheModifierFlag = 0x200,
    WriteCombineModifierFlag = 0x400
}

public enum OpenProcessResults
{
    InvalidArgument,
    ProcessNotFound,
    NotResponding,
    FailedToOpenHandle,
    Success
}

public enum DetourType
{
    Jump,
    JumpFar,
    Call,
    Unspecified
}
