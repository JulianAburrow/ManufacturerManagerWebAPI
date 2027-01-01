
namespace ManufacturerManagerBusinessLayer.Handlers;

public class WidgetStatusHandler(IDbContextFactory<ManufacturerManagerDbContext> contextFactory) : IWidgetStatusHandler
{
    public async Task<List<WidgetStatusDTO>> GetWidgetStatusesAsync()
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var widgetStatuses = await context.WidgetStatuses
            .OrderBy(s => s.StatusName)
            .AsNoTracking()
            .ToListAsync();

        var widgetStatusDTOs = new List<WidgetStatusDTO>();

        foreach (var widgetStatus in widgetStatuses)
        {
            widgetStatusDTOs.Add(new WidgetStatusDTO
            {
                StatusId = widgetStatus.StatusId,
                StatusName = widgetStatus.StatusName,
            });
        }

        return widgetStatusDTOs;
    }
}
