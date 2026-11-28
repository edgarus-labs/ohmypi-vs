using Omp.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OhMyPi.VisualStudio.UI.Model;

internal enum AdvisorSeverity
{
    Note,
    Nit,
    Concern,
    Blocker,
}

/// <summary>
/// Formats structured OMP advisor messages into titles, summaries, turn context labels, and copy text.
/// </summary>
internal static class AdvisorFormat
{
    private static readonly AdvisorSeverity[] SeverityOrder =
    [
        AdvisorSeverity.Blocker,
        AdvisorSeverity.Concern,
        AdvisorSeverity.Nit,
        AdvisorSeverity.Note,
    ];

    public static AdvisorSeverity ParseSeverity(string? severity)
    {
        switch (severity?.Trim().ToLowerInvariant())
        {
            case "blocker": return AdvisorSeverity.Blocker;
            case "concern": return AdvisorSeverity.Concern;
            case "nit": return AdvisorSeverity.Nit;
            default: return AdvisorSeverity.Note;
        }
    }

    public static string SeverityLabel(AdvisorSeverity severity)
    {
        switch (severity)
        {
            case AdvisorSeverity.Blocker: return "Blocker";
            case AdvisorSeverity.Concern: return "Concern";
            case AdvisorSeverity.Nit: return "Nit";
            default: return "Note";
        }
    }

    public static AdvisorSeverity HighestSeverity(AdvisorItem item)
    {
        var highest = AdvisorSeverity.Note;
        foreach (var note in item.Notes)
        {
            var severity = ParseSeverity(note.Severity);
            if (severity > highest)
            {
                highest = severity;
            }
        }

        return highest;
    }

    public static string HeaderTitle(AdvisorItem item)
    {
        var identities = DistinctAdvisorIdentities(item);

        return identities.Count == 1 && identities[0].Length > 0 ? $"Advisor · {identities[0]}" : "Advisor";
    }

    public static string Summary(AdvisorItem item)
    {
        if (item.Notes.Count == 0)
        {
            return "";
        }

        if (item.Notes.Count == 1)
        {
            return SeverityLabel(ParseSeverity(item.Notes[0].Severity));
        }

        var parts = new List<string>();
        foreach (var severity in SeverityOrder)
        {
            var count = item.Notes.Count(note => ParseSeverity(note.Severity) == severity);
            if (count == 0)
            {
                continue;
            }

            var noun = SeverityLabel(severity).ToLowerInvariant();
            parts.Add(count == 1 ? $"1 {noun}" : $"{count} {noun}s");
        }

        return string.Join(" · ", parts);
    }

    public static bool HasMultipleAdvisors(AdvisorItem item) => DistinctAdvisorIdentities(item).Count > 1;

    public static string? TurnContext(AdvisorNote note) => Format.AdvisorTurnContext(note);

    public static string NoteHeader(AdvisorNote note, bool includeSeverity, bool includeAdvisor)
    {
        var parts = new List<string>();
        if (includeSeverity)
        {
            parts.Add(SeverityLabel(ParseSeverity(note.Severity)));
        }

        if (includeAdvisor)
        {
            var advisor = NormalizeAdvisor(note.Advisor);
            if (advisor.Length > 0)
            {
                parts.Add(advisor);
            }
        }

        if (TurnContext(note) is string turn)
        {
            parts.Add(turn);
        }

        return string.Join(" · ", parts);
    }

    public static string AutomationName(AdvisorItem item)
    {
        var title = HeaderTitle(item);
        var summary = Summary(item);

        return summary.Length > 0 ? $"{title}: {summary}" : title;
    }

    public static string CopyText(AdvisorItem item)
    {
        if (item.Notes.Count == 0)
        {
            return item.Text;
        }

        if (item.Notes.Count == 1)
        {
            return item.Notes[0].Text;
        }

        return string.Join("\n\n", item.Notes.Select(note =>
        {
            var label = SeverityLabel(ParseSeverity(note.Severity));
            var advisor = NormalizeAdvisor(note.Advisor);
            var tag = advisor.Length > 0 ? $"{label} · {advisor}" : label;

            return $"[{tag}]\n{note.Text}";
        }));
    }

    private static List<string> DistinctAdvisorIdentities(AdvisorItem item)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<string>();
        foreach (var note in item.Notes)
        {
            var identity = NormalizeAdvisor(note.Advisor);
            if (seen.Add(identity))
            {
                result.Add(identity);
            }
        }

        return result;
    }

    private static string NormalizeAdvisor(string? advisor) => Format.NormalizeAdvisorName(advisor) ?? "";
}
