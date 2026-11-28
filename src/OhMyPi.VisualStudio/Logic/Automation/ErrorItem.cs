namespace OhMyPi.VisualStudio.Logic.Automation;

/// <summary>
/// Represents a detailed error entry containing severity, diagnostic codes, descriptive messages, and source location information.
/// </summary>
internal sealed class ErrorItem
{
    /// <summary>error, warning or message.</summary>
    public string Severity { get; set; } = "error";

    public string? Code { get; set; }

    public string Message { get; set; } = "";

    public string? Path { get; set; }

    public int Line { get; set; }

    public int Column { get; set; }

    public string? Project { get; set; }
}
