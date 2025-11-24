using WebPortal.Models;

namespace WebPortal.Services;

public interface IWarriorService
{
    Task<List<Warrior>> GetAllAsync();
    Task<Warrior?> GetByIdAsync(int id);
    Task<Warrior> CreateAsync(Warrior warrior);
    Task<Warrior?> UpdateAsync(Warrior warrior);
    Task<bool> DeleteAsync(int id);
    Task<bool> SaveChangesAsync();
}