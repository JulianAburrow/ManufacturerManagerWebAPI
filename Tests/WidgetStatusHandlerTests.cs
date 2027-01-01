
namespace Tests;

public class WidgetStatusHandlerTests
{
    private readonly IDbContextFactory<ManufacturerManagerDbContext> _factory;
    private readonly ManufacturerManagerDbContext _context;
    private readonly WidgetStatusHandler _handler;

    public WidgetStatusHandlerTests()
    {
        _factory = Shared.GetInMemoryDbContext();
        _context = _factory.CreateDbContext();
        _handler = new WidgetStatusHandler(_factory);
    }

    [Fact]
    public async Task GetWidgetStatuses_GetsAllWidgetStatuses()
    {
        await RemoveAllWidgetStatusesFromContext();

        var testWidgetStatus1 = "TestWidgetStatus1";
        var testWidgetStatus2 = "TestWidgetStatus2";

        _context.WidgetStatuses.AddRange(new List<WidgetStatusModel>
        {
            new() { StatusName = testWidgetStatus1 },
            new() { StatusName = testWidgetStatus2 },
        });
        await _context.SaveChangesAsync();
        var result = await _handler.GetWidgetStatusesAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal(testWidgetStatus1, result[0].StatusName);
        Assert.Equal(testWidgetStatus2, result[1].StatusName);
    }

    private async Task RemoveAllWidgetStatusesFromContext()
    {
        _context.WidgetStatuses.RemoveRange(_context.WidgetStatuses);
        await _context.SaveChangesAsync();
    }
}
