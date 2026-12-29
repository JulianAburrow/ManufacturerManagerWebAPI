namespace ManufacturerManagerBusinessLayer.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class WidgetController(IWidgetHandler widgetHandler) : ControllerBase
{
    private readonly IWidgetHandler _widgetHandler = widgetHandler;

    [Authorize(Policy = Permissions.CanView)]
    [HttpGet]
    public async Task<ActionResult<List<WidgetDTO>>> GetWidgets()
    {
        var widgets = await _widgetHandler.GetWidgetsAsync();
        return Ok(widgets);
    }

    [Authorize(Policy = Permissions.CanView)]
    [HttpGet("{id}")]
    public async Task<ActionResult<WidgetDTO>> GetWidget(int id)
    {
        var result = await _widgetHandler.GetWidgetAsync(id);
        return result is WidgetDTO dto ? Ok(dto) : NotFound();
    }

    [Authorize(Policy = Permissions.CanEdit)]
    [HttpPost]
    public async Task<ActionResult> CreateWidget(WidgetDTO widgetDTO)
    {
        return await _widgetHandler.CreateWidgetAsync(widgetDTO);
    }

    [Authorize(Policy = Permissions.CanEdit)]
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateWidget(int id, WidgetDTO widgetDTO)
    {
        return await _widgetHandler.UpdateWidgetAsync(id, widgetDTO);
    }
}
