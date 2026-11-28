namespace Omp.Core.Changes;

/// <summary>
/// Represents a tracked modification to a specific path, including its change status and the count of added and removed elements.
/// </summary>
public sealed class TrackedChange
{
    /// <summary>Absolute filesystem path.</summary>
    public string Path { get; set; } = "";

    public ChangeStatus Status { get; set; }

    public int Added { get; set; }

    public int Removed { get; set; }
}
