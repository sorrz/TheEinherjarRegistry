using Einherjar.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using WebPortal.Models;

namespace WebPortal.Services;


/// <summary>
/// I'M THE SERVICE IMPLEMENTATION FOR DATABASE ACCESS
/// </summary>
public class WarriorService : IWarriorService
{
    private readonly WarriorDbContext _warriorContext;

    public WarriorService(WarriorDbContext warriorContext)
    {
        _warriorContext = warriorContext;
    }


    public async Task<List<Warrior>> GetAllAsync()
    {
        var result = await _warriorContext.Warriors.ToListAsync();
        return result;
    }

    public async Task<Warrior?> GetByIdAsync(int id)
    {
        return await _warriorContext.Warriors
            .FirstOrDefaultAsync(w => w.Id == id);
    }

    public async Task<Warrior> CreateAsync(Warrior warrior)
    {
        await _warriorContext.Warriors.AddAsync(warrior);

        await _warriorContext.SaveChangesAsync();
        return warrior;
    }

    public async Task<Warrior?> UpdateAsync(Warrior warrior)
    {
        var existing = await _warriorContext.Warriors.FindAsync(warrior.Id);
        if (existing != null)
        {
            existing.Name = warrior.Name;
            existing.Email = warrior.Email;
            existing.PhoneNumber = warrior.PhoneNumber;
            await _warriorContext.SaveChangesAsync();
        }
        else return null;
        return warrior;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var warrior = await _warriorContext.Warriors.FindAsync(id);

        if (warrior == null) return false;
        
        _warriorContext.Warriors.Remove(warrior);
        await _warriorContext.SaveChangesAsync();

        return true;
    }

    public async Task<bool> SaveChangesAsync()
    {
        try
        {
            await _warriorContext.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
        return true;
    }
}