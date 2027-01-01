namespace ManufacturerManagerBusinessLayer.Handlers;

public class ManufacturerHandler(IDbContextFactory<ManufacturerManagerDbContext> contextFactory) : IManufacturerHandler
{
    public async Task<ActionResult> CreateManufacturerAsync(ManufacturerDTO manufacturerDTO)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        if (await context.Manufacturers.AnyAsync(m => m.Name == manufacturerDTO.Name))
        {
            return new ConflictObjectResult("A manufacturer with the same name already exists.");
        }

        var manufacturer = new ManufacturerModel
        {
            Name = manufacturerDTO.Name,
            StatusId = manufacturerDTO.StatusId,
        };

        try
        {
            context.Manufacturers.Add(manufacturer);
            await context.SaveChangesAsync();
            manufacturerDTO.ManufacturerId = manufacturer.ManufacturerId;
            return new CreatedResult($"/api/manufacturers/{manufacturer.ManufacturerId}", manufacturerDTO);
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"An error occurred while creating the Manufacturer: {ex.Message}");
        }
    }

    public async Task<ManufacturerDTO?> GetManufacturerAsync(int id)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var manufacturer = await context.Manufacturers
            .Include(m => m.Widgets)
            .Include(m => m.Status)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.ManufacturerId == id);

        if (manufacturer is null)
        {
            return null;
        }

        var manufacturerDTO = new ManufacturerDTO
        {
            ManufacturerId = manufacturer.ManufacturerId,
            Name = manufacturer.Name,
            StatusId = manufacturer.StatusId,
            StatusName = manufacturer.Status.StatusName,
            WidgetCount = manufacturer.Widgets.Count,
        };

        return manufacturerDTO;
    }

    public async Task<List<ManufacturerDTO>> GetManufacturersAsync()
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var manufacturers = await context.Manufacturers
            .Include(m => m.Widgets)
            .Include(m => m.Status)
            .OrderBy(m => m.Name)
            .AsNoTracking()
            .ToListAsync();

        var manufacturerDTOs = new List<ManufacturerDTO>();

        foreach (var manufacturer in manufacturers)
        {
            manufacturerDTOs.Add(new ManufacturerDTO
            {
                ManufacturerId = manufacturer.ManufacturerId,
                Name = manufacturer.Name,
                StatusId = manufacturer.StatusId,
                StatusName = manufacturer.Status.StatusName,
                WidgetCount = manufacturer.Widgets.Count,
            });
        }

        return manufacturerDTOs;
    }

    public async Task<ActionResult> UpdateManufacturerAsync(int id, ManufacturerDTO manufacturerDTO)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var manufacturerToUpdate = await context.Manufacturers
            .FindAsync(id);

        if (manufacturerToUpdate is null)
        {
            return new NotFoundObjectResult("No Manufacturer with this id could be found");
        }

        manufacturerToUpdate.Name = manufacturerDTO.Name;
        manufacturerToUpdate.StatusId = manufacturerDTO.StatusId;

        if (await context.Manufacturers.AnyAsync(m => m.Name == manufacturerDTO.Name && m.ManufacturerId != id))
        {
            return new ConflictObjectResult("A manufacturer with the same name already exists.");
        }

        if (manufacturerToUpdate.StatusId == (int) StatusesEnum.Inactive)
        {
            var widgets = await context.Widgets
                .Where(w => w.ManufacturerId == manufacturerToUpdate.ManufacturerId)
                .ToListAsync();
            foreach (var widget in widgets)
            {
                widget.StatusId = (int) StatusesEnum.Inactive;
            }
        }

        try
        {
            await context.SaveChangesAsync();
            return new NoContentResult();
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"An error occurred while updating the Manufacturer: {ex.Message}");
        }
    }
}
