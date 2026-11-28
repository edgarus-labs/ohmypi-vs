using System;
using System.Collections.Generic;

namespace Omp.Core;

/// <summary>
/// Represents the data structure for a question view, including its header, options, and selection constraints.
/// </summary>
public sealed class AskQuestionView
{
    public string Id { get; set; } = "";

    public string Question { get; set; } = "";

    public string? Header { get; set; }

    public IReadOnlyList<AskOptionView> Options { get; set; } = Array.Empty<AskOptionView>();

    public bool Multi { get; set; }

    public int? Recommended { get; set; }
}
