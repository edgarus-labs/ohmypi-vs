using OhMyPi.VisualStudio.UI.Model;
using Omp.Core;
using System.Linq;

namespace OhMyPi.VisualStudio.UI.Tests;

public sealed class AdvisorFormatTests
{
    private static AdvisorNote Note(string text, string? severity = null, string? advisor = null, int? turn = null, int? turnsAgo = null) =>
        new() { Text = text, Severity = severity, Advisor = advisor, Turn = turn, TurnsAgo = turnsAgo };

    private static AdvisorItem Item(params AdvisorNote[] notes) =>
        new() { Id = "adv-1", Notes = notes, Text = string.Join("\n\n", notes.Select(n => n.Text)) };

    [Theory]
    [InlineData("blocker", "Blocker")]
    [InlineData("BLOCKER", "Blocker")]
    [InlineData("concern", "Concern")]
    [InlineData("nit", "Nit")]
    [InlineData("note", "Note")]
    [InlineData("unknown", "Note")]
    [InlineData(null, "Note")]
    public void Parses_severity_names_case_insensitively_with_note_fallback(string? raw, string expected) =>
        Assert.Equal(expected, AdvisorFormat.ParseSeverity(raw).ToString());

    [Fact]
    public void HighestSeverity_picks_the_most_severe_note_or_note_when_empty()
    {
        Assert.Equal(AdvisorSeverity.Note, AdvisorFormat.HighestSeverity(new AdvisorItem { Id = "a", Text = "plain" }));
        Assert.Equal(AdvisorSeverity.Concern, AdvisorFormat.HighestSeverity(Item(Note("x", "nit"), Note("y", "concern"), Note("z", "note"))));
        Assert.Equal(AdvisorSeverity.Blocker, AdvisorFormat.HighestSeverity(Item(Note("x", "concern"), Note("y", "blocker"))));
    }

    [Fact]
    public void HeaderTitle_includes_advisor_name_only_when_single_distinct_named_advisor()
    {
        Assert.Equal("Advisor", AdvisorFormat.HeaderTitle(new AdvisorItem { Id = "a", Text = "plain" }));
        Assert.Equal("Advisor", AdvisorFormat.HeaderTitle(Item(Note("x", "note", "default"))));
        Assert.Equal("Advisor · security", AdvisorFormat.HeaderTitle(Item(Note("x", "blocker", "security"), Note("y", "nit", "security"))));
        Assert.Equal("Advisor", AdvisorFormat.HeaderTitle(Item(Note("x", "blocker", "security"), Note("y", "nit", "perf"))));
        Assert.Equal("Advisor", AdvisorFormat.HeaderTitle(Item(Note("x", "blocker", "security"), Note("y", "nit", null))));
    }

    [Fact]
    public void Summary_formats_single_note_label_or_ordered_multi_note_counts()
    {
        Assert.Equal("", AdvisorFormat.Summary(new AdvisorItem { Id = "a", Text = "plain" }));
        Assert.Equal("Blocker", AdvisorFormat.Summary(Item(Note("x", "blocker"))));
        Assert.Equal("Concern", AdvisorFormat.Summary(Item(Note("x", "concern"))));
        Assert.Equal("Nit", AdvisorFormat.Summary(Item(Note("x", "nit"))));
        Assert.Equal("Note", AdvisorFormat.Summary(Item(Note("x", null))));
        Assert.Equal(
            "1 blocker · 2 concerns · 1 nit",
            AdvisorFormat.Summary(Item(Note("a", "nit"), Note("b", "concern"), Note("c", "blocker"), Note("d", "concern"))));
        Assert.Equal("2 notes", AdvisorFormat.Summary(Item(Note("a", "note"), Note("b", null))));
    }

    [Fact]
    public void HasMultipleAdvisors_detects_distinct_advisors_including_named_plus_unnamed()
    {
        Assert.False(AdvisorFormat.HasMultipleAdvisors(Item(Note("a", advisor: "security"), Note("b", advisor: "security"))));
        Assert.False(AdvisorFormat.HasMultipleAdvisors(Item(Note("a", advisor: null), Note("b", advisor: "default"))));
        Assert.True(AdvisorFormat.HasMultipleAdvisors(Item(Note("a", advisor: "security"), Note("b", advisor: "perf"))));
        Assert.True(AdvisorFormat.HasMultipleAdvisors(Item(Note("a", advisor: "security"), Note("b", advisor: null))));
    }

    [Fact]
    public void TurnContext_formats_relative_turnsAgo_before_turn_number()
    {
        Assert.Equal("T-3", AdvisorFormat.TurnContext(Note("a", turn: 8, turnsAgo: 3)));
        Assert.Equal("turn 8", AdvisorFormat.TurnContext(Note("a", turn: 8, turnsAgo: 0)));
        Assert.Equal("turn 8", AdvisorFormat.TurnContext(Note("a", turn: 8, turnsAgo: null)));
        Assert.Null(AdvisorFormat.TurnContext(Note("a", turn: 0, turnsAgo: 0)));
        Assert.Null(AdvisorFormat.TurnContext(Note("a")));
    }

    [Fact]
    public void NoteHeader_joins_requested_severity_advisor_and_turn_context()
    {
        var note = Note("check", "concern", "security", turn: 8, turnsAgo: 2);
        Assert.Equal("Concern · security · T-2", AdvisorFormat.NoteHeader(note, includeSeverity: true, includeAdvisor: true));
        Assert.Equal("Concern · T-2", AdvisorFormat.NoteHeader(note, includeSeverity: true, includeAdvisor: false));
        Assert.Equal("", AdvisorFormat.NoteHeader(Note("plain"), includeSeverity: false, includeAdvisor: false));
    }

    [Fact]
    public void AutomationName_and_CopyText_cover_fallback_single_and_multiple_notes()
    {
        var fallback = new AdvisorItem { Id = "a0", Text = "General advisory" };
        Assert.Equal("Advisor", AdvisorFormat.AutomationName(fallback));
        Assert.Equal("General advisory", AdvisorFormat.CopyText(fallback));

        var single = Item(Note("Single body", "concern", "security"));
        Assert.Equal("Advisor · security: Concern", AdvisorFormat.AutomationName(single));
        Assert.Equal("Single body", AdvisorFormat.CopyText(single));

        var multi = Item(Note("First body", "blocker", "security"), Note("Second body", "nit", null));
        Assert.Equal("Advisor: 1 blocker · 1 nit", AdvisorFormat.AutomationName(multi));
        Assert.Equal("[Blocker · security]\nFirst body\n\n[Nit]\nSecond body", AdvisorFormat.CopyText(multi));
    }
}
