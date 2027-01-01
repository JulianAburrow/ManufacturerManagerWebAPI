
namespace ManufacturerManagerBusinessLayer.Handlers;

public class ManufacturerStatusHandler(IDbContextFactory<ManufacturerManagerDbContext> contextFactory) : IManufacturerStatusHandler
{
    public async Task<List<ManufacturerStatusDTO>> GetManufacturerStatusesAsync()
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var manufacturerStatuses = await context.ManufacturerStatuses
            .OrderBy(s => s.StatusName)
            .AsNoTracking()
            .ToListAsync();

        var manufacturerStatusDTOs = new List<ManufacturerStatusDTO>();

        foreach (var manufacturerStatus in manufacturerStatuses)
        {
            manufacturerStatusDTOs.Add(new ManufacturerStatusDTO
            {
                StatusId = manufacturerStatus.StatusId,
                StatusName = manufacturerStatus.StatusName,
            });
        }

        return manufacturerStatusDTOs;
    }
}
