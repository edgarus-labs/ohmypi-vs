namespace Omp.Core;

/// <summary>
/// Represents the data structure containing token consumption metrics and context window utilization details.
/// </summary>
public sealed class ContextUsageView
{
    public long Tokens { get; set; }

    public long ContextWindow { get; set; }

    public double Percent { get; set; }
}
