using Microsoft.Data.SqlClient;

namespace WebAPI.Handlers;

public class AdhocQueryHandler(IConfiguration configuration) : IAdhocQueryHandler
{
    public async Task<AdhocQueryResponseDTO> ExecuteQueryAsync(string sql, CancellationToken cancellationToken)
    {
        var connectionString = configuration.GetConnectionString("McpSqlUser")
            ?? throw new InvalidOperationException(
                "Connection string 'McpSqlUser' not found.");

        var result = new AdhocQueryResponseDTO();

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        // Capture column names
        for (int i = 0; i < reader.FieldCount; i++)
        {
            result.Columns.Add(reader.GetName(i));
        }

        // Capture rows
        while (await reader.ReadAsync(cancellationToken))
        {
            var row = new List<object?>();

            for (int i = 0; i < reader.FieldCount; i++)
            {
                row.Add(
                    await reader.IsDBNullAsync(i)
                        ? null
                        : reader.GetValue(i));
            }

            result.Rows.Add(row);
        }

        return result;
    }
}
