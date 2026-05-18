// Cheats - Base Interfaces
// Created by Voll
namespace Forza_Mods_AIO.Cheats;

public interface ICheatsBase
{
    void Cleanup();
    void Reset();
}

public interface IRevertBase
{
    void Revert();
    void Continue();
}
