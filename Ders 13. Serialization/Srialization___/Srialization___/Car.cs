using System.Text.Json;
using System.Text.Json.Serialization;

namespace Srialization___;

[Serializable]
public class Car
{
    //[JsonIgnore]
    [JsonPropertyName("il")]
    public int Year { get; set; }
    public string? Vendor { get; set; }
    public string? Make { get; set; }


    public override string ToString()
        => $"{Vendor} - {Make} - {Year}";
}
