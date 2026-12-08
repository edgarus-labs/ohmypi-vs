using System;
using System.Collections.Generic;

namespace Omp.Core;

public sealed class AdvisorItem : TranscriptItem
{
    public IReadOnlyList<AdvisorNote> Notes { get; set; } = Array.Empty<AdvisorNote>();

    public string Text { get; set; } = "";
}
