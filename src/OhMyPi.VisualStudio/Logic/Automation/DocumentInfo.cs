namespace OhMyPi.VisualStudio.Logic.Automation;

/// <summary>
/// Represents the metadata and state information for a document, including its file path and current modification status.
/// </summary>
internal sealed class DocumentInfo
{
    public string Path { get; set; } = "";

    public bool IsDirty { get; set; }

    public bool IsActive { get; set; }

    public bool IsReadOnly { get; set; }
}
