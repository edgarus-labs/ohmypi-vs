namespace Omp.Core;

/// <summary>
/// Represents a single advisory note emitted by an OMP advisor.
/// </summary>
public sealed class AdvisorNote
{
    public string Text { get; set; } = "";

    public string? Severity { get; set; }

    public string? Advisor { get; set; }

    public int? Turn { get; set; }

    public int? TurnsAgo { get; set; }
}
