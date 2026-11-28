using Newtonsoft.Json.Linq;
using System;

namespace Omp.Core.Protocol;

/// <summary>
/// Represents the outcome of a frame reassembly operation, containing either the resulting JSON object or the exception encountered during the process.
/// </summary>
internal readonly struct ReassemblyResult
{
    public ReassemblyResult(JObject? frame, Exception? error)
    {
        Frame = frame;
        Error = error;
    }

    /// <summary>A complete logical frame ready for dispatch.</summary>
    public JObject? Frame { get; }

    /// <summary>The chunk (or the sequence it belonged to) was rejected.</summary>
    public Exception? Error { get; }
}
