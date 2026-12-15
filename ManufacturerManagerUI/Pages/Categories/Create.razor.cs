namespace ManufacturerManagerUI.Pages.Categories;

public partial class Create
{
    protected override void OnInitialized()
    {
        CategoryDTO = new();
        MainLayout.SetHeaderValue("Create Category");
        MainLayout.SetBreadCrumbs(
        [
            GetHomeBreadcrumbItem(),
            GetCategoryHomeBreadcrumbItem(),
            GetCustomBreadcrumbItem(CreateTextForBreadcrumb)
        ]);
    }

    private async Task CreateCategory()
    {
        var response = await Http.PostAsJsonAsync(CategoriesEndpoint, CategoryDTO);

        if (response.StatusCode.Equals(HttpStatusCode.Conflict))
        {
            CategoryExists = true;
            return;
        }

        if (response.IsSuccessStatusCode)
        {
            Snackbar.Add($"Category {CategoryDTO.Name} successfully created.", Severity.Success);
            NavigationManager.NavigateTo("categories/index");
        }
        else
        {
            Snackbar.Add($" An error occurred creating Category {CategoryDTO.Name}. Please try again.", Severity.Error);
            var strResponse = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Json Response: \n " + strResponse);
        }
    }
}
