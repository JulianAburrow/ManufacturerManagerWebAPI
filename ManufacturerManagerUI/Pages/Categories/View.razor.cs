namespace ManufacturerManagerUI.Pages.Categories;

public partial class View
{
    protected override async Task OnInitializedAsync()
    {
        try
        {
            CategoryDTO = await Http.GetFromJsonAsync<CategoryDTO>($"{CategoriesEndpoint}/{CategoryId}") ?? new();
            MainLayout.SetHeaderValue("View Category");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error fetching category: " + ex.Message);
            Console.WriteLine("StackTrace: " + ex.StackTrace);
        }
    }
}
