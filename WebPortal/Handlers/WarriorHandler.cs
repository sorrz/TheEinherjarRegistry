using WebPortal.Models;
using WebPortal.Services;

namespace WebPortal.Handlers;


/// <summary>
/// Handler for warrior operations, Implementing IWarriorHandler interface
/// </summary>
public class WarriorHandler : IWarriorHandler
{
    private readonly IWarriorService _warriorService;

    public WarriorHandler(IWarriorService warriorService)
    {
        _warriorService = warriorService;
    }


    public async Task<List<Warrior>> GetWarriorsAsync()
    {
       return await _warriorService.GetAllAsync();
    }

    public async Task<Warrior> GetWarriorByIdAsync(int id)
    {
        return await _warriorService.GetByIdAsync(id);
    }

    public async Task<bool> DeleteWarriorAsync(int id)
    {
        return await _warriorService.DeleteAsync(id);
    }

    public async Task<Warrior> CreateWarriorAsync(Warrior warrior)
    {
        return await _warriorService.CreateAsync(warrior);
    }

    public async Task<Warrior> UpdateWarriorAsync(Warrior warrior)
    {
       var result =  await _warriorService.UpdateAsync(warrior);
       return result ?? throw new Exception("Warrior not found");
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _warriorService.SaveChangesAsync();
    }
}