namespace ManufacturerManagerBusinessLayer.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ColourController(IColourHandler colourHandler, IWidgetHandler widgetHandler) : ControllerBase
{
    private readonly IColourHandler _colourHandler = colourHandler;
    private readonly IWidgetHandler _widgetHandler = widgetHandler;

    [Authorize(Policy = Permissions.CanEdit)]
    [HttpGet]
    public async Task<ActionResult<List<ColourDTO>>> GetColours()
    {
        var colours = await _colourHandler.GetColoursAsync();
        return Ok(colours);
    }

    [Authorize(Policy = Permissions.CanView)]
    [HttpGet("{id}")]
    public async Task<ActionResult<ColourDTO>> GetColour(int id)
    {
        var result = await _colourHandler.GetColourAsync(id);
        return result is ColourDTO dto ? Ok(dto) : NotFound();
    }

    [Authorize(Policy = Permissions.CanAdmin)]
    [HttpPost]
    public async Task<ActionResult> CreateColour(ColourDTO colourDTO)
    {
        return await _colourHandler.CreateColourAsync(colourDTO);
    }

    [Authorize(Policy = Permissions.CanAdmin)]
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateColour(int id, ColourDTO colourDTO)
    {
        return await _colourHandler.UpdateColourAsync(id, colourDTO);
    }

    [Authorize(Policy = Permissions.CanAdmin)]
    [HttpGet("{id}/widgets")]
    public async Task<ActionResult<List<WidgetDTO>>> GetWidgetsForColour(int id)
    {
        var widgets = await _widgetHandler.GetWidgetsForColourAsync(id);
        return Ok(widgets);
    }
}
