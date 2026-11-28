namespace OhMyPi.VisualStudio.Logic.Automation;

/// <summary>
/// Represents the location and content of a selected text range within a specific file path.
/// </summary>
internal sealed class SelectionInfo
{
    public string Path { get; set; } = "";

    public int StartLine { get; set; }

    public int StartColumn { get; set; }

    public int EndLine { get; set; }

    public int EndColumn { get; set; }

    public string Text { get; set; } = "";
}
