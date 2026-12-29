namespace WebAPI.Interfaces;

public interface IRagAIService
{
    Task<string> GetAnswerAsync(
        string category,
        string question,
        CancellationToken cancellationToken,
        string? model);
}
