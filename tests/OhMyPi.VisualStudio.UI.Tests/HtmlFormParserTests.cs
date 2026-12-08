using OhMyPi.VisualStudio.UI.Model;
using System.Linq;

namespace OhMyPi.VisualStudio.UI.Tests;

public sealed class HtmlFormParserTests
{
    private const string AskPayload =
        "<form>\n<p>Do commita trafiłoby 3366 plików. Sam <code>assets/original_4k</code> ma 4,8 GB.</p>\n" +
        "<fieldset>\n<legend>Co z assetami roboczymi?</legend>\n" +
        "<label><input type=\"radio\" name=\"assets\" value=\"ignore_original_4k\" checked> Pominąć tylko <code>assets/original_4k</code></label>\n" +
        "<label><input type=\"radio\" name=\"assets\" value=\"lfs\"> Wszystko, obrazy przez Git LFS</label>\n" +
        "<label><input type=\"radio\" name=\"assets\" value=\"batches\"> Wszystko w gicie, push po &lt;2 GB</label>\n" +
        "</fieldset>\n</form>";

    [Fact]
    public void Parses_the_prose_legend_and_radio_options_of_an_ask_form()
    {
        var document = HtmlFormParser.Parse(AskPayload);

        var prose = Assert.IsType<FormTextBlock>(document.Sections[0].Blocks[0]);
        Assert.Equal("Do commita trafiłoby 3366 plików. Sam assets/original_4k ma 4,8 GB.", prose.Text);
        var fieldset = document.Sections.Single(s => s.IsFieldset);
        Assert.Equal("Co z assetami roboczymi?", fieldset.Title);
        var field = Assert.IsType<FormChoiceField>(Assert.Single(fieldset.Blocks));
        Assert.Equal("assets", field.Name);
        Assert.False(field.Multi);
        Assert.True(field.AllowOther);
        Assert.Equal(new[] { "ignore_original_4k", "lfs", "batches" }, field.Options.Select(o => o.Value));
        Assert.Equal("Pominąć tylko assets/original_4k", field.Options[0].Label);
        Assert.Equal("Wszystko w gicie, push po <2 GB", field.Options[2].Label);
        Assert.Equal(new[] { true, false, false }, field.Options.Select(o => o.Checked));
        Assert.Equal(1, document.QuestionCount);
    }

    [Fact]
    public void A_lone_checkbox_is_one_string_but_several_are_an_array_and_an_other_option_suppresses_free_text()
    {
        var document = HtmlFormParser.Parse(
            "<form><label><input type=\"checkbox\" name=\"one\" value=\"yes\"> Sure</label>" +
            "<label><input type=\"checkbox\" name=\"many\" value=\"a\"> A</label><label><input type=\"checkbox\" name=\"many\" value=\"b\"> B</label>" +
            "<label><input type=\"radio\" name=\"r\" value=\"x\"> X</label><label><input type=\"radio\" name=\"r\" value=\"o\"> Other…</label></form>");

        var fields = document.ChoiceFields.ToDictionary(f => f.Name);
        Assert.False(fields["one"].IsMultiValue);
        Assert.False(fields["one"].AllowOther);
        Assert.True(fields["many"].IsMultiValue);
        Assert.True(fields["many"].AllowOther);
        Assert.False(fields["r"].AllowOther);
    }

    [Fact]
    public void Selects_default_to_the_first_enabled_option_and_text_controls_keep_their_attributes()
    {
        var document = HtmlFormParser.Parse(
            "<form><label for=\"s\">Pick</label><select id=\"s\" name=\"s\" required><option disabled>--</option><option value=\"1\">One</option><option>Two</option></select>" +
            "<select name=\"m\" multiple><option value=\"a\">A</option><option value=\"b\" selected>B</option></select>" +
            "<label>Age <input type=\"number\" name=\"age\" min=\"1\" max=\"9\" value=\"3\" required></label>" +
            "<textarea name=\"notes\" rows=\"6\" placeholder=\"say\">\nhello</textarea>" +
            "<input type=\"password\" name=\"pw\"><input type=\"hidden\" name=\"h\" value=\"7\"></form>");

        var select = document.ChoiceFields.First(f => f.Name == "s");
        Assert.Equal("Pick", select.Label);
        Assert.True(select.Required);
        Assert.Equal(new[] { false, true, false }, select.Options.Select(o => o.Checked));
        Assert.Equal("Two", select.Options[2].Value);
        var multiple = document.ChoiceFields.First(f => f.Name == "m");
        Assert.True(multiple.IsMultiValue);
        Assert.Equal(new[] { false, true }, multiple.Options.Select(o => o.Checked));
        var age = document.TextFields.First(f => f.Name == "age");
        Assert.Equal(("Age", "number", "3", 1d, 9d, true), (age.Label, age.InputType, age.Value, age.Min, age.Max, age.Required));
        var notes = document.TextFields.First(f => f.Name == "notes");
        Assert.Equal(("hello", "say", 6, true), (notes.Value, notes.Placeholder, notes.Rows, notes.Multiline));
        Assert.Equal("password", document.TextFields.First(f => f.Name == "pw").InputType);
        Assert.Equal(("h", "7"), (document.HiddenFields.Single().Name, document.HiddenFields.Single().Value));
    }

