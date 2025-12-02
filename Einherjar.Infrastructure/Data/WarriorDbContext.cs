using Microsoft.EntityFrameworkCore;
using WebPortal.Models;

namespace Einherjar.Infrastructure.Data;

public class WarriorDbContext : DbContext
{
    public WarriorDbContext(DbContextOptions<WarriorDbContext> options)
        : base(options) { }

    public virtual DbSet<Warrior> Warriors { get; set; }
}