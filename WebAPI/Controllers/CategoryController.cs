namespace ManufacturerManagerBusinessLayer.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CategoryController(ICategoryHandler categoryHandler) : ControllerBase
{
    private readonly ICategoryHandler _categoryHandler = categoryHandler;

    [Authorize(Policy = Permissions.CanEdit)]
    [HttpGet]
    public async Task<ActionResult<List<CategoryDTO>>> GetCategories()
    {
        var categories = await _categoryHandler.GetCategoriesAsync();
        return Ok(categories);
    }

    [Authorize(Policy = Permissions.CanView)]
    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryDTO>> GetCategory(int id)
    {
        var result = await _categoryHandler.GetCategoryAsync(id);
        return result is CategoryDTO dto ? Ok(dto) : NotFound();
    }

    [Authorize(Policy = Permissions.CanAdmin)]
    [HttpPost]
    public async Task<ActionResult> CreateCategory(CategoryDTO categoryDTO)
    {
        return await _categoryHandler.CreateCategoryAsync(categoryDTO);
    }

    [Authorize(Policy = Permissions.CanAdmin)]
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateCategory(int id, CategoryDTO categoryDTO)
    {
        return await _categoryHandler.UpdateCategoryAsync(id, categoryDTO);
    }
}
