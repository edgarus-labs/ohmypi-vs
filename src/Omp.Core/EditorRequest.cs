namespace Omp.Core;

/// <summary>
/// Represents a request to open an editor interaction, specifying the window title and optional prefilled content.
/// </summary>
public sealed class EditorRequest : InteractionRequest
{
    public string Title { get; set; } = "";

    public string? Prefill { get; set; }
}
