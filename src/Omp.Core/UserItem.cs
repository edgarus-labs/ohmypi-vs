namespace Omp.Core;

/// <summary>
/// Represents a transcript item containing user-specific text and the count of associated images.
/// </summary>
public sealed class UserItem : TranscriptItem
{
    public string Text { get; set; } = "";

    public int ImageCount { get; set; }
}
