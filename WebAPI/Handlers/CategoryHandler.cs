namespace ManufacturerManagerBusinessLayer.Handlers;

public class CategoryHandler(ManufacturerManagerDbContext context) : ICategoryHandler
{
    private readonly ManufacturerManagerDbContext _context = context;

    public async Task<ActionResult> CreateCategoryAsync(CategoryDTO categoryDTO)
    {
        if (_context.Categories.Any(c => c.Name == categoryDTO.Name))
        {
            return new ConflictObjectResult("A category with the same name already exists.");
        }

        var category = new CategoryModel
        {
            Name = categoryDTO.Name,
        };

        try
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            categoryDTO.CategoryId = category.CategoryId;
            return new CreatedResult($"/api/categories/{category.CategoryId}", categoryDTO);
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"An error occurred while creating the category: {ex.Message}.");
        }
    }

    public async Task<List<CategoryDTO>> GetCategoriesAsync()
    {
        var categories = await _context.Categories
            .OrderBy(c => c.Name)
            .AsNoTracking()
            .ToListAsync();

        var categoryDTOs = new List<CategoryDTO>();

        foreach (var category in categories)
        {
            categoryDTOs.Add(new CategoryDTO
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
            });
        }
        
        return categoryDTOs;
    }

    public async Task<CategoryDTO?> GetCategoryAsync(int id)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CategoryId == id);

        if (category is null)
        {
            return null;
        }

        var categoryDTO = new CategoryDTO
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
        };

        return categoryDTO;
    }

    public async Task<ActionResult> UpdateCategoryAsync(int id, CategoryDTO categoryDTO)
    {
        var categegoryToUpdate = await _context.Categories
            .FirstOrDefaultAsync(c => c.CategoryId == id);

        if (categegoryToUpdate is null)
        {
            return new NotFoundObjectResult($"No category with this id could be found.");
        }

        categegoryToUpdate.Name = categoryDTO.Name;

        if (_context.Categories.Any(c => c.Name == categegoryToUpdate.Name && c.CategoryId != id))
        {
            return new ConflictObjectResult("A category with this name already exists.");
        }

        try
        {
            await _context.SaveChangesAsync();
            return new NoContentResult();
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"An error occurred while updating the Category: {ex.Message}.");
        }
    }
}
