// Resources - Cheats Registry
// Created by Voll
using Forza_Mods_AIO.Cheats;

namespace Forza_Mods_AIO.Resources;

public static class Cheats
{
    private static readonly Dictionary<string, ICheatsBase> _cheats = new();

    public static T GetClass<T>() where T : class, ICheatsBase, new()
    {
        var key = typeof(T).FullName ?? typeof(T).Name;
        if (!_cheats.ContainsKey(key))
        {
            _cheats[key] = new T();
        }
        return (T)_cheats[key];
    }

    public static void Clear()
    {
        foreach (var cheat in _cheats.Values)
        {
            cheat.Cleanup();
        }
        _cheats.Clear();
    }
}
