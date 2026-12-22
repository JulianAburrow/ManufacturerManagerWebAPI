using Microsoft.AspNetCore.Components.Forms;

namespace WebAPI.Interfaces;

public interface IHelpDocumentHandler
{
    Task<List<HelpDocumentModel>> GetHelpDocumentModelsAsync();

    Task AddDocumentAsync(string category, IFormFile file);

    Task DeleteDocumentAsync(string category, string documentName);

    Task<Stream?> GetDocumentAsync(string category, string filename);

    Task<List<string>> GetMatchingFiles(string category);
}
