namespace ManufacturerManagerBusinessLayer.Interfaces;

public interface IAdhocQueryHandler
{
    Task<AdhocQueryResponseDTO> ExecuteQueryAsync(string sql, CancellationToken cancellationToken);
}
