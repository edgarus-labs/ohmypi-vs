using System.Collections.Generic;

namespace OhMyPi.VisualStudio.UI.Model;

/// <summary>
/// Represents a Markdown list block containing a collection of list items and configuration for ordering and starting index.
/// </summary>
internal sealed class MdList : MdBlock
{
    public MdList(bool ordered, int start)
    {
        Ordered = ordered;
        Start = start;
    }

    public bool Ordered { get; }

    public int Start { get; }

    public List<MdListItem> Items { get; } = new List<MdListItem>();
}
