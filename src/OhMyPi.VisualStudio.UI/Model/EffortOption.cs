namespace OhMyPi.VisualStudio.UI.Model;

/// <summary>
/// Represents a selectable effort option containing a display label and its corresponding value.
/// </summary>
internal sealed class EffortOption
{
    public EffortOption(string value, string label)
    {
        Value = value;
        Label = label;
    }

    public string Value { get; }

    public string Label { get; }
}
