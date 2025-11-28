using WebPortal.Models;

namespace WebPortal.Handlers;
/// <summary>
/// DONT LOOK AT ME, I'M ACTUALLY AN API
/// </summary>
public interface IWarriorHandler
{
    Task<List<Warrior>> GetWarriorsAsync();
    Task<Warrior?> GetWarriorByIdAsync(int id);
    Task<bool> DeleteWarriorAsync(int id);
    Task<Warrior> CreateWarriorAsync(Warrior warrior);
    Task<Warrior> UpdateWarriorAsync(Warrior warrior);
    Task<bool> SaveChangesAsync();
}