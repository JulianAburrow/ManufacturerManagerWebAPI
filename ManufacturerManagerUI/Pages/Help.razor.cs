using ManufacturerManagerBusinessLayer.Models.Ollama;
using ManufacturerManagerUI.Models;

namespace ManufacturerManagerUI.Pages;

public partial class Help
{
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
    }

    protected async Task OnSearchClicked()
    {
        Response = string.Empty;
        IsThinking = true;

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

        }
        catch
        { }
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
}
