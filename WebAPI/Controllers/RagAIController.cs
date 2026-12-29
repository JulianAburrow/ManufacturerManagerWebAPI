namespace ManufacturerManagerBusinessLayer.Controllers;

[Route("api/[Controller]")]
[ApiController]
[Authorize]
public class RagAIController(IRagAIService ragAiService) : ControllerBase
{
    private readonly IRagAIService _ragAiService = ragAiService;

    [Authorize(Policy = Permissions.CanView)]
    [HttpGet("{category}/{question}/{model}")]
    public async Task<ActionResult<string>> GetRagAiAnswer(string category, string question, string model, CancellationToken cancellationToken)
    {
        if (category is null || question is null)
        {
            return NotFound();
        }

        return await _ragAiService.GetAnswerAsync(category, question, cancellationToken, model);
    }
}
