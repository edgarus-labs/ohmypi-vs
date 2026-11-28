using System;
using System.Collections.Generic;

namespace Omp.Core;

/// <summary>
/// Represents a transcript entry containing advisor feedback and its structured notes.
/// </summary>
public sealed class AdvisorItem : TranscriptItem
{
    public IReadOnlyList<AdvisorNote> Notes { get; set; } = Array.Empty<AdvisorNote>();

    public string Text { get; set; } = "";
}
