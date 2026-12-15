namespace Tests;

public class CategoryHandlerTests
{
    private readonly CategoryHandler _handler;
    private readonly ManufacturerManagerDbContext _context;

    private const string Category1 = "Category1";
    private const string Category2 = "Category2";
    private const string Category3 = "Category3";
    private const string Category4 = "Category4";

    public CategoryHandlerTests()
    {
        _context = Shared.GetInMemoryDbContext();
        _handler = new CategoryHandler(_context);
    }

    [Fact]
    public async Task GetCategories_GetsAllCategories()
    {
        await RemoveAllCategoriesFromContext();

        _context.Categories.AddRange(new List<CategoryModel>
        {
            new() { Name = Category1 },
            new() { Name = Category2 },
            new() { Name = Category3 },
            new() { Name = Category4 },
        });
        await _context.SaveChangesAsync();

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
        _context.Categories.Add(category);

        await _context.SaveChangesAsync();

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
    public async Task CreateCategory_ReturnsCreatedresult_WhenCategoryDoesNotAlreadyExist()
    {
        await RemoveAllCategoriesFromContext();

        var categoryDTO = new CategoryDTO
        {
            Name = Category1
        };

        var result = await _handler.CreateCategoryAsync(categoryDTO);

        var createdResult = Assert.IsType<CreatedResult>(result);

        var createdCategory = await _context.Categories
            .FirstOrDefaultAsync(c => c.Name == Category1);

        Assert.NotNull(createdCategory);
        Assert.Equal(Category1, createdCategory.Name);
    }

    [Fact]
    public async Task CreateCategory_ReturnsConflict_WhenCategoryAlreadyExists()
    {
        await RemoveAllCategoriesFromContext();

        _context.Categories.Add(new CategoryModel { Name = Category1 });
        await _context.SaveChangesAsync();

        var newCategory = new CategoryDTO { Name = Category1 };

        var result = await _handler.CreateCategoryAsync(newCategory);

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task UpdateCategory_ReturnsNoContent_WhenCategoryDoesNotAslreadyExist()
    {
        await RemoveAllCategoriesFromContext();

        _context.Categories.Add(new CategoryModel { Name = Category1 });
        await _context.SaveChangesAsync();

        var createdCategory = await _context.Categories
            .FirstOrDefaultAsync(c => c.Name == Category1);
        Assert.NotNull(createdCategory);

        var result = await _handler.UpdateCategoryAsync(createdCategory.CategoryId, new CategoryDTO { Name = Category2 });
        
        Assert.IsType<NoContentResult>(result);

        var updated = await _context.Categories.FindAsync(createdCategory.CategoryId);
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

        _context.Categories.AddRange(new List<CategoryModel>
        {
            new() { Name = Category1 },
            new() { Name = Category2 },
        });

        await _context.SaveChangesAsync();

        var createdCategory = await _context.Categories
            .FirstOrDefaultAsync(c => c.Name == Category1);
        Assert.NotNull(createdCategory);

        var result = await _handler.UpdateCategoryAsync(createdCategory.CategoryId, new CategoryDTO { Name = Category2 });

        Assert.IsType<ConflictObjectResult>(result);
    }

    private async Task RemoveAllCategoriesFromContext()
    {
        _context.Categories.RemoveRange(_context.Categories);
        await _context.SaveChangesAsync();
    }
}
