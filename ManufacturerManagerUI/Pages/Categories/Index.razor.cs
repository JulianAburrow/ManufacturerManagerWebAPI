namespace ManufacturerManagerUI.Pages.Categories;

public partial class Index
{
    List<CategoryDTO> CategoryDTOs = null!;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            CategoryDTOs = await Http.GetFromJsonAsync<List<CategoryDTO>>(CategoriesEndpoint) ?? [];
            Snackbar.Add($"{CategoryDTOs.Count} item(s) found.", CategoryDTOs.Count > 0 ? Severity.Info : Severity.Warning);
            MainLayout.SetHeaderValue("Categories");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error fetching categories: " + ex.Message);
            Console.WriteLine("StackTrace: " + ex.StackTrace);
        }
    }
}
