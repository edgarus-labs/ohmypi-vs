namespace Omp.Core;

/// <summary>
/// Represents the configuration options for starting a session, specifying whether to initiate a new session or resume from a designated session file.
/// </summary>
public sealed class StartOptions
{
    public string? ResumeSessionFile { get; set; }

    public bool NewSession { get; set; }
}
