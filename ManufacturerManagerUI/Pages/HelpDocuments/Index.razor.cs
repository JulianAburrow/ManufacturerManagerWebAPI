using Microsoft.JSInterop;

namespace ManufacturerManagerUI.Pages.HelpDocuments;

public partial class Index
{
    [Inject] public IJSRuntime JS { get; set; } = default!;

    private List<HelpDocumentDisplayDTO>? HelpDocumentDTOs { get; set; }

    protected override async Task OnInitializedAsync()
    {
        try
        {
            HelpDocumentDTOs = await Http.GetFromJsonAsync<List<HelpDocumentDisplayDTO>>(HelpDocumentsEndpoint) ?? [];
            Snackbar.Add($"{HelpDocumentDTOs.Count} item(s) found.", HelpDocumentDTOs.Count > 0 ? Severity.Info : Severity.Warning);
            MainLayout.SetHeaderValue("Help Documents");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error fetching help documents: " + ex.Message);
            Console.WriteLine("StackTrace: " + ex.StackTrace);
        }
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        MainLayout.SetBreadCrumbs(
        [
            GetHomeBreadcrumbItem(),
            GetCustomBreadcrumbItem("Help Documents")
        ]);
    }

    private async Task OpenDocument(string category, string name)
    {
        try
        {
            var filename = name.EndsWith(
                ".pdf",
                StringComparison.OrdinalIgnoreCase)
                ? name
                : $"{name}.pdf";

            var url =
                $"{HelpDocumentsEndpoint}/{Uri.EscapeDataString(category)}/{Uri.EscapeDataString(filename)}";

            using var response = await Http.GetAsync(url);

            response.EnsureSuccessStatusCode();

            var bytes = await response.Content.ReadAsByteArrayAsync();

            await using var stream = new MemoryStream(bytes);

            using var streamReference = new DotNetStreamReference(stream);

            await JS.InvokeVoidAsync(
                "openPdfDocument",
                streamReference);
        }
        catch (Exception ex)
        {
            // Warn user and log exception later
        }
    }
}
