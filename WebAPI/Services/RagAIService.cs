using ManufacturerManagerBusinessLayer.Helpers;
using System.Text;

namespace WebAPI.Services;

public class RagAIService(ILlmClient aiService, IHelpDocumentHandler helpDocumentHandler) : IRagAIService
{
    private readonly IHelpDocumentHandler _helpDocumentHandler = helpDocumentHandler;
    private readonly ILlmClient _aiService = aiService;

    public string BuildPrompt(string document, string question)
    {
        var builder = new StringBuilder();

        builder.AppendLine(PromptHelper.Load(PromptEnum.RagAiPrompt));
        builder.AppendLine();

        builder.AppendLine("=== DOCUMENT START ===");
        builder.AppendLine(document.Trim());
        builder.AppendLine("=== DOCUMENT END ===");
        builder.AppendLine();
        builder.AppendLine("=== QUESTION ===");
        builder.AppendLine(question.Trim());

        return builder.ToString();
    }

    public async Task<string> GetAnswerAsync(
        string category,
        string question,
        CancellationToken cancellationToken,
        string? model)
    {
        var files = await _helpDocumentHandler.GetMatchingFiles(category);

        if (files.Count == 0)
            return string.Empty;

        var combinedText = new StringBuilder();
        foreach (var file in files)
        {
            combinedText.AppendLine(_helpDocumentHandler.ExtractTextFromPdf(file));
        }

        string prompt = BuildPrompt($"{category} {combinedText}", question);
        return await _aiService.GenerateAsync(prompt, cancellationToken, model);
    }
}
