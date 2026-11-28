namespace Omp.Core;

/// <summary>
/// Represents the data structure for displaying an ask option, including its label, description, and preview content.
/// </summary>
public sealed class AskOptionView
{
    public string Label { get; set; } = "";

    public string? Description { get; set; }

    public string? Preview { get; set; }
}
