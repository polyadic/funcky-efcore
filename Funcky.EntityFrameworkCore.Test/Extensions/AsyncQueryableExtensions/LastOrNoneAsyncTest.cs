using Funcky.Extensions;
using Xunit;

namespace Funcky.EntityFrameworkCore.Test.Extensions.AsyncQueryableExtensions;

public sealed class LastOrNoneAsyncTest
{
    [Fact]
    public async Task ReturnsNoneWhenNoMatchingEntitiesAreFound()
    {
        using var db = new TestDbContext();
        Assert.None(await db.People.LastOrNoneAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ReturnsSomeWhenOneEntityIsFound()
    {
        using var db = new TestDbContext();

        var insertedPerson = new Person { FirstName = "Jane", LastName = "Doe" };
        await db.People.AddAsync(insertedPerson, TestContext.Current.CancellationToken);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);

        var person = Assert.Some(await db.People.LastOrNoneAsync(TestContext.Current.CancellationToken));
        Assert.Equal(insertedPerson.Id, person.Id);
    }

    [Fact]
    public async Task ReturnsSomeWhenAMatchingEntityIsFound()
    {
        using var db = new TestDbContext();

        var insertedPerson1 = new Person { FirstName = "Jane", LastName = "A" };
        await db.People.AddAsync(insertedPerson1, TestContext.Current.CancellationToken);
        var insertedPerson2 = new Person { FirstName = "Jane", LastName = "B" };
        await db.People.AddAsync(insertedPerson2, TestContext.Current.CancellationToken);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);

        var person = Assert.Some(await db.People.OrderBy(p => p.LastName).LastOrNoneAsync(p => p.FirstName == "Jane", TestContext.Current.CancellationToken));
        Assert.Equal(insertedPerson2.Id, person.Id);
    }

    [Fact]
    public async Task ReturnsTheLastMatchingEntity()
    {
        using var db = new TestDbContext();

        var insertedPerson1 = new Person { FirstName = "Jane", LastName = "Doe" };
        await db.People.AddAsync(insertedPerson1, TestContext.Current.CancellationToken);
        var insertedPerson2 = new Person { FirstName = "Peter", LastName = "Example" };
        await db.People.AddAsync(insertedPerson2, TestContext.Current.CancellationToken);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);

        var person = Assert.Some(await db.People.OrderBy(p => p.LastName).LastOrNoneAsync(TestContext.Current.CancellationToken));
        Assert.Equal(insertedPerson2.Id, person.Id);
    }
}
