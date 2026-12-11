using System.Text.Json.Serialization;

namespace ManufacturerManagerBusinessLayer.Models.Ollama;

public class OllamaResponse
{
    [JsonPropertyName("response")]
    public string? Response { get; set; }

    [JsonPropertyName("done")]
    public bool Done { get; set; }

}
