namespace ManufacturerManagerBusinessLayer.Interfaces;

public interface ICategoryHandler
{
    Task<List<CategoryDTO>> GetCategoriesAsync();

    Task<CategoryDTO?> GetCategoryAsync(int id);

    Task<ActionResult> CreateCategoryAsync(CategoryDTO categoryDTO);

    Task<ActionResult> UpdateCategoryAsync(int id, CategoryDTO categoryDTO);
}
