// Resources - Memory Singleton
// Created by Voll
using Mem = Memory.Mem;

namespace Forza_Mods_AIO.Resources;

public static class MemorySingleton
{
    private static Mem? _instance;

    public static Mem GetInstance()
    {
        _instance ??= new Mem();
        Mem.DefaultInstance = _instance;
        return _instance;
    }
}
