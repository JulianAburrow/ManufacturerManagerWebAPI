namespace ManufacturerManagerUI.Pages.HelpDocuments;

public partial class Delete
{
    [Parameter] public string DocumentName { get; set; } = string.Empty;

    [Parameter] public string DocumentCategory { get; set; } = string.Empty;

    protected override void OnInitialized()
    {
        MainLayout.SetHeaderValue("Delete Document");
        MainLayout.SetBreadCrumbs(
        [
            GetHomeBreadcrumbItem(),
            GetHelpDocumentHomeBreadcrumbItem(),
            GetCustomBreadcrumbItem(DeleteTextForBreadcrumb)
        ]);
    }

    private async Task DeleteDocument()
    {
        try
        {
            var filename = DocumentName.EndsWith(
                ".pdf",
                StringComparison.OrdinalIgnoreCase)
                ? DocumentName
                : $"{DocumentName}.pdf";

            var url =
                $"{HelpDocumentsEndpoint}/{Uri.EscapeDataString(DocumentCategory)}/{Uri.EscapeDataString(filename)}";

            using var response = await Http.DeleteAsync(url);

            response.EnsureSuccessStatusCode();

            NavigationManager.NavigateTo("/helpdocuments/index");

            // Create snackbar
        }
        catch (Exception ex)
        {
            // Create snackbar and log error
        }
    }
}
