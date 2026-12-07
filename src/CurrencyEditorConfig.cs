using System.Text.Json.Serialization;

namespace SPTCurrencyEditor;

public class CurrencyEditorConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    /// <summary>Apply <see cref="Mode" /> and <see cref="Amount" /> to profiles every time the server starts</summary>
    [JsonPropertyName("applyOnServerStart")]
    public bool ApplyOnServerStart { get; set; } = true;

    /// <summary>"set" replaces the balance, "add" adds to it (a negative amount subtracts)</summary>
    [JsonPropertyName("mode")]
    public string Mode { get; set; } = "set";

    [JsonPropertyName("amount")]
    public long Amount { get; set; } = 100000;

    /// <summary>Profile ids to edit on startup, empty means every profile</summary>
    [JsonPropertyName("profileIds")]
    public List<string> ProfileIds { get; set; } = [];

    [JsonPropertyName("chatCommandEnabled")]
    public bool ChatCommandEnabled { get; set; } = true;
}
