namespace OhMyPi.VisualStudio.UI.Model;

/// <summary>
/// Represents a Markdown block element containing a segment of source code and its associated programming language.
/// </summary>
internal sealed class MdCodeBlock : MdBlock
{
    public MdCodeBlock(string? language, string code)
    {
        Language = language;
        Code = code;
    }

    public string? Language { get; }

    public string Code { get; }
}
