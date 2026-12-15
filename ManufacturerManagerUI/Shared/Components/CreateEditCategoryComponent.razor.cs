namespace ManufacturerManagerUI.Shared.Components;

public partial class CreateEditCategoryComponent
{
    [Parameter]
    public CategoryDTO CategoryDTO { get; set; } = new();
}
