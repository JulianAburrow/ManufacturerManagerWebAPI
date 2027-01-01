namespace Tests;

public class CategoryHandlerTests
{
    private readonly IDbContextFactory<ManufacturerManagerDbContext> _factory;
    private readonly ICategoryHandler _handler;

    private const string Category1 = "Category1";
    private const string Category2 = "Category2";
    private const string Category3 = "Category3";
    private const string Category4 = "Category4";

    public CategoryHandlerTests()
    {
        _factory = Shared.GetInMemoryDbContext();
        _handler = new CategoryHandler(_factory);
    }

    [Fact]
    public async Task GetCategories_GetsAllCategories()
    {
        await RemoveAllCategoriesFromContext();

        await using (var context = await _factory.CreateDbContextAsync())
        {
            context.Categories.AddRange(new List<CategoryModel>
            {
                new() { Name = Category1 },
                new() { Name = Category2 },
                new() { Name = Category3 },
                new() { Name = Category4 },
            });
            await context.SaveChangesAsync();
        }

        var result = await _handler.GetCategoriesAsync();

        Assert.Equal(4, result.Count);

        Assert.Equal("Category1", result[0].Name);
        Assert.Equal("Category2", result[1].Name);
        Assert.Equal("Category3", result[2].Name);
        Assert.Equal("Category4", result[3].Name);
    }

    [Fact]
    public async Task GetCategory_GetsCorrectCategory()
    {
        await RemoveAllCategoriesFromContext();

        var category = new CategoryModel { Name = Category1 };

        await using (var context = await _factory.CreateDbContextAsync())
        {
            context.Categories.Add(category);

            await context.SaveChangesAsync();
        }

        var result = await _handler.GetCategoryAsync(category.CategoryId);

        Assert.NotNull(result);
        Assert.Equal(Category1, result.Name);
        Assert.Equal(category.CategoryId, result.CategoryId);
    }

    [Fact]
    public async Task GetCategory_ReturnsNull_WhenCategoryDoesNotExist()
    {
        var result = await _handler.GetCategoryAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateCategory_ReturnsCreatedResult_WhenCategoryDoesNotAlreadyExist()
    {
        await RemoveAllCategoriesFromContext();

        var categoryDTO = new CategoryDTO
        {
            Name = Category1
        };

        await using var context = await _factory.CreateDbContextAsync();

        var result = await _handler.CreateCategoryAsync(categoryDTO);

        var createdResult = Assert.IsType<CreatedResult>(result);

        var createdCategory = await context.Categories
            .FirstOrDefaultAsync(c => c.Name == Category1);

        Assert.NotNull(createdCategory);
        Assert.Equal(Category1, createdCategory.Name);
    }

    [Fact]
    public async Task CreateCategory_ReturnsConflict_WhenCategoryAlreadyExists()
    {
        await RemoveAllCategoriesFromContext();

        await using var context = await _factory.CreateDbContextAsync();

        context.Categories.Add(new CategoryModel { Name = Category1 });
        await context.SaveChangesAsync();

        var newCategory = new CategoryDTO { Name = Category1 };

        var result = await _handler.CreateCategoryAsync(newCategory);

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task UpdateCategory_ReturnsNoContent_WhenCategoryDoesNotAslreadyExist()
    {
        await RemoveAllCategoriesFromContext();

        await using var context = await _factory.CreateDbContextAsync();

        context.Categories.Add(new CategoryModel { Name = Category1 });
        await context.SaveChangesAsync();

        var createdCategory = await context.Categories
            .FirstOrDefaultAsync(c => c.Name == Category1);
        Assert.NotNull(createdCategory);

        var result = await _handler.UpdateCategoryAsync(createdCategory.CategoryId, new CategoryDTO { Name = Category2 });

        Assert.IsType<NoContentResult>(result);

        await using var verificationContext = await _factory.CreateDbContextAsync();
        var updated = await verificationContext.Categories.FindAsync(createdCategory.CategoryId);
        Assert.NotNull(updated);
        Assert.Equal(Category2, updated.Name);
    }

    [Fact]
    public async Task UpdateCategory_ReturnsNotFound_WhenCategoryDoesNotExist()
    {
        var result = await _handler.UpdateCategoryAsync(999, new CategoryDTO { Name = Category1 });
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task UpdateCategory_ReturnsConflict_WhenCategoryExists()
    {
        await RemoveAllCategoriesFromContext();

        await using var context = await _factory.CreateDbContextAsync();

        context.Categories.AddRange(new List<CategoryModel>
        {
            new() { Name = Category1 },
            new() { Name = Category2 },
        });

        await context.SaveChangesAsync();

        var createdCategory = await context.Categories
            .FirstOrDefaultAsync(c => c.Name == Category1);
        Assert.NotNull(createdCategory);

        var result = await _handler.UpdateCategoryAsync(createdCategory.CategoryId, new CategoryDTO { Name = Category2 });

        Assert.IsType<ConflictObjectResult>(result);
    }

    private async Task RemoveAllCategoriesFromContext()
    {
        await using var context = await _factory.CreateDbContextAsync();
        context.Categories.RemoveRange(context.Categories);
        await context.SaveChangesAsync();
    }
}
