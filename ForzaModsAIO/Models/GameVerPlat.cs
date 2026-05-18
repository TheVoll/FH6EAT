// Models - Game Version and Platform Information
// Created by Voll
namespace Forza_Mods_AIO.Models;

public class GameVerPlat
{
    private static GameVerPlat? _instance;
    public static GameVerPlat GetInstance() => _instance ??= new GameVerPlat();

    public string Name { get; set; } = string.Empty;
    public string Platform { get; set; } = string.Empty;
    public string Update { get; set; } = string.Empty;
    public GameType Type { get; set; } = GameType.None;
}
