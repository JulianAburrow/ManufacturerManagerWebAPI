namespace ManufacturerManagerUI.Pages.Categories;

public partial class Edit
{
    protected override async Task OnInitializedAsync()
    {
        try
        {
            CategoryDTO = await Http.GetFromJsonAsync<CategoryDTO>($"{CategoriesEndpoint}/{CategoryId}") ?? new();
            MainLayout.SetHeaderValue("Edit Category");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error fetching category: " + ex.Message);
            Console.WriteLine("StackTrace: " + ex.StackTrace);
        }
    }

    protected override void OnInitialized()
    {
        MainLayout.SetBreadCrumbs(
        [
            GetHomeBreadcrumbItem(),
            GetCategoryHomeBreadcrumbItem(),
            GetCustomBreadcrumbItem("Edit"),
        ]);
    }

    private async Task UpdateCategory()
    {
        var response = await Http.PutAsJsonAsync($"{CategoriesEndpoint}/{CategoryId}", CategoryDTO);

        if (response.StatusCode.Equals(HttpStatusCode.Conflict))
        {
            CategoryExists = true;
            return;
        }

        if (response.IsSuccessStatusCode)
        {
            Snackbar.Add($"Category {CategoryDTO.Name} successfully updated.", Severity.Success);
            NavigationManager.NavigateTo("/categories/index");
        }
        else
        {
            var strResponse = await response.Content.ReadAsStringAsync();
            Snackbar.Add($"An error occurred updating Category {CategoryDTO.Name}. Please try again. The error message is {strResponse}.", Severity.Error);
        }
    }
}
