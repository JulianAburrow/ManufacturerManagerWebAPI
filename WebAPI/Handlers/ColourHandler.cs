namespace ManufacturerManagerBusinessLayer.Handlers;

public class ColourHandler(IDbContextFactory<ManufacturerManagerDbContext> factory) : IColourHandler
{
    private readonly IDbContextFactory<ManufacturerManagerDbContext> _factory = factory;

    public async Task<ActionResult> CreateColourAsync(ColourDTO colourDTO)
    {
        await using var context = await _factory.CreateDbContextAsync();
        if (await context.Colours.AnyAsync(c => c.Name == colourDTO.Name))
        {
            return new ConflictObjectResult("A colour with the same name already exists.");
        }

        var colour = new ColourModel
        {
            Name = colourDTO.Name,
        };

        try
        {
            context.Colours.Add(colour);
            await context.SaveChangesAsync();
            colourDTO.ColourId = colour.ColourId;
            return new CreatedResult($"/api/colours/{colour.ColourId}", colourDTO);
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"An error occurred while creating the colour: {ex.Message}.");
        }
    }

    public async Task<ColourDTO?> GetColourAsync(int id)
    {
        await using var context = await _factory.CreateDbContextAsync();
        var colour = await context.Colours
            .Include(c => c.Widgets)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ColourId == id);

        if (colour is null)
        {
            return null;
        }

        var colourDTO = new ColourDTO
        {
            ColourId = colour.ColourId,
            Name = colour.Name,
            WidgetCount = colour.Widgets.Count,
        };

        return colourDTO;
    }

    public async Task<List<ColourDTO>> GetColoursAsync()
    {
        await using var context = await _factory.CreateDbContextAsync();
        var colours = await context.Colours
            .Include(c => c.Widgets)
            .OrderBy(c => c.Name)
            .AsNoTracking()
            .ToListAsync();

        var colourDTOs = new List<ColourDTO>();

        foreach (var colour in colours)
        {
            colourDTOs.Add(new ColourDTO
            {
                ColourId = colour.ColourId,
                Name = colour.Name,
                WidgetCount = colour.Widgets.Count,
            });
        }

        return colourDTOs;
    }

    public async Task<ActionResult> UpdateColourAsync(int id, ColourDTO colourDTO)
    {
        await using var context = await _factory.CreateDbContextAsync();
        var colourToUpdate = await context.Colours
            .FirstOrDefaultAsync(c => c.ColourId == id);

        if (colourToUpdate is null)
        {
            return new NotFoundObjectResult("No Colour with this id could be found.");
        }

        colourToUpdate.Name = colourDTO.Name;

        if (await context.Colours.AnyAsync(c => c.Name == colourToUpdate.Name && c.ColourId != id))
        {
            return new ConflictObjectResult("A colour with this name already exists");
        }

        try
        {
            await context.SaveChangesAsync();
            return new NoContentResult();
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"An error occurred while updating the Colour: {ex.Message}.");
        }
    }
}
