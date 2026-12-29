using Microsoft.Data.SqlClient;

namespace ManufacturerManagerBusinessLayer.Handlers;

public class AdhocQueryHandler(IConfiguration configuration) : IAdhocQueryHandler
{
    public async Task<AdhocQueryResponseDTO> ExecuteQueryAsync(
        string sql,
        CancellationToken cancellationToken)
    {
        try
        {
            var connectionString = configuration.GetConnectionString("McpSqlUser")
                ?? throw new InvalidOperationException(
                    "Connection string 'McpSqlUser' not found.");

            if (sql.StartsWith("CANCELLATION:",
                    StringComparison.OrdinalIgnoreCase))
            {
                return new AdhocQueryResponseDTO
                {
                    Successful = false,
                    Message = sql
                };
            }

            if (!sql.TrimStart()
                    .StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
            {
                return new AdhocQueryResponseDTO
                {
                    Successful = false,
                    Message = "REFUSAL: Only SELECT statements are allowed."
                };
            }

            var result = new AdhocQueryResponseDTO();

            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(sql, connection);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            for (int i = 0; i < reader.FieldCount; i++)
            {
                result.Columns.Add(reader.GetName(i));
            }

            while (await reader.ReadAsync(cancellationToken))
            {
                var row = new List<object?>();

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row.Add(
                        await reader.IsDBNullAsync(i, cancellationToken)
                            ? null
                            : reader.GetValue(i));
                }

                result.Rows.Add(row);
            }

            return result;
        }
        catch (OperationCanceledException)
        {
            return new AdhocQueryResponseDTO
            {
                Successful = false,
                Message = "CANCELLATION: Query cancelled by user."
            };
        }
        catch (SqlException ex)
        {
            return new AdhocQueryResponseDTO
            {
                Successful = false,
                Message = $"REFUSAL: SQL execution failed. {ex.Message}"
            };
        }
        catch (Exception ex)
        {
            return new AdhocQueryResponseDTO
            {
                Successful = false,
                Message = $"REFUSAL: {ex.Message}"
            };
        }
    }
}
