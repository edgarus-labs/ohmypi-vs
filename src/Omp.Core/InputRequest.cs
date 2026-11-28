namespace Omp.Core;

/// <summary>
/// Represents a request for user input, specifying the prompt title, an optional placeholder, and whether the input should be treated as a secret.
/// </summary>
public sealed class InputRequest : InteractionRequest
{
    public string Title { get; set; } = "";

    public string? Placeholder { get; set; }

    /// <summary>Render masked; never echo or log the value.</summary>
    public bool Secret { get; set; }
}
