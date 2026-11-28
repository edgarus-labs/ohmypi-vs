namespace Omp.Core;

/// <summary>
/// Represents a request to prompt the user for confirmation, containing a title and an optional descriptive message.
/// </summary>
public sealed class ConfirmRequest : InteractionRequest
{
    public string Title { get; set; } = "";

    public string? Message { get; set; }
}
