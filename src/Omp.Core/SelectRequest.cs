using System;
using System.Collections.Generic;

namespace Omp.Core;

/// <summary>
/// Represents a request to prompt a user for a selection by providing a title and a list of available options.
/// </summary>
public sealed class SelectRequest : InteractionRequest
{
    public string Title { get; set; } = "";

    public IReadOnlyList<SelectOptionView> Options { get; set; } = Array.Empty<SelectOptionView>();
}
