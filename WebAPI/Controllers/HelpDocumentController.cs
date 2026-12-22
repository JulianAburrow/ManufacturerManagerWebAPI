using Microsoft.AspNetCore.Components.Forms;

namespace WebAPI.Controllers;

[Route("api/[Controller]")]
[ApiController]
[Authorize]
public class HelpDocumentController(IHelpDocumentHandler helpDocumentHandler) : ControllerBase
{
    private readonly IHelpDocumentHandler _helpDocumentHandler = helpDocumentHandler;

    [Authorize(Policy = Permissions.CanAdmin)]
    [HttpGet]
    public async Task<List<HelpDocumentDisplayDTO>> GetAsync()
    {
        var helpDocumentModels = await _helpDocumentHandler.GetHelpDocumentModelsAsync();

        return helpDocumentModels
            .Select(x => new HelpDocumentDisplayDTO
            {
                DocumentCategory = x.DocumentCategory,
                DocumentName = x.DocumentName
            })
            .ToList();
    }


    [Authorize(Policy = Permissions.CanAdmin)]
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> AddAsync(
        [FromForm] string category,
        [FromForm] IFormFile file)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("No document was supplied.");
        }

        await _helpDocumentHandler.AddDocumentAsync(category, file);

        return Ok();
    }

    [Authorize(Policy = Permissions.CanAdmin)]
    [HttpDelete("{category}/{documentName}")]
    public async Task<IActionResult> DeleteAsync(string category, string documentName)
    {
        await _helpDocumentHandler.DeleteDocumentAsync(category, documentName);

        return Ok();
    }

    [Authorize(Policy = Permissions.CanView)]
    [HttpGet("{category}/{filename}")]
    public async Task<IActionResult> GetDocumentAsync(string category, string filename)
    {
        var stream = await _helpDocumentHandler
            .GetDocumentAsync(category, filename);

        if (stream is null)
        {
            return NotFound();
        }

        return File(
            stream,
            "application/pdf");
    }

    [Authorize(Policy = Permissions.CanView)]
    [HttpGet("{category}")]
    public async Task<ActionResult<List<string>>> GetMatchingHelpFiles(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            return BadRequest("A document category is required.");
        }

        var files = await helpDocumentHandler.GetMatchingFiles(category);

        return Ok(files);
    }
}
