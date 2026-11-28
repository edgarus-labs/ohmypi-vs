namespace Omp.Core;

/// <summary>
/// Represents a request to display a notification message to the user with a specified notice level.
/// </summary>
public sealed class NotifyPresentation : PresentationRequest { public string Message { get; set; } = ""; public NoticeLevel Level { get; set; } }
