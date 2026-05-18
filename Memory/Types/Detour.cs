// Memory Library - Code Detour
// Created by Voll
namespace Memory.Types;

public class Detour
{
    public bool IsHooked { get; set; }
    public bool IsSetup { get; set; }
    public UIntPtr VariableAddress { get; set; }
    public UIntPtr AllocatedAddress { get; set; }
    public UIntPtr DetourAddr { get; set; }

    private byte[] _realOriginalBytes = Array.Empty<byte>();
    private byte[] _newBytes = Array.Empty<byte>();
    private readonly Mem _mem;

    public Detour(Mem mem)
    {
        _mem = mem;
    }

    public void Setup(UIntPtr address, byte[] newBytes, int originalByteCount)
    {
        if (IsSetup) return;

        var originalBytes = _mem.ReadArrayMemory<byte>(address, originalByteCount);
        _realOriginalBytes = originalBytes ?? Array.Empty<byte>();
        _newBytes = newBytes;
        DetourAddr = address;
        IsSetup = true;
    }

    public void Destroy()
    {
        if (!IsSetup) return;
        UnHook();

        if (AllocatedAddress != UIntPtr.Zero)
        {
            Imps.VirtualFreeEx(_mem.MProc.Handle, AllocatedAddress, 0, 0x8000);
            AllocatedAddress = UIntPtr.Zero;
        }

        IsSetup = false;
    }

    public void Toggle()
    {
        if (IsHooked)
            UnHook();
        else
            Hook();
    }

    public void Hook()
    {
        if (!IsSetup || IsHooked) return;
        _mem.WriteArrayMemory(DetourAddr, _newBytes);
        IsHooked = true;
    }

    public void UnHook()
    {
        if (!IsSetup || !IsHooked) return;
        _mem.WriteArrayMemory(DetourAddr, _realOriginalBytes);
        IsHooked = false;
    }

    public void UpdateVariable<T>(T value) where T : unmanaged
    {
        if (!IsSetup || VariableAddress == UIntPtr.Zero) return;
        _mem.WriteMemory(VariableAddress, value);
    }

    public void UpdateVariable(byte[] value)
    {
        if (!IsSetup || VariableAddress == UIntPtr.Zero) return;
        _mem.WriteArrayMemory(VariableAddress, value);
    }

    public T ReadVariable<T>() where T : unmanaged
    {
        if (!IsSetup || VariableAddress == UIntPtr.Zero) return default;
        return _mem.ReadMemory<T>(VariableAddress);
    }

    public override string ToString()
    {
        return $"Detour @ 0x{DetourAddr:X} | Hooked={IsHooked} | Setup={IsSetup} | Alloc=0x{AllocatedAddress:X} | Var=0x{VariableAddress:X}";
    }
}
