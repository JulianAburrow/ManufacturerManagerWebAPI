namespace Tests;

public class CategoryControllerTests
{
    private readonly Mock<ICategoryHandler> _mockCategoryHandler;
    private readonly CategoryController _categoryController;

    private const string Category1 = "Category1";
    private const string Category2 = "Category2";
    private const string Category3 = "Category3";

    public CategoryControllerTests()
    {
        _mockCategoryHandler = new Mock<ICategoryHandler>();
        _categoryController = new CategoryController(_mockCategoryHandler.Object);
    }

    [Fact]
    public async Task GetCategories_ReturnsOk_WithListOfCategories()
    {
        var mockCategories = new List<CategoryDTO> { new() { Name = Category1 } };
        _mockCategoryHandler.Setup(h => h.GetCategoriesAsync())
            .ReturnsAsync(mockCategories);

        var result = await _categoryController.GetCategories();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnValue = Assert.IsType<List<CategoryDTO>>(okResult.Value);

        Assert.Single(returnValue);
    }

    [Fact]
    public async Task GetCategory_ReturnsOk_WithCategory()
    {
        var mockcategory = new CategoryDTO { CategoryId = 1, Name = Category1 };
        _mockCategoryHandler.Setup(handler => handler.GetCategoryAsync(1))
            .ReturnsAsync(mockcategory);

        var result = await _categoryController.GetCategory(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnValue = Assert.IsType<CategoryDTO>(okResult.Value);

        Assert.Equal(1, returnValue.CategoryId);
        Assert.Equal(Category1, returnValue.Name);
    }

    [Fact]
    public async Task GetCategory_ReturnsNotFound_WhenCategoryNotFound()
    {
        _mockCategoryHandler.Setup(handler => handler.GetCategoryAsync(1))
            .ReturnsAsync((CategoryDTO?)null);
        var result = await _categoryController.GetCategory(1);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task CreateCategory_ReturnsCreatedResult_WhenCreateSuccessful()
    {
        var newCategory = new CategoryDTO { Name = Category2 };
        _mockCategoryHandler.Setup(handler => handler.CreateCategoryAsync(newCategory))
            .ReturnsAsync(new CreatedResult("/api/categories/1", newCategory));

        var result = await _categoryController.CreateCategory(newCategory);

        Assert.IsType<CreatedResult>(result);
    }

    [Fact]
    public async Task UpdateCategory_ReturnsOk_WhenUpdateSuccessful()
    {
        var updatedCategory = new CategoryDTO { Name = Category3 };
        _mockCategoryHandler.Setup(handler => handler.UpdateCategoryAsync(1, updatedCategory))
            .ReturnsAsync(new OkResult());

        var result = await _categoryController.UpdateCategory(1, updatedCategory);

        Assert.IsType<OkResult>(result);
    }
}
