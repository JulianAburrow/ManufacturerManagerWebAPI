using ManufacturerManagerBusinessLayer.Models.Ollama;
using ManufacturerManagerUI.Models;
using Microsoft.JSInterop;

namespace ManufacturerManagerUI.Pages;

public partial class Help
{
    [Inject] public IJSRuntime JS { get; set; } = default!;

    private List<CategoryDTO> HelpCategories { get; set; } = null!;

    private List<OllamaModel> AvailableModels = [];

    protected ChatSearchModel ChatSearchModel = new();

    protected string Response = string.Empty;

    private bool IsThinking = false;

    protected List<string> MatchingFiles = [];

    private bool IsError = false;

    private string ErrorMessage = string.Empty;

    private CancellationTokenSource?  _cts;

    protected override async Task OnInitializedAsync()
    {
        HelpCategories = await Http.GetFromJsonAsync<List<CategoryDTO>>(CategoriesEndpoint) ?? [];
        HelpCategories.Insert(0, new CategoryDTO
        {
            CategoryId = 0,
            Name = "Please select",
        });
        AvailableModels = await Http.GetFromJsonAsync<List<OllamaModel>>(ModelsEndpoint) ?? [];
        ChatSearchModel.SearchCategory = "Please select";
    }

    protected async Task OnSearchClicked()
    {
        Response = string.Empty;
        IsThinking = true;
        MatchingFiles.Clear();

        _cts?.Cancel();
        _cts = new CancellationTokenSource();

        if (ChatSearchModel.SearchCategory == "Please select" ||
            string.IsNullOrWhiteSpace(ChatSearchModel.SearchQuestion))
        {
            Response = "❌ Please select a category and enter a question.";
            IsThinking = false;
            return;
        }

        try
        {
            var filesReturned = await Http.GetFromJsonAsync<List<string>>($"{HelpDocumentsEndpoint}/{ChatSearchModel.SearchCategory}") ?? [];
            
            if (filesReturned.Count == 0)
            {
                Response = $"📂 No documents found for category '{ChatSearchModel.SearchCategory}'.";
                return;
            }

            foreach (var fileReturned in filesReturned)
            {
                MatchingFiles.Add(fileReturned.Substring(fileReturned.LastIndexOf("\\") + 1));
            }

            StateHasChanged();

            var url =
                $"{RagAIEndpoint}/" +
                $"{Uri.EscapeDataString(ChatSearchModel.SearchCategory)}/" +
                $"{Uri.EscapeDataString(ChatSearchModel.SearchQuestion)}/" +
                $"{Uri.EscapeDataString(ChatSearchModel.SearchModel)}";

            using var response = await Http.GetAsync(url, _cts.Token);

            response.EnsureSuccessStatusCode();

            Response = await response.Content.ReadAsStringAsync(_cts.Token);
        }
        catch (OperationCanceledException ex)
        {
            Response = "Operation cancelled";
        }
        catch (Exception ex)
        {
            Response = $"❌ An error occurred: it may be the case that you do not have Ollama and / or {ChatSearchModel.SearchModel}.";
        }
        finally
        {
            IsThinking = false;
        }
    }

    private string GetTooltip(long sizeBytes)
    {
        double sizeGB = sizeBytes / (1024.0 * 1024.0 * 1024.0);

        if (sizeGB < 2)
            return "Fast";
        if (sizeGB < 5)
            return "Balanced";
        if (sizeGB < 10)
            return "Detailed";

        return "Very detailed";
    }

    protected void OnCancelClicked()
    {
        _cts?.Cancel();
        IsThinking = false;
        MatchingFiles = [];
    }

    private async Task OpenDocument(string category, string name)
    {
        try
        {
            var filename = name.EndsWith("pdf", StringComparison.OrdinalIgnoreCase)
                ? name
                : $"{name}.pdf";

            var url = $"{HelpDocumentsEndpoint}/{Uri.EscapeDataString(category)}/{Uri.EscapeDataString(filename)}";

            using var response = await Http.GetAsync(url);

            response.EnsureSuccessStatusCode();

            var bytes = await response.Content.ReadAsByteArrayAsync();

            using var stream = new MemoryStream(bytes);

            using var streamReference = new DotNetStreamReference(stream);

            await JS.InvokeVoidAsync("openPdfDocument", streamReference);
        }
        catch (Exception ex)
        {
            // Warn user and log exception later
        }
    }
}
