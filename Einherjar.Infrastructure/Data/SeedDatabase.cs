using WebPortal.Models;

namespace Einherjar.Infrastructure.Data;

public static class SeedDatabase
{
    public static void DoSeed(WarriorDbContext db)
    {
        db.Database.EnsureCreated();

        if (db.Warriors.Any()) return;

        var faker = new Bogus.Faker<Warrior>()
            .RuleFor(w => w.Name, f => f.Name.FullName())
            .RuleFor(w => w.Email, f => f.Internet.Email())
            .RuleFor(w => w.PhoneNumber, f => f.Phone.PhoneNumber());

        var warriors = faker.Generate(5);
        db.Warriors.AddRange(warriors);
        db.SaveChanges();
    }
}