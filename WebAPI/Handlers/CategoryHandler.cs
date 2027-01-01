namespace ManufacturerManagerBusinessLayer.Handlers;

public class CategoryHandler(IDbContextFactory<ManufacturerManagerDbContext> contextFactory) : ICategoryHandler
{
    public async Task<ActionResult> CreateCategoryAsync(CategoryDTO categoryDTO)
    {
        await using var context = await contextFactory.CreateDbContextAsync();

        if (await context.Categories.AnyAsync(c => c.Name == categoryDTO.Name))
        {
            return new ConflictObjectResult("A category with the same name already exists.");
        }

        var category = new CategoryModel
        {
            Name = categoryDTO.Name,
        };

        try
        {
            context.Categories.Add(category);
            await context.SaveChangesAsync();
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
        await using var context = await contextFactory.CreateDbContextAsync();

        var categories = await context.Categories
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
        await using var context = await contextFactory.CreateDbContextAsync();

        var category = await context.Categories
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
        await using var context = await contextFactory.CreateDbContextAsync();

        var categoryToUpdate = await context.Categories
            .FirstOrDefaultAsync(c => c.CategoryId == id);

        if (categoryToUpdate is null)
        {
            return new NotFoundObjectResult($"No category with this id could be found.");
        }

        categoryToUpdate.Name = categoryDTO.Name;

        if (await context.Categories.AnyAsync(c => c.Name == categoryToUpdate.Name && c.CategoryId != id))
        {
            return new ConflictObjectResult("A category with this name already exists.");
        }

        try
        {
            await context.SaveChangesAsync();
            return new NoContentResult();
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"An error occurred while updating the Category: {ex.Message}.");
        }
    }
}
