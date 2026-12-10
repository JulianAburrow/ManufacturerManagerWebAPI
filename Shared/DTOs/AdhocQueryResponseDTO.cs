namespace Shared.DTOs;

public class AdhocQueryResponseDTO
{
    public List<string> Columns { get; set; } = [];

    public List<List<object?>> Rows { get; set; } = [];
}