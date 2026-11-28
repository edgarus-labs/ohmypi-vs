namespace OhMyPi.VisualStudio.Logic.Automation;

/// <summary>
/// Represents the current debugging state, including the operational mode, source location, and any associated exception details.
/// </summary>
internal sealed class DebugState
{
    /// <summary>design, run or break.</summary>
    public string Mode { get; set; } = "design";

    public string? Location { get; set; }

    public string? Exception { get; set; }
}