    [Fact]
    public void Parses_a_booldeck_with_default_and_per_card_labels()
    {
        var document = HtmlFormParser.Parse(
            "<form><booldeck yes=\"Fix\" no=\"Ignore\"><card name=\"a\"><p>N+1 queries</p></card><card name=\"b\" no=\"Later\"><p>Stale badge</p></card></booldeck></form>");

        Assert.Equal(new[] { "a", "b" }, document.BoolCards.Select(c => c.Name));
        Assert.Equal(("Fix", "Ignore"), (document.BoolCards[0].YesLabel, document.BoolCards[0].NoLabel));
        Assert.Equal(("Fix", "Later"), (document.BoolCards[1].YesLabel, document.BoolCards[1].NoLabel));
        Assert.Equal("Stale badge", Assert.IsType<FormTextBlock>(Assert.Single(document.BoolCards[1].Blocks)).Text);
        Assert.Equal(2, document.QuestionCount);
    }

    [Fact]
    public void Builds_data_by_control_name_and_reports_required_controls_left_empty()
    {
        var document = HtmlFormParser.Parse(
            "<form><input type=\"hidden\" name=\"h\" value=\"7\">" +
            "<label><input type=\"radio\" name=\"r\" value=\"x\"> X</label><label><input type=\"radio\" name=\"r\" value=\"y\"> Y</label>" +
            "<label><input type=\"checkbox\" name=\"c\" value=\"a\"> A</label><label><input type=\"checkbox\" name=\"c\" value=\"b\"> B</label>" +
            "<input type=\"number\" name=\"n\"><input name=\"t\" required></form>");

        var (data, missing, invalid) = HtmlFormData.Build(
            document,
            f => f.Name == "r" ? new HtmlFormData.Choice(new string[0], "  custom ") : new HtmlFormData.Choice(new[] { "a" }, "z"),
            f => f.Name == "n" ? "4.5" : "",
            c => null);

        Assert.Equal("7", data["h"]);
        Assert.Equal("custom", data["r"]);
        Assert.Equal(new[] { "a", "z" }, Assert.IsType<string[]>(data["c"]));
        Assert.Equal(4.5, data["n"]);
        Assert.False(data.ContainsKey("t"));
        Assert.Equal(new[] { "t" }, missing);
        Assert.Empty(invalid);
    }

    [Fact]
    public void A_required_group_is_reported_by_its_legend()
    {
        var document = HtmlFormParser.Parse("<form><fieldset><legend>Storage</legend><label><input type=\"radio\" name=\"s\" value=\"a\" required> A</label><label><input type=\"radio\" name=\"s\" value=\"b\"> B</label></fieldset></form>");

        var (_, missing, _) = HtmlFormData.Build(document, f => new HtmlFormData.Choice(new string[0], ""), f => "", c => null);

        Assert.Equal(new[] { "Storage" }, missing);
    }

    [Theory]
    [InlineData("abc", "Age: must be a number")]
    [InlineData("0", "Age: must be between 1 and 9")]
    [InlineData("10", "Age: must be between 1 and 9")]
    [InlineData("5", null)]
    public void A_number_must_parse_and_stay_within_min_and_max(string input, string? expected)
    {
        var document = HtmlFormParser.Parse("<form><label>Age <input type=\"number\" name=\"age\" min=\"1\" max=\"9\"></label></form>");

        var (data, _, invalid) = HtmlFormData.Build(document, f => new HtmlFormData.Choice(new string[0], ""), f => input, c => null);

        if (expected is null)
        {
            Assert.Empty(invalid);
            Assert.Equal(5d, data["age"]);
        }
        else
        {
            Assert.Equal(new[] { expected }, invalid);
            Assert.False(data.ContainsKey("age"));
        }
    }

    [Fact]
    public void An_ask_call_is_summarized_by_its_legend_or_prose_without_html()
    {
        var legend = Newtonsoft.Json.Linq.JObject.FromObject(new { html = "<form><p>Intro</p><fieldset><legend>Which assets?</legend><label><input type=\"radio\" name=\"a\" value=\"1\"> One</label></fieldset></form>" });
        var deck = Newtonsoft.Json.Linq.JObject.FromObject(new { html = "<form><booldeck><card name=\"x\"><p>Fix N+1</p></card></booldeck></form>" });

        Assert.Equal("Which assets?", ToolFormat.SummarizeTool("ask", legend));
        Assert.Equal("Fix N+1", ToolFormat.SummarizeTool("ask", deck));
    }

    [Theory]
    [InlineData("<form><p>Hi</p><")]
    [InlineData("<form><p>Hi</p><!-")]
    [InlineData("<form><p>Hi</p><!")]
    public void Truncated_markup_at_the_end_does_not_throw(string html)
    {
        var document = HtmlFormParser.Parse(html);

        Assert.Equal("Hi", Assert.IsType<FormTextBlock>(document.Sections.SelectMany(s => s.Blocks).First()).Text);
    }}
