using System.Collections.Generic;

namespace Omp.Core;

/// <summary>The values a form submits by control name: a string, a number, a boolean or a string array.</summary>
public sealed class DataResponse : InteractionResponse
{
    public IReadOnlyDictionary<string, object?> Data { get; set; } = new Dictionary<string, object?>();
}
