namespace ManufacturerManagerUI.Shared.BasePageClasses;

public class CategoryBasePageClass : BasePageClass
{
    [Parameter]
    public int CategoryId { get; set; }

    protected CategoryDTO CategoryDTO = null!;

    protected bool CategoryExists;

    protected BreadcrumbItem GetCategoryHomeBreadcrumbItem(bool isDisabled = false)
    {
        return new("Categories", "/categories/index", isDisabled);
    }
}
