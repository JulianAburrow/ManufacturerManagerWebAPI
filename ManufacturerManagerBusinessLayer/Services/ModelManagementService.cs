using ManufacturerManagerBusinessLayer.Models.Ollama;
using System.Diagnostics;

namespace ManufacturerManagerBusinessLayer.Services;

public class ModelManagementService : IModelManagementService
{
    private static string ApiAddress = "http://localhost:11434/api";

    public async Task DeleteModelAsync(string modelName)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "ollama",
            Arguments = $"rm {modelName}",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(psi)
            ?? throw new InvalidOperationException("Failed to start ollama process.");

        await process.WaitForExitAsync();

        if (process.ExitCode != 0)
        {
            var error = await process.StandardError.ReadToEndAsync();
            throw new InvalidOperationException($"Failed to delete model: {error}");
        }
    }

    public async Task<List<OllamaModel>> GetAvailableModelsAsync()
    {
        var apiClient = new HttpClient();
        var response = await apiClient.GetFromJsonAsync<OllamaTags>($"{ApiAddress}/tags");
        return (response?.Models ?? [])
            .OrderBy(m => m.Size)
            .ThenBy(m => m.Name)
            .ToList();
    }

    public Task<OllamaModel?> GetModelAsync(string modelName)
    {
        throw new NotImplementedException();
    }
}
