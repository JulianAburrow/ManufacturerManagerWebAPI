using System.Text;
using UglyToad.PdfPig;

namespace ManufacturerManagerBusinessLayer.Handlers;

public class HelpDocumentHandler(IWebHostEnvironment env, ICategoryHandler categoryHandler) : IHelpDocumentHandler
{
    public async Task AddDocumentAsync(string category, IFormFile file)
    {
        try
        {
            var directoryPath = Path.Combine(env.ContentRootPath, "Documents", category);

            Directory.CreateDirectory(directoryPath);

            var filePath = Path.Combine(env.ContentRootPath, "Documents", category, file.FileName);

            using var stream = file.OpenReadStream();
            using var fileStream = new FileStream(filePath, FileMode.Create);

            await stream.CopyToAsync(fileStream);
        }
        catch
        {
            // log any error later
        }
    }

    public async Task DeleteDocumentAsync(string category, string documentName)
    {
        try
        {
            var filePath = Path.Combine(env.ContentRootPath, "Documents", category, $"{documentName}");
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
        catch
        {
            // log any erorrs later
        }
    }

    public Task<Stream?> GetDocumentAsync(string category, string filename)
    {
        var directoryPath = Path.Combine(
            env.ContentRootPath,
            "Documents",
            category);

        var filePath = Path.Combine(
            directoryPath,
            filename);

        if (!File.Exists(filePath))
        {
            return Task.FromResult<Stream?>(null);
        }

        Stream stream = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read);

        return Task.FromResult<Stream?>(stream);
    }

    public async Task<List<HelpDocumentModel>> GetHelpDocumentModelsAsync()
    {
        var helpDocumentModels = new List<HelpDocumentModel>();

        var categories = await categoryHandler.GetCategoriesAsync();

        foreach (var category in categories)
        {
            var folderPath = Path.Combine("Documents", category.Name);
            foreach (var name in GetHelpDocumentNamesFromFolder(folderPath))
            {
                helpDocumentModels.Add(new HelpDocumentModel
                {
                    DocumentCategory = category.Name,
                    DocumentName = GetFileNameWithoutExtension(name),
                });
            }
        }
        return helpDocumentModels.OrderBy(m => m.DocumentCategory).ThenBy(m => m.DocumentName).ToList();
    }

    private static List<string> GetHelpDocumentNamesFromFolder(string folderPath)
    {
        var helpDocumentNames = new List<string>();
        if (Directory.Exists(folderPath))
        {
            var helpDocumentNamesInFolder = Directory.GetFiles(folderPath)
                .Select(Path.GetFileName)
                .Where(name => name is not null)
                .ToList();
            foreach (var helpDocumentName in helpDocumentNamesInFolder)
            {
                helpDocumentNames.Add(helpDocumentName!);
            }
        }
        return helpDocumentNames;
    }

    private static string GetFileNameWithoutExtension(string fileName)
    {
        return fileName.Substring(0, fileName.LastIndexOf("."));
    }

    public async Task<List<string>> GetMatchingFiles(string category)
    {
        string folderPath = Path.Combine("Documents", category);
        var fileNames = Directory.GetFiles(folderPath)
                            .Where(f => Path.GetFileName(f)
                            .Contains(category, StringComparison.OrdinalIgnoreCase))
                            .ToList();
        return fileNames;
    }

    public string ExtractTextFromPdf(string filePath)
    {
        using var pdf = PdfDocument.Open(filePath);
        var text = new StringBuilder();
        foreach (var page in pdf.GetPages())
        {
            text.AppendLine(page.Text);
        }
        return text.ToString();
    }
}
