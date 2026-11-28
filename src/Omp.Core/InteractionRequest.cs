namespace Omp.Core;

/// <summary>
/// Represents a base request for an interaction, encapsulating a unique identifier and an optional timeout duration.
/// </summary>
public abstract class InteractionRequest
{
    public string Id { get; set; } = "";

    public int? TimeoutMs { get; set; }
}
