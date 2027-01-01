namespace Tests.Helpers;

public class TestDbContextFactory(DbContextOptions<ManufacturerManagerDbContext> options) : IDbContextFactory<ManufacturerManagerDbContext>
{
    private readonly DbContextOptions<ManufacturerManagerDbContext> _options = options;

    public ManufacturerManagerDbContext CreateDbContext()
    {
        return new ManufacturerManagerDbContext(_options);
    }
}
