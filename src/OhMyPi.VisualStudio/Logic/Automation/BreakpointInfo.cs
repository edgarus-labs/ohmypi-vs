namespace OhMyPi.VisualStudio.Logic.Automation;

/// <summary>
/// Represents the configuration details of a debug breakpoint, including its source file path, line number, optional condition, and enabled state.
/// </summary>
internal sealed class BreakpointInfo
{
    public string Path { get; set; } = "";

    public int Line { get; set; }

    public string? Condition { get; set; }

    public bool Enabled { get; set; }
}
