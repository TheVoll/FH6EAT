// Resources - Debug Sessions
// Created by Voll
using System.Collections.ObjectModel;
using Forza_Mods_AIO.Models;

namespace Forza_Mods_AIO.Resources;

public static class DebugSessions
{
    private static ObservableCollection<DebugSession>? _instance;

    public static ObservableCollection<DebugSession> GetInstance()
    {
        _instance ??= new ObservableCollection<DebugSession>();
        return _instance;
    }
}
