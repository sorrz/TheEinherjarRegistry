using WebPortal.Models;

namespace WebPortal.Services;

/// <summary>
/// I'M THE SERVICE INTERFACE'
/// </summary>
public interface IWarriorService
{
    Task<List<Warrior>> GetAllAsync();
    Task<Warrior?> GetByIdAsync(int id);
    Task<Warrior> CreateAsync(Warrior warrior);
    Task<Warrior?> UpdateAsync(Warrior warrior);
    Task<bool> DeleteAsync(int id);
    Task<bool> SaveChangesAsync();
}