using ManufacturerManagerBusinessLayer.Models.Ollama;

namespace ManufacturerManagerBusinessLayer.Interfaces;

public interface IModelManagementService
{
    Task<OllamaModel?> GetModelAsync(string modelName);

    Task DeleteModelAsync(string modelName);

    Task<List<OllamaModel>> GetAvailableModelsAsync();
}
