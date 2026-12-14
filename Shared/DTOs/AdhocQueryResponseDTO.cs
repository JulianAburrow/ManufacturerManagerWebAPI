namespace Shared.DTOs;

public class AdhocQueryResponseDTO
{
    public bool Successful { get; set; } = true;

    public string? Message { get; set; }

    public List<string> Columns { get; set; } = [];

    public List<List<object?>> Rows { get; set; } = [];
}