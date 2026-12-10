using ManufacturerManagerBusinessLayer.Helpers;

namespace ManufacturerManagerBusinessLayer.Services;

public class NaturalLanguageService(ILlmClient service) : INaturalLanguageService
{
    public Task<string> GetSqlStringFromNaturalQuery(string query, CancellationToken cancellationToken)
    {
        var prompt = $"{PromptHelper.Load(PromptEnum.SqlPrompt)}\n\n{query}";
        return service.GenerateAsync(prompt, cancellationToken);
    }
}
