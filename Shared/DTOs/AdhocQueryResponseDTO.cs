namespace Shared.DTOs;

public class AdhocQueryResponseDTO
{
    public string? Message { get; set; }

    public List<string> Columns { get; set; } = [];

    public List<List<object?>> Rows { get; set; } = [];
}