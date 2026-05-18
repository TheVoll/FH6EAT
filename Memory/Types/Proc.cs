// Memory Library - Process Information
// Created by Voll
using System.Diagnostics;

namespace Memory.Types;

public class Proc
{
    public Process? Process { get; set; }
    public IntPtr Handle { get; set; }
    public bool Is64Bit { get; set; }
    public int ProcessId { get; set; }

    public Proc()
    {
        Handle = IntPtr.Zero;
        Is64Bit = true;
        ProcessId = 0;
    }
}
