
namespace ManufacturerManagerBusinessLayer.Handlers;

public class ColourJustificationHandler(IDbContextFactory<ManufacturerManagerDbContext> contextFactory) : IColourJustificationHandler
{
    public async Task<ActionResult> CreateColourJustificationAsync(ColourJustificationDTO colourJustificationDTO)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        if (await context.ColourJustifications.AnyAsync(c => c.Justification == colourJustificationDTO.Justification))
        {
            return new ConflictObjectResult("A colour justification with this justification already exists.");
        }

        var colourJustification = new ColourJustificationModel
        {
            Justification = colourJustificationDTO.Justification,
        };

        try
        {
            context.ColourJustifications.Add(colourJustification);
            await context.SaveChangesAsync();
            colourJustificationDTO.ColourJustificationId = colourJustification.ColourJustificationId;
            return new CreatedResult($"/api/colourjustifications/{colourJustification.ColourJustificationId}", colourJustificationDTO);
        }
        catch(Exception ex)
        {
            return new BadRequestObjectResult($"An error occurred while creating the colour justification: {ex.Message}");
        }
    }

    public async Task<ColourJustificationDTO?> GetColourJustificationAsync(int id)
    {
        await using var context = await contextFactory.CreateDbContextAsync();

        var colourJustification = await context.ColourJustifications
            .Include(c => c.Widgets)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ColourJustificationId == id);

        if (colourJustification is null)
        {
            return null;
        }

        var colourJustificationDTO = new ColourJustificationDTO
        {
            ColourJustificationId = colourJustification.ColourJustificationId,
            Justification = colourJustification.Justification,
            WidgetCount = colourJustification.Widgets.Count,
        };

        return colourJustificationDTO;
    }

    public async Task<List<ColourJustificationDTO>> GetColourJustificationsAsync()
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var colourJustifications = await context.ColourJustifications
            .Include(c => c.Widgets)
            .OrderBy(c => c.Justification)
            .AsNoTracking()
            .ToListAsync();

        var colourJustificationDTOs = new List<ColourJustificationDTO>();
        
        foreach (var colourJustification in colourJustifications)
        {
            colourJustificationDTOs.Add(new ColourJustificationDTO
            {
                ColourJustificationId = colourJustification.ColourJustificationId,
                Justification = colourJustification.Justification,
                WidgetCount = colourJustification.Widgets.Count,
            });
        }

        return colourJustificationDTOs;
    }

    public async Task<ActionResult> UpdateColourJustificationAsync(int id, ColourJustificationDTO colourJustificationDTO)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var colourJustificationToUpdate = await context.ColourJustifications
            .FirstOrDefaultAsync(c => c.ColourJustificationId == id);

        if (colourJustificationToUpdate is null)
        {
            return new NotFoundObjectResult("No colour justification with this id could be found.");
        }

        colourJustificationToUpdate.Justification = colourJustificationDTO.Justification;

        if (await context.ColourJustifications.AnyAsync(c => c.ColourJustificationId != id && c.Justification == colourJustificationDTO.Justification))
        {
            return new ConflictObjectResult("A colour justification with this justification already exists.");
        }

        try
        {
            await context.SaveChangesAsync();
            return new NoContentResult();
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"An error occurred while updating the colour justification: {ex.Message}");
        }
    }
}
