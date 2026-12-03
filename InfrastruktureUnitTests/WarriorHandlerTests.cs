using WebPortal.Handlers;
using WebPortal.Models;
using WebPortal.Services;

namespace InfrastruktureUnitTests;

// ============================================================================
// STEG 1.5 – TESTDUBBLETTER (fake)
// ----------------------------------------------------------------------------
// WarriorHandler beror på IWarriorService. I ett enhetstest vill vi inte ha
// någon databas alls, så vi ger handlern en egen, handskriven "fake" som
// returnerar precis det testet behöver.
// (I verkliga projekt används ofta Moq eller NSubstitute för detta.)
// ============================================================================
public class WarriorHandlerTests
{
    // [Fact]
    // public async Task UpdateWarriorAsync_Throws_WhenServiceCannotFindWarrior()
    // {
        // var fake = new FakeWarriorService { UpdateResult = null };   // "finns inte"
        // var sut = new WarriorHandler(fake);

        // var ex = await Assert.ThrowsAsync<Exception>(() =>
            // sut.UpdateWarriorAsync(new Warrior { Id = 7, Name = "Loke", Email = "-", PhoneNumber = "-" }));

        // Assert.Equal("Warrior not found", ex.Message);
        // Assert.Equal(1, fake.UpdateCalls);   // handlern frågade servicen exakt en gång
    // }

    // private sealed class FakeWarriorService : IWarriorService
    // {
        // public Warrior? UpdateResult { get; set; }
        // public int UpdateCalls { get; private set; }

        // public Task<Warrior?> UpdateAsync(Warrior warrior)
        // {
            // UpdateCalls++;
            // return Task.FromResult(UpdateResult);
        // }

        // // Resten behövs inte i det här testet.
        // public Task<List<Warrior>> GetAllAsync() => throw new NotImplementedException();
        // public Task<Warrior?> GetByIdAsync(int id) => throw new NotImplementedException();
        // public Task<Warrior> CreateAsync(Warrior warrior) => throw new NotImplementedException();
        // public Task<bool> DeleteAsync(int id) => throw new NotImplementedException();
        // public Task<bool> SaveChangesAsync() => throw new NotImplementedException();
    // }
}
