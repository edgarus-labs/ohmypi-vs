namespace OhMyPi.VisualStudio.Logic.Automation;

/// <summary>
/// Represents a local variable within a code block, encapsulating its name, type, and assigned value.
/// </summary>
internal sealed class LocalVariable
{
    public string Name { get; set; } = "";

    public string? Type { get; set; }

    public string? Value { get; set; }
}
