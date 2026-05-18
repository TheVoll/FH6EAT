// Resources - Pages Registry
// Created by Voll
using System.Windows.Controls;

namespace Forza_Mods_AIO.Resources;

public static class Pages
{
    private static readonly Dictionary<Type, Page> _pages = new();

    public static void Clear() => _pages.Clear();

    public static T GetPage<T>() where T : Page, new()
    {
        return (T)GetPage(typeof(T));
    }

    public static Page GetPage(Type pageType)
    {
        if (!_pages.ContainsKey(pageType))
        {
            _pages[pageType] = (Page)Activator.CreateInstance(pageType)!;
        }
        return _pages[pageType];
    }
}
