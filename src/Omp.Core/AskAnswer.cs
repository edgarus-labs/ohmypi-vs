using System;
using System.Collections.Generic;

namespace Omp.Core;

/// <summary>
/// Represents the response data for a question, containing the unique identifier, selected options, and any provided custom input.
/// </summary>
public sealed class AskAnswer
{
    public string Id { get; set; } = "";

    public IReadOnlyList<string> SelectedOptions { get; set; } = Array.Empty<string>();

    public string? CustomInput { get; set; }
}
