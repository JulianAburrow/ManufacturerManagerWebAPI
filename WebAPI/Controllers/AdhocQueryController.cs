using ManufacturerManagerBusinessLayer.Interfaces;
using ManufacturerManagerBusinessLayer.Services;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AdhocQueryController(IAdhocQueryHandler adhocQueryHandler, INaturalLanguageService naturalLanguageService) : Controller
{

    [Authorize(Policy = Permissions.CanView)]
    [HttpPost]
    public async Task<AdhocQueryResponseDTO> ExecuteQueryAsync(AdhocQueryRequestDTO request, CancellationToken cancellationToken)
    {
        var sql = await naturalLanguageService
            .GetSqlStringFromNaturalQuery(
                request.QueryText,
                cancellationToken);

        return await adhocQueryHandler
            .ExecuteQueryAsync(
                sql,
                cancellationToken);
    }

}
