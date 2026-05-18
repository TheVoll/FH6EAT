// Models - Debug Info
// Created by Voll
using System.Collections.ObjectModel;

namespace Forza_Mods_AIO.Models;

public class DebugInfoReport
{
    public string Info { get; set; } = string.Empty;
    public DateTime ReportedAt { get; set; } = DateTime.Now;
}

public class DebugSession
{
    public string Name { get; set; } = string.Empty;
    public ObservableCollection<DebugInfoReport> DebugInfoReports { get; set; } = new();
}
