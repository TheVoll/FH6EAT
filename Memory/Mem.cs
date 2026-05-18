// Memory Library - Core Memory Manipulation Class
// Created by Voll
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Memory.Types;

namespace Memory;

/// <summary>
/// Core memory manipulation class for reading/writing process memory,
/// AoB scanning, signature scanning, and creating code detours.
/// </summary>
public class Mem
{
    public static Mem? DefaultInstance { get; set; }

    public Proc MProc = new();
    private readonly ConcurrentDictionary<string, byte[]> _memoryCache = new();
    private readonly ConcurrentDictionary<string, IEnumerable<long>> _signatureResultCache = new();
    public List<Task> SigScanTasks = new();

    #region Process Management

    public IntPtr VirtualQueryEx(IntPtr hProcess, UIntPtr lpAddress, out MemoryBasicInformation64 lpBuffer)
    {
        return Imps.Native_VirtualQueryEx(hProcess, lpAddress, out lpBuffer,
            (uint)Marshal.SizeOf<MemoryBasicInformation64>());
    }

    public OpenProcessResults OpenProcess(int processId)
    {
        if (processId <= 0)
            return OpenProcessResults.InvalidArgument;

        try
        {
            var process = Process.GetProcessById(processId);
            if (process == null)
                return OpenProcessResults.ProcessNotFound;

            if (!process.Responding)
                return OpenProcessResults.NotResponding;

            MProc.Process = process;
            MProc.ProcessId = processId;
            MProc.Handle = Imps.OpenProcess(0x1F0FFF, false, processId);

            if (MProc.Handle == IntPtr.Zero)
                return OpenProcessResults.FailedToOpenHandle;

            bool isWow64;
            Imps.IsWow64Process(MProc.Handle, out isWow64);
            MProc.Is64Bit = !isWow64;

            return OpenProcessResults.Success;
        }
        catch
        {
            return OpenProcessResults.ProcessNotFound;
        }
    }

