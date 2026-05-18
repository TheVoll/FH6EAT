// Memory Library - Memory Region Result
// Created by Voll
namespace Memory.Types;

public struct MemoryRegionResult
{
    public UIntPtr CurrentBaseAddress { get; set; }
    public long RegionSize { get; set; }
    public UIntPtr RegionBase { get; set; }
}
