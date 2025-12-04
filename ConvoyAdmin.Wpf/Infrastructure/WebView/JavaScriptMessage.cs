using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ConvoyAdmin.Wpf.Infrastructure.WebView;

/// <summary>
/// DTO for messages received from JavaScript
/// </summary>
public class JavaScriptMessage
{
    [JsonPropertyName("event")]
    public string Event { get; set; } = string.Empty;

    [JsonPropertyName("data")]
    public Dictionary<string, object>? Data { get; set; }
}
