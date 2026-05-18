// Models - Search Result
// Created by Voll
using System.Windows;

namespace Forza_Mods_AIO.Models;

public struct SearchResult
{
    public string Name { get; set; }
    public string Category { get; set; }
    public string Feature { get; set; }
    public string Page { get; set; }
    public Type? PageType { get; set; }
    public FrameworkElement? FrameworkElement { get; set; }
    public FrameworkElement? DropDownExpander { get; set; }

    public bool Contains(string query)
    {
        return Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
               Category.Contains(query, StringComparison.OrdinalIgnoreCase) ||
               Feature.Contains(query, StringComparison.OrdinalIgnoreCase);
    }
}
