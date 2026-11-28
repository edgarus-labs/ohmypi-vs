using OhMyPi.VisualStudio.UI.Model;
using Omp.Core;
using System.Windows;
using System.Windows.Controls;

namespace OhMyPi.VisualStudio.UI.Views;

/// <summary>
/// Renders an <see cref="AdvisorItem"/> as a distinct bordered card with severity rail, metadata header, and Markdown notes.
/// </summary>
internal static class AdvisorView
{
    public static FrameworkElement Render(AdvisorItem item, RenderContext ctx)
    {
        var highest = AdvisorFormat.HighestSeverity(item);
        var (railBrush, headerGlyph) = SeverityStyle(highest);

        var body = new StackPanel();
        body.Children.Add(BuildHeader(item, highest, railBrush, headerGlyph));

        if (item.Notes.Count == 0)
        {
            var markdown = MarkdownView.Render(item.Text, ctx.Links, ctx.Copy);
            markdown.Margin = new Thickness(0, 6, 0, 0);
            body.Children.Add(markdown);
        }
        else if (item.Notes.Count == 1)
        {
            var markdown = MarkdownView.Render(item.Notes[0].Text, ctx.Links, ctx.Copy);
            markdown.Margin = new Thickness(0, 6, 0, 0);
            body.Children.Add(markdown);
        }
        else
        {
            var multiAdvisor = AdvisorFormat.HasMultipleAdvisors(item);
            for (var i = 0; i < item.Notes.Count; i++)
            {
                if (i > 0)
                {
                    body.Children.Add(new Border
                    {
                        BorderThickness = new Thickness(0, 1, 0, 0),
                        Margin = new Thickness(0, 6, 0, 6),
                    }.Theme(Border.BorderBrushProperty, ThemeKeys.CodeSurfaceBorder));
                }

                var note = item.Notes[i];
                var noteSeverity = AdvisorFormat.ParseSeverity(note.Severity);
                var (noteBrush, noteGlyph) = SeverityStyle(noteSeverity);

                var noteIcon = Ui.Icon(noteGlyph, noteBrush, 11);
                noteIcon.Margin = new Thickness(0, 1, 6, 0);
                noteIcon.VerticalAlignment = VerticalAlignment.Top;
                DockPanel.SetDock(noteIcon, Dock.Left);

                var noteHeader = Ui.Text(
                    AdvisorFormat.NoteHeader(note, includeSeverity: true, includeAdvisor: multiAdvisor),
                    SeverityTextBrush(noteSeverity, noteBrush),
                    wrap: true,
                    small: true,
                    weight: FontWeights.SemiBold);

                var noteHead = new DockPanel { LastChildFill = true, Margin = new Thickness(0, i == 0 ? 6 : 0, 0, 2) };
                noteHead.Children.Add(noteIcon);
                noteHead.Children.Add(noteHeader);
                body.Children.Add(noteHead);

                body.Children.Add(MarkdownView.Render(note.Text, ctx.Links, ctx.Copy));
            }
        }

        var rail = new Border
        {
            Width = 3,
            CornerRadius = new CornerRadius(1.5),
            Margin = new Thickness(0, 0, 10, 0),
        }.Theme(Border.BackgroundProperty, railBrush);

        var layout = new Grid();
        layout.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(body, 1);
        layout.Children.Add(rail);
        layout.Children.Add(body);

        var card = Ui.Card(layout, new Thickness(10, 8, 10, 8));
        Ui.AutomationName(card, AdvisorFormat.AutomationName(item));

        return card;
    }

    private static DockPanel BuildHeader(AdvisorItem item, AdvisorSeverity highest, object railBrush, string headerGlyph)
    {
        var header = new DockPanel { LastChildFill = true };

        var icon = Ui.Icon(headerGlyph, railBrush, 12);
        icon.Margin = new Thickness(0, 0, 6, 0);
        DockPanel.SetDock(icon, Dock.Left);
        header.Children.Add(icon);

        if (item.Notes.Count == 1 && AdvisorFormat.TurnContext(item.Notes[0]) is string turn)
        {
            var turnText = Ui.Subtle(turn);
            turnText.Margin = new Thickness(8, 0, 0, 0);
            DockPanel.SetDock(turnText, Dock.Right);
            header.Children.Add(turnText);
        }

        var summary = AdvisorFormat.Summary(item);
        if (summary.Length > 0)
        {
            var title = Ui.Text(AdvisorFormat.HeaderTitle(item), ThemeKeys.Foreground, small: true, weight: FontWeights.SemiBold);
            DockPanel.SetDock(title, Dock.Left);
            header.Children.Add(title);
            header.Children.Add(Ui.Text(" · " + summary, SeverityTextBrush(highest, railBrush), wrap: true, small: true));
        }
        else
        {
            header.Children.Add(Ui.Text(AdvisorFormat.HeaderTitle(item), ThemeKeys.Foreground, wrap: true, small: true, weight: FontWeights.SemiBold));
        }

        return header;
    }

    private static (object BrushKey, string Glyph) SeverityStyle(AdvisorSeverity severity)
    {
        switch (severity)
        {
            case AdvisorSeverity.Blocker: return (ThemeKeys.Error, Glyphs.Blocked);
            case AdvisorSeverity.Concern: return (ThemeKeys.Warning, Glyphs.Warning);
            default: return (ThemeKeys.Progress, Glyphs.Info);
        }
    }

    private static object SeverityTextBrush(AdvisorSeverity severity, object railBrush) =>
        severity == AdvisorSeverity.Blocker || severity == AdvisorSeverity.Concern ? railBrush : ThemeKeys.Muted;
}
