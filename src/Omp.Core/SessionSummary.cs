namespace Omp.Core;

/// <summary>
/// Represents the data structure containing summary information for a session, including its file system path, metadata, and size.
/// </summary>
public sealed class SessionSummary
{
    public string Path { get; set; } = "";

    public string? Id { get; set; }

    public string? Title { get; set; }

    public string? FirstMessage { get; set; }

    public string? Cwd { get; set; }

    /// <summary>Unix milliseconds.</summary>
    public long Modified { get; set; }

    public long Size { get; set; }
}
