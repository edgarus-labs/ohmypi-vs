namespace Omp.Core;

/// <summary>
/// Represents a read-only view of resource usage metrics, including data transfer, cache operations, and associated costs.
/// </summary>
public sealed class UsageView
{
    public long Input { get; set; }

    public long Output { get; set; }

    public long CacheRead { get; set; }

    public long CacheWrite { get; set; }

    public double? CostUsd { get; set; }
}
