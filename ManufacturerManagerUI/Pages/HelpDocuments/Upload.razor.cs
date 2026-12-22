using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Configuration.EnvironmentVariables;

namespace ManufacturerManagerUI.Pages.HelpDocuments;

public partial class Upload
{
    private HelpDocumentUploadDTO HelpDocumentUploadDTO = new();

    private List<CategoryDTO> CategoryDTOs = [];

    private string FileName = string.Empty;
    
    private string FileMessage = string.Empty;

    private IBrowserFile? UploadedFile = null;

    protected override async Task OnInitializedAsync()
    {
        CategoryDTOs = await Http.GetFromJsonAsync<List<CategoryDTO>>(CategoriesEndpoint) ?? [];
        CategoryDTOs.Insert(0, new CategoryDTO
        {
            CategoryId = 0,
            Name = "Please select",
        });
        HelpDocumentUploadDTO.DocumentCategory = "Please select";
    }

    private async Task CreateDocument()
    {
        if (UploadedFile is null)
        {
            FileMessage = "Please select a document.";
            return;
        }
        try
        {
            using var content = new MultipartFormDataContent();

            using var fileContent = new StreamContent(
                UploadedFile.OpenReadStream(
                    maxAllowedSize: 10 * 1024 * 1024));

            content.Add(
                new StringContent(HelpDocumentUploadDTO.DocumentCategory),
                "category");

            content.Add(
                fileContent,
                "file",
                UploadedFile.Name);

            using var response = await Http.PostAsync(
                HelpDocumentsEndpoint,
                content);

            response.EnsureSuccessStatusCode();

            Snackbar.Add($"Document {UploadedFile.Name} saved successfully.", Severity.Success);
            NavigationManager.NavigateTo("/helpdocuments/index");
        }
        catch
        {
            Snackbar.Add($"There was an error saving {UploadedFile.Name}. Please try again.", Severity.Error);
        }
        
    }

    private void UploadFile(IBrowserFile file)
    {
        FileMessage = string.Empty;
        UploadedFile = null;

        if (file is null)
            return;

        if (!file.Name.EndsWith(
            ".pdf",
            StringComparison.OrdinalIgnoreCase))
        {
            FileMessage = "Only PDF documents are allowed.";
            return;
        }

        if (!file.Name.Contains(
            HelpDocumentUploadDTO.DocumentCategory,
            StringComparison.OrdinalIgnoreCase))
        {
            FileMessage = "File name must contain the category.";
            return;
        }

        UploadedFile = file;

        HelpDocumentUploadDTO.DocumentName = file.Name;

        FileMessage = "File selected successfully.";
    }
}
