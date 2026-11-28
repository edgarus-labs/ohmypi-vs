namespace OhMyPi.VisualStudio.Logic.Automation;

/// <summary>
/// Represents the metadata and file system location details for a specific project.
/// </summary>
internal sealed class ProjectInfo
{
    public string Name { get; set; } = "";

    public string? Path { get; set; }

    public string? Kind { get; set; }
}
