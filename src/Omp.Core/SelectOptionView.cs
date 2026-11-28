namespace Omp.Core;

/// <summary>
/// Represents the data structure for a selectable option, containing a display label and an optional description.
/// </summary>
public sealed class SelectOptionView
{
    public string Label { get; set; } = "";

    public string? Description { get; set; }
}