    public bool IsProcessRunning(string processName)
    {
        return Process.GetProcesses().Any(p =>
        {
            try { return p.ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase); }
            catch { return false; }
        });
    }

    public OpenProcessResults OpenProcess(string processName)
    {
        var pid = GetProcIdFromName(processName);
        return pid <= 0 ? OpenProcessResults.ProcessNotFound : OpenProcess(pid);
    }

    public int GetProcIdFromName(string name)
    {
        var cleanName = name.Replace(".exe", "", StringComparison.OrdinalIgnoreCase);
        var process = Process.GetProcesses().FirstOrDefault(p =>
        {
            try { return p.ProcessName.Equals(cleanName, StringComparison.OrdinalIgnoreCase); }
            catch { return false; }
        });
        return process?.Id ?? 0;
    }

    #endregion

    #region Memory Protection

    public bool ChangeProtection(UIntPtr address, uint size, uint newProtect, out uint oldProtect)
    {
        return Imps.VirtualProtectEx(MProc.Handle, address, size, newProtect, out oldProtect);
    }

    #endregion

    #region Pointer Following

    public UIntPtr FollowMultiLevelPointer(UIntPtr baseAddress, int[] offsets)
    {
        var current = baseAddress;

        for (int i = 0; i < offsets.Length; i++)
        {
            if (MProc.Is64Bit)
            {
                var value = ReadMemory<long>(current);
                current = (UIntPtr)((long)value + offsets[i]);
            }
            else
            {
                var value = ReadMemory<int>(current);
                current = (UIntPtr)(value + offsets[i]);
            }
        }

        return current;
    }

    #endregion

    #region Detours

    public Detour CreateDetour(UIntPtr address, byte[] newBytes, int originalByteCount)
    {
        var detour = new Detour(this);
        detour.Setup(address, newBytes, originalByteCount);
        return detour;
    }

    public Detour CreateFarDetour(UIntPtr hookAddress, byte[] caveBytes, int originalByteCount)
    {
        var allocAddress = FindFreeBlockForRegion(hookAddress, (uint)caveBytes.Length);
        if (allocAddress == UIntPtr.Zero)
            allocAddress = Imps.VirtualAllocEx(MProc.Handle, UIntPtr.Zero, (uint)caveBytes.Length + 64,
                Imps.MemCommit | Imps.MemReserve, Imps.ExecuteReadwrite);

        if (allocAddress == UIntPtr.Zero)
            return new Detour(this);

        WriteArrayMemory(allocAddress, caveBytes);

        var jumpBytes = new byte[14];
        jumpBytes[0] = 0xFF;
        jumpBytes[1] = 0x25;
        jumpBytes[2] = 0x00;
        jumpBytes[3] = 0x00;
        jumpBytes[4] = 0x00;
        jumpBytes[5] = 0x00;
        var addrBytes = BitConverter.GetBytes((long)allocAddress);
        Array.Copy(addrBytes, 0, jumpBytes, 6, 8);

        var detour = CreateDetour(hookAddress, jumpBytes, originalByteCount);
        detour.AllocatedAddress = allocAddress;
        return detour;
    }

    public Detour CreateCallDetour(UIntPtr hookAddress, byte[] caveBytes, int originalByteCount)
    {
        var allocAddress = Imps.VirtualAllocEx(MProc.Handle, UIntPtr.Zero, (uint)caveBytes.Length + 64,
            Imps.MemCommit | Imps.MemReserve, Imps.ExecuteReadwrite);

        if (allocAddress == UIntPtr.Zero)
            return new Detour(this);

        WriteArrayMemory(allocAddress, caveBytes);

        var detour = CreateDetour(hookAddress, CalculateDetour(hookAddress, allocAddress, DetourType.Call), originalByteCount);
        detour.AllocatedAddress = allocAddress;
        return detour;
    }

    public byte[] CalculateDetour(UIntPtr from, UIntPtr to, DetourType type)
    {
        long offset = (long)to - (long)from - 5;

        switch (type)
        {
            case DetourType.Jump:
                var jmpBytes = new byte[5];
                jmpBytes[0] = 0xE9;
                Array.Copy(BitConverter.GetBytes((int)offset), 0, jmpBytes, 1, 4);
                return jmpBytes;

            case DetourType.Call:
                var callBytes = new byte[5];
                callBytes[0] = 0xE8;
                Array.Copy(BitConverter.GetBytes((int)offset), 0, callBytes, 1, 4);
                return callBytes;

            case DetourType.JumpFar:
                var farBytes = new byte[14];
                farBytes[0] = 0xFF;
                farBytes[1] = 0x25;
                var absAddr = BitConverter.GetBytes((long)to);
                Array.Copy(absAddr, 0, farBytes, 6, 8);
                return farBytes;

            default:
                return Array.Empty<byte>();
        }
    }

    public UIntPtr FindFreeBlockForRegion(UIntPtr baseAddress, uint size)
    {
        var minAddr = (long)baseAddress - 0x70000000;
        var maxAddr = (long)baseAddress + 0x70000000;

        if (minAddr < 0x10000) minAddr = 0x10000;

        var current = (UIntPtr)minAddr;

        while ((long)current < maxAddr)
        {
            MemoryBasicInformation64 mbi;
            if (VirtualQueryEx(MProc.Handle, current, out mbi) == IntPtr.Zero)
                break;

            if (mbi.State == Imps.MemFree && mbi.RegionSize >= size)
            {
                var allocAddr = Imps.VirtualAllocEx(MProc.Handle, current, size,
                    Imps.MemCommit | Imps.MemReserve, Imps.ExecuteReadwrite);

                if (allocAddr != UIntPtr.Zero)
                    return allocAddr;
            }

            current = (UIntPtr)(mbi.BaseAddress + mbi.RegionSize);
        }

        return UIntPtr.Zero;
    }

    #endregion

    #region AoB Scanning

    public async Task<IEnumerable<long>> AoBScan(string search, bool writable = false,
        bool executable = true, bool mapped = false, bool readable = true)
    {
        return await AoBScan(0, long.MaxValue, search, writable, executable, mapped, readable);
    }

    public async Task<IEnumerable<long>> AoBScan(long start, long end, string search,
        bool writable = false, bool executable = true, bool mapped = false, bool readable = true)
    {
        var memRegionList = new List<MemoryRegionResult>();

        Imps.GetSystemInfo(out var sysInfo);

        var procMinAddr = (UIntPtr)start;
        var procMaxAddr = (UIntPtr)Math.Min(end, (long)sysInfo.MaximumApplicationAddress);

        if ((ulong)procMinAddr > (ulong)procMaxAddr)
            return Enumerable.Empty<long>();

        var current = procMinAddr;

        while ((ulong)current < (ulong)procMaxAddr)
        {
            MemoryBasicInformation64 mbi;
            VirtualQueryEx(MProc.Handle, current, out mbi);

            if (mbi.RegionSize == 0)
                break;

            bool isValid = mbi.State == Imps.MemCommit;
            if (isValid && !mapped) isValid = mbi.Type != Imps.MemMapped;
            if (isValid && !readable) isValid = (mbi.Protect & Imps.ReadOnly) == 0;
            if (isValid && !writable) isValid = true;
            if (isValid && executable) isValid = true;
            if (isValid && (mbi.Protect & Imps.Guard) != 0) isValid = false;
            if (isValid && mbi.Protect == Imps.NoAccess) isValid = false;

            if (isValid)
            {
                memRegionList.Add(new MemoryRegionResult
                {
                    CurrentBaseAddress = (UIntPtr)mbi.BaseAddress,
                    RegionSize = (long)mbi.RegionSize,
                    RegionBase = (UIntPtr)mbi.AllocationBase
                });
            }

            current = (UIntPtr)(mbi.BaseAddress + mbi.RegionSize);
        }

        var bagResult = new ConcurrentBag<long>();
        var (aobPattern, mask) = Utils.ParseSig(search);

        var tasks = memRegionList.Select(region => Task.Run(() =>
        {
            CompareScan(region, aobPattern, mask, bagResult);
        }));

        await Task.WhenAll(tasks);
        return bagResult.OrderBy(x => x);
    }

    public Task<IEnumerable<long>> AoBScan(string moduleName, string search)
    {
        var module = MProc.Process?.Modules.Cast<ProcessModule>()
            .FirstOrDefault(m => m.ModuleName?.Equals(moduleName, StringComparison.OrdinalIgnoreCase) == true);

        if (module == null)
            return Task.FromResult(Enumerable.Empty<long>());

        long start = (long)module.BaseAddress;
        long end = start + module.ModuleMemorySize;

        return AoBScan(start, end, search);
    }

    public void CompareScan(MemoryRegionResult region, byte[] aobPattern, bool[] mask, ConcurrentBag<long> bagResult)
    {
        var buffer = new byte[(int)region.RegionSize];
        Imps.ReadProcessMemory(MProc.Handle, region.CurrentBaseAddress, buffer, buffer.Length, out _);

        for (int i = 0; i <= buffer.Length - aobPattern.Length; i++)
        {
            bool found = true;
            for (int j = 0; j < aobPattern.Length; j++)
            {
                if (mask[j] && buffer[i + j] != aobPattern[j])
                {
                    found = false;
                    break;
                }
            }

            if (found)
                bagResult.Add((long)region.CurrentBaseAddress + i);
        }
    }

    public bool FindPattern(byte[] buffer, byte[] pattern, bool[] mask, out int offset)
    {
        offset = -1;
        for (int i = 0; i <= buffer.Length - pattern.Length; i++)
        {
            bool found = true;
            for (int j = 0; j < pattern.Length; j++)
            {
                if (mask[j] && buffer[i + j] != pattern[j])
                {
                    found = false;
                    break;
                }
            }
            if (found)
            {
                offset = i;
                return true;
            }
        }
        return false;
    }

    #endregion

    #region Signature Scanning

    public async Task<IEnumerable<long>> ScanForSig(string sig, int resultLimit = 1, string? module = null)
    {
        var (sigBytes, maskBytes) = Utils.ParseSig(sig);

        ProcessModule? targetModule = null;
        if (module != null)
        {
            targetModule = MProc.Process?.Modules.Cast<ProcessModule>()
                .FirstOrDefault(m => m.ModuleName?.Equals(module, StringComparison.OrdinalIgnoreCase) == true);
        }
        else
        {
            targetModule = MProc.Process?.MainModule;
        }

        if (targetModule == null)
            return Enumerable.Empty<long>();

        long startAddress = (long)targetModule.BaseAddress;
        int moduleSize = targetModule.ModuleMemorySize;

        var buffer = new byte[moduleSize];
        Imps.ReadProcessMemory(MProc.Handle, (UIntPtr)startAddress, buffer, buffer.Length, out _);

        var addresses = new ConcurrentBag<long>();
        var foundCountPtr = new int[1];

        int threadCount = Environment.ProcessorCount;
        int bytesPerTask = moduleSize / threadCount;

        var tasks = new List<Task>();
        for (int i = 0; i < threadCount; i++)
        {
            int taskStart = i * bytesPerTask;
            int taskEnd = (i == threadCount - 1) ? moduleSize - sigBytes.Length : (i + 1) * bytesPerTask;

            tasks.Add(Task.Run(() =>
            {
                for (int pos = taskStart; pos < taskEnd; pos++)
                {
                    if (Interlocked.CompareExchange(ref foundCountPtr[0], 0, 0) >= resultLimit)
                        return;

                    bool match = true;
                    for (int j = 0; j < sigBytes.Length; j++)
                    {
                        if (maskBytes[j] && buffer[pos + j] != sigBytes[j])
                        {
                            match = false;
                            break;
                        }
                    }

                    if (match)
                    {
                        addresses.Add(startAddress + pos);
                        Interlocked.Increment(ref foundCountPtr[0]);
                    }
                }
            }));
        }

        await Task.WhenAll(tasks);
        return addresses.OrderBy(x => x).Take(resultLimit);
    }

    #endregion

    #region Memory Read

    public bool ReadBit(UIntPtr address, int bitIndex)
    {
        var b = ReadMemory<byte>(address);
        return (b & (1 << bitIndex)) != 0;
    }

    public T ReadMemory<T>(UIntPtr address) where T : unmanaged
    {
        int size = Marshal.SizeOf<T>();
        var buffer = new byte[size];
        Imps.ReadProcessMemory(MProc.Handle, address, buffer, size, out _);

        var handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
        try
        {
            return Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());
        }
        finally
        {
            handle.Free();
        }
    }

    public string ReadStringMemory(UIntPtr address, int length, bool isUnicode = true)
    {
        var buffer = new byte[isUnicode ? length * 2 : length];
        Imps.ReadProcessMemory(MProc.Handle, address, buffer, buffer.Length, out _);
        return isUnicode
            ? System.Text.Encoding.Unicode.GetString(buffer).TrimEnd('\0')
            : System.Text.Encoding.ASCII.GetString(buffer).TrimEnd('\0');
    }

    public T[]? ReadArrayMemory<T>(UIntPtr address, int count) where T : unmanaged
    {
        int elementSize = Marshal.SizeOf<T>();
        var buffer = new byte[elementSize * count];

        if (!Imps.ReadProcessMemory(MProc.Handle, address, buffer, buffer.Length, out _))
            return null;

        var result = new T[count];
        var handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
        try
        {
            var ptr = handle.AddrOfPinnedObject();
            for (int i = 0; i < count; i++)
            {
                result[i] = Marshal.PtrToStructure<T>(IntPtr.Add(ptr, i * elementSize));
            }
            return result;
        }
        finally
        {
            handle.Free();
        }
    }

    #endregion

    #region Memory Write

    public void WriteBit(UIntPtr address, int bitIndex, bool value)
    {
        var b = ReadMemory<byte>(address);
        if (value)
            b |= (byte)(1 << bitIndex);
        else
            b &= (byte)~(1 << bitIndex);
        WriteMemory(address, b);
    }

    public bool WriteMemory<T>(UIntPtr address, T value) where T : unmanaged
    {
        int size = Marshal.SizeOf<T>();
        var buffer = new byte[size];
        var handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
        try
        {
            Marshal.StructureToPtr(value, handle.AddrOfPinnedObject(), false);
        }
        finally
        {
            handle.Free();
        }

        return Imps.WriteProcessMemory(MProc.Handle, address, buffer, size, out _);
    }

    public bool WriteStringMemory(UIntPtr address, string value, bool isUnicode = true)
    {
        var buffer = isUnicode
            ? System.Text.Encoding.Unicode.GetBytes(value + "\0")
            : System.Text.Encoding.ASCII.GetBytes(value + "\0");

        return Imps.WriteProcessMemory(MProc.Handle, address, buffer, buffer.Length, out _);
    }

    public bool WriteArrayMemory<T>(UIntPtr address, T[] values) where T : unmanaged
    {
        int elementSize = Marshal.SizeOf<T>();
        var buffer = new byte[elementSize * values.Length];
        var handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
        try
        {
            var ptr = handle.AddrOfPinnedObject();
            for (int i = 0; i < values.Length; i++)
            {
                Marshal.StructureToPtr(values[i], IntPtr.Add(ptr, i * elementSize), false);
            }
        }
        finally
        {
            handle.Free();
        }

        return Imps.WriteProcessMemory(MProc.Handle, address, buffer, buffer.Length, out _);
    }

    public bool WriteArrayMemory(UIntPtr address, byte[] bytes)
    {
        return Imps.WriteProcessMemory(MProc.Handle, address, bytes, bytes.Length, out _);
    }

    #endregion
}
