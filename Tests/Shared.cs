namespace Tests;

public static class Shared
{
    public static IDbContextFactory<ManufacturerManagerDbContext> GetInMemoryDbContext()
    {
        var options = BuildOptions();
        return new TestDbContextFactory(options);
    }

    private static DbContextOptions<ManufacturerManagerDbContext> BuildOptions() =>
        new DbContextOptionsBuilder<ManufacturerManagerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

}
