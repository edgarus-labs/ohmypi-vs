namespace Omp.Core;

/// <summary>
/// Represents the current state and diagnostic details of a network connection, including the process identifier and protocol version.
/// </summary>
public sealed class ConnectionStatus
{
    public ConnectionState State { get; set; }

    public string? Detail { get; set; }

    public int? Pid { get; set; }

    public int? ProtocolVersion { get; set; }
}
