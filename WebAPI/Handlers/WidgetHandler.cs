

namespace ManufacturerManagerBusinessLayer.Handlers;

public class WidgetHandler(IDbContextFactory<ManufacturerManagerDbContext> contextFactory) : IWidgetHandler
{
    public async Task<ActionResult> CreateWidgetAsync(WidgetDTO widgetDTO)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        if (await context.Widgets.AnyAsync(w => w.Name == widgetDTO.Name))
        {
            return new ConflictObjectResult("A widget with the same name already exists.");
        }

        var widget = new WidgetModel
        {
            Name = widgetDTO.Name,
            ManufacturerId = widgetDTO.ManufacturerId,
            ColourId = widgetDTO.ColourId,
            ColourJustificationId = widgetDTO.ColourJustificationId,
            StatusId = widgetDTO.StatusId,
            CostPrice = widgetDTO.CostPrice,
            RetailPrice = widgetDTO.RetailPrice,
            StockLevel = widgetDTO.StockLevel,
        };

        try
        {
            context.Widgets.Add(widget);
            await context.SaveChangesAsync();
            widgetDTO.WidgetId = widget.WidgetId;
            return new CreatedResult($"/api/widgets/{widget.WidgetId}", widgetDTO);
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"An error occurred while creating the Widget: {ex.Message}");
        }
    }

    public async Task<WidgetDTO?> GetWidgetAsync(int id)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var widget = await context.Widgets
            .Include(w => w.Manufacturer)
            .Include(w => w.Colour)
            .Include(w => w.ColourJustification)
            .Include(w => w.Status)
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.WidgetId == id);
        if (widget == null)
        {
            return null;
        }
        var widgetDTO = new WidgetDTO
        {
            WidgetId = widget.WidgetId,
            Name = widget.Name,
            ManufacturerId = widget.ManufacturerId,
            ManufacturerName = widget.Manufacturer.Name,
            ColourId = widget.Colour?.ColourId,
            ColourName = widget.Colour?.Name ?? "None",
            ColourJustificationId = widget.ColourJustification?.ColourJustificationId,
            ColourJustificationText = widget.ColourJustification?.Justification ?? "None",
            StatusId = widget.StatusId,
            StatusName = widget.Status.StatusName,
            CostPrice = widget.CostPrice,
            RetailPrice = widget.RetailPrice,
            StockLevel = widget.StockLevel,
        };
        return widgetDTO;
    }

    public async Task<List<WidgetDTO>> GetWidgetsAsync()
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var widgets = await context.Widgets
            .Include(w => w.Manufacturer)
            .Include(w => w.Status)
            .OrderBy(w => w.Name)
            .AsNoTracking()
            .ToListAsync();

        var widgetDTOs = new List<WidgetDTO>();

        foreach (var widget in widgets)
        {
            widgetDTOs.Add(new WidgetDTO
            {
                WidgetId = widget.WidgetId,
                Name = widget.Name,
                ManufacturerName = widget.Manufacturer.Name,
                StatusId = widget.StatusId,
                StatusName = widget.Status.StatusName,
            });
        }

        return widgetDTOs;
    }

    public async Task<List<WidgetDTO>> GetWidgetsForColourAsync(int colourId)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var widgets = await context.Widgets
            .Include(w => w.Colour)
            .AsNoTracking()
            .Where(w => w.ColourId == colourId)
            .OrderBy(w => w.Name)
            .ToListAsync();
        var widgetDTOs = new List<WidgetDTO>();
        foreach (var widget in widgets)
        {
            widgetDTOs.Add(new WidgetDTO
            {
                WidgetId = widget.WidgetId,
                Name = widget.Name,
            });
        }
        return widgetDTOs;
    }

    public async Task<List<WidgetDTO>> GetWidgetsForColourJustificationAsync(int colourJustificationId)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var widgets = await context.Widgets
            .Include(w => w.Colour)
            .AsNoTracking()
            .Where(w => w.ColourJustificationId == colourJustificationId)
            .OrderBy(w => w.Name)
            .ToListAsync();
        var widgetDTOs = new List<WidgetDTO>();
        foreach (var widget in widgets)
        {
            widgetDTOs.Add(new WidgetDTO
            {
                WidgetId = widget.WidgetId,
                Name = widget.Name,
            });
        }
        return widgetDTOs;
    }

    public async Task<List<WidgetDTO>> GetWidgetsForManufacturerAsync(int manufacturerId)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var widgets = await context.Widgets
            .Include(w => w.Manufacturer)
            .AsNoTracking()
            .Where(w => w.ManufacturerId == manufacturerId)
            .OrderBy(w => w.Name)
            .ToListAsync();
        var widgetDTOs = new List<WidgetDTO>();
        foreach (var widget in widgets)
        {
            widgetDTOs.Add(new WidgetDTO
            {
                WidgetId = widget.WidgetId,
                Name = widget.Name,
            });
        }

        return widgetDTOs;
    }

    public async Task<ActionResult> UpdateWidgetAsync(int id, WidgetDTO widgetDTO)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var widgetToUpdate = await context.Widgets
            .FirstOrDefaultAsync(w => w.WidgetId == id);

        if (widgetToUpdate is null)
        {
            return new NotFoundObjectResult("No Widget with this id could be found");
        }

        widgetToUpdate.Name = widgetDTO.Name;
        widgetToUpdate.ManufacturerId = widgetDTO.ManufacturerId;
        widgetToUpdate.ColourId = widgetDTO.ColourId;
        widgetToUpdate.ColourJustificationId = widgetDTO.ColourJustificationId;
        widgetToUpdate.StatusId = widgetDTO.StatusId;
        widgetToUpdate.CostPrice = widgetDTO.CostPrice;
        widgetToUpdate.RetailPrice = widgetDTO.RetailPrice;
        widgetToUpdate.StockLevel = widgetDTO.StockLevel;

        if (await context.Widgets.AnyAsync(w => w.Name == widgetToUpdate.Name && w.WidgetId != id))
        {
            return new ConflictObjectResult("A widget with this name already exists.");
        }

        try
        {
            await context.SaveChangesAsync();
            return new NoContentResult();
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"An error occurred while updating the Widget: {ex.Message}");
        }
    }
}
