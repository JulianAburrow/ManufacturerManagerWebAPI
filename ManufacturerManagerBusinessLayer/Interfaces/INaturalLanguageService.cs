namespace ManufacturerManagerBusinessLayer.Interfaces;

public interface INaturalLanguageService
{
    Task<string> GetSqlStringFromNaturalQuery(string query, CancellationToken cancellationToken);
}
