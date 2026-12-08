namespace Omp.Core;

/// <summary>An HTML <c>&lt;form&gt;</c> from OMP's <c>ask</c> tool, answered with the submitted values by control name.</summary>
public sealed class FormRequest : InteractionRequest
{
    public string Html { get; set; } = "";
}
