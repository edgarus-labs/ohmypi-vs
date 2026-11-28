namespace Omp.Core;

/// <summary>
/// Represents a notification entry within a transcript, containing the notice level and the associated descriptive text.
/// </summary>
public sealed class NoticeItem : TranscriptItem
{
    public NoticeLevel Level { get; set; }

    public string Text { get; set; } = "";
}
