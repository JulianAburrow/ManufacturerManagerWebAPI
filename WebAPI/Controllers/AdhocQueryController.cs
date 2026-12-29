using ManufacturerManagerBusinessLayer.Interfaces;

namespace ManufacturerManagerBusinessLayer.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AdhocQueryController(IAdhocQueryHandler adhocQueryHandler, INaturalLanguageService naturalLanguageService) : Controller
{

    [Authorize(Policy = Permissions.CanView)]
    [HttpPost]
    public async Task<AdhocQueryResponseDTO> ExecuteQueryAsync(
    AdhocQueryRequestDTO request,
    CancellationToken cancellationToken)
    {
        var sql = await naturalLanguageService
            .GetSqlStringFromNaturalQuery(
                request.QueryText,
                cancellationToken);

        if (sql.StartsWith("CANCELLATION:",
            StringComparison.OrdinalIgnoreCase))
        {
            return new AdhocQueryResponseDTO
            {
                Successful = false,
                Message = sql
            };
        }

        if (sql.StartsWith("REFUSAL:",
            StringComparison.OrdinalIgnoreCase))
        {
            return new AdhocQueryResponseDTO
            {
                Successful = false,
                Message = sql
            };
        }

        return await adhocQueryHandler
            .ExecuteQueryAsync(
                sql,
                cancellationToken);
    }
}
