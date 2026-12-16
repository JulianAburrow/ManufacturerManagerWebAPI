using ManufacturerManagerBusinessLayer.Interfaces;
using ManufacturerManagerBusinessLayer.Models.Ollama;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ModelController(IModelManagementService modelManagementService) : ControllerBase
{
    private readonly IModelManagementService _modelManagementService = modelManagementService;

    [Authorize(Policy = Permissions.CanView)]
    [HttpGet]
    public async Task<ActionResult<List<OllamaModel>>> GetAvailableModels()
    {
        var models = await _modelManagementService.GetAvailableModelsAsync();
        return Ok(models);
    }
}
