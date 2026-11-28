using System;
using System.Collections.Generic;

namespace OhMyPi.VisualStudio.UI.Model;

/// <summary>
/// Represents a single item within a Markdown list, containing its raw text, parsed inline elements, and any nested child lists.
/// </summary>
internal sealed class MdListItem
{
    public string Raw { get; set; } = "";

    public IReadOnlyList<MdInline> Inlines { get; set; } = Array.Empty<MdInline>();

    public List<MdList> Children { get; } = new List<MdList>();
}
