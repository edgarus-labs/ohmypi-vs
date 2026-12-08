using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace OhMyPi.VisualStudio.UI.Model;

/// <summary>A block of a form section: prose, a choice control or a text control.</summary>
internal abstract class FormBlock;

/// <summary>Prose of a form: a paragraph, a heading, a list item or preformatted text.</summary>
internal sealed class FormTextBlock(string text, bool isHeading, bool isCode) : FormBlock
{
    public string Text { get; } = text;

    public bool IsHeading { get; } = isHeading;

    public bool IsCode { get; } = isCode;
}

/// <summary>One option of a radio, checkbox or select group.</summary>
internal sealed class FormChoiceOption(string value, string label, bool isChecked, bool disabled)
{
    public string Value { get; } = value;

    public string Label { get; } = label;

    public bool Checked { get; internal set; } = isChecked;

    public bool Disabled { get; } = disabled;
}

/// <summary>A radio group, checkbox group or select, submitted under one control name.</summary>
internal sealed class FormChoiceField(string name, string? label, bool multi, bool isSelect, bool required) : FormBlock
{
    private readonly List<FormChoiceOption> _options = new List<FormChoiceOption>();

    public string Name { get; } = name;

    public string? Label { get; } = label;

    public bool Multi { get; } = multi;

    public bool IsSelect { get; } = isSelect;

    public bool Required { get; internal set; } = required;

    /// <summary>A free-text "other" answer is offered besides the options.</summary>
    public bool AllowOther { get; internal set; }

    public IReadOnlyList<FormChoiceOption> Options => _options;

    /// <summary>OMP submits an array only for a multiple choice with more than one option; otherwise one string.</summary>
    public bool IsMultiValue => Multi && Options.Count > 1;

    internal void Add(FormChoiceOption option) => _options.Add(option);
}

/// <summary>A text, number, password or textarea control.</summary>
internal sealed class FormTextField(string name, string inputType, string? label, string value, string? placeholder, bool multiline, bool required, int rows, double? min, double? max) : FormBlock
{
    public string Name { get; } = name;

    public string InputType { get; } = inputType;

    public string? Label { get; } = label;

    public string Value { get; } = value;

    public string? Placeholder { get; } = placeholder;

    public bool Multiline { get; } = multiline;

    public bool Required { get; } = required;

    public int Rows { get; } = rows;

    public double? Min { get; } = min;

    public double? Max { get; } = max;
}

/// <summary>A hidden control carried back unchanged.</summary>
internal sealed class FormHiddenField(string name, string value)
{
    public string Name { get; } = name;

    public string Value { get; } = value;
}

/// <summary>One yes/no card of a booldeck.</summary>
internal sealed class FormBoolCard(string name, string yesLabel, string noLabel, IReadOnlyList<FormBlock> blocks)
{
    public string Name { get; } = name;

    public string YesLabel { get; } = yesLabel;

    public string NoLabel { get; } = noLabel;

    public IReadOnlyList<FormBlock> Blocks { get; } = blocks;
}

/// <summary>A titled group of blocks; a fieldset legend is its title.</summary>
internal sealed class FormSection(string? title, bool isFieldset)
{
    public string? Title { get; internal set; } = title;

    public bool IsFieldset { get; } = isFieldset;

    public List<FormBlock> Blocks { get; } = new List<FormBlock>();
}

/// <summary>A parsed OMP form: sections of prose and controls, hidden values and yes/no cards.</summary>
internal sealed class HtmlFormDocument(IReadOnlyList<FormSection> sections, IReadOnlyList<FormHiddenField> hidden, IReadOnlyList<FormBoolCard> cards)
{
    public IReadOnlyList<FormSection> Sections { get; } = sections;

    public IReadOnlyList<FormHiddenField> HiddenFields { get; } = hidden;

    public IReadOnlyList<FormBoolCard> BoolCards { get; } = cards;

    public IEnumerable<FormChoiceField> ChoiceFields => Sections.SelectMany(s => s.Blocks).OfType<FormChoiceField>();

    public IEnumerable<FormTextField> TextFields => Sections.SelectMany(s => s.Blocks).OfType<FormTextField>();

    /// <summary>How many things the user answers: named controls plus cards.</summary>
    public int QuestionCount => ChoiceFields.Count(f => f.Name.Length > 0) + TextFields.Count(f => f.Name.Length > 0) + BoolCards.Count(c => c.Name.Length > 0);
}

/// <summary>Builds the values a form submits, following OMP's rules for each kind of control.</summary>
internal static class HtmlFormData
{
    /// <summary>What the user picked in a choice control.</summary>
    public readonly struct Choice(IReadOnlyList<string> values, string other)
    {
        public IReadOnlyList<string> Values { get; } = values;

        public string Other { get; } = other;
    }

    /// <param name="document">The parsed form.</param>
    /// <param name="choice">The picked option values and typed "other" text of a choice control.</param>
    /// <param name="text">The current text of a text control.</param>
    /// <param name="card">A card's answer: true for yes, false for no, null when skipped.</param>
    /// <returns>The data to submit, the required controls left empty and the entries that are not valid.</returns>
    public static (Dictionary<string, object?> Data, List<string> Missing, List<string> Invalid) Build(
        HtmlFormDocument document,
        Func<FormChoiceField, Choice> choice,
        Func<FormTextField, string> text,
        Func<FormBoolCard, bool?> card)
    {
        var data = new Dictionary<string, object?>(StringComparer.Ordinal);
        var missing = new List<string>();
        var invalid = new List<string>();
        foreach (var hidden in document.HiddenFields)
        {
            data[hidden.Name] = hidden.Value;
        }

        foreach (var section in document.Sections)
        {
            foreach (var block in section.Blocks)
            {
                if (block is FormChoiceField field && field.Name.Length > 0)
                {
                    AddChoice(data, missing, field, DisplayLabel(section, field.Label, field.Name), choice(field));
                }
                else if (block is FormTextField input && input.Name.Length > 0)
                {
                    AddText(data, missing, invalid, input, DisplayLabel(section, input.Label, input.Name), text(input));
                }
            }
        }

        foreach (var deck in document.BoolCards.Where(c => c.Name.Length > 0))
        {
            var answer = card(deck);
            if (answer.HasValue)
            {
                data[deck.Name] = answer.Value;
            }
        }

        return (data, missing, invalid);
    }

    private static string DisplayLabel(FormSection section, string? label, string name) =>
        !string.IsNullOrEmpty(label) ? label! : !string.IsNullOrEmpty(section.Title) ? section.Title! : name;

    private static void AddChoice(Dictionary<string, object?> data, List<string> missing, FormChoiceField field, string label, Choice picked)
    {
        var values = picked.Values.ToList();
        var other = field.AllowOther ? picked.Other.Trim() : "";
        if (field.IsMultiValue)
        {
            if (other.Length > 0)
            {
                values.Add(other);
            }

            if (values.Count == 0)
            {
                if (field.Required)
                {
                    missing.Add(label);
                }

                return;
            }
            data[field.Name] = values.ToArray();

            return;
        }

        var value = other.Length > 0 ? other : values.FirstOrDefault();
        if (value is null)
        {
            if (field.Required)
            {
                missing.Add(label);
            }

            return;
        }
        data[field.Name] = value;
    }

    private static void AddText(Dictionary<string, object?> data, List<string> missing, List<string> invalid, FormTextField field, string label, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            if (field.Required)
            {
                missing.Add(label);

                return;
            }

            data[field.Name] = "";

            return;
        }
        if (field.InputType != "number" && field.InputType != "range")
        {
            data[field.Name] = value;

            return;
        }
        if (!double.TryParse(value.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var number) || double.IsNaN(number) || double.IsInfinity(number))
        {
            invalid.Add($"{label}: must be a number");

            return;
        }
        if ((field.Min.HasValue && number < field.Min.Value) || (field.Max.HasValue && number > field.Max.Value))
        {
            string Show(double d) => d.ToString(CultureInfo.InvariantCulture);
            invalid.Add(field.Min.HasValue && field.Max.HasValue
                ? $"{label}: must be between {Show(field.Min.Value)} and {Show(field.Max.Value)}"
                : field.Min.HasValue ? $"{label}: must be at least {Show(field.Min.Value)}" : $"{label}: must be at most {Show(field.Max!.Value)}");

            return;
        }
        data[field.Name] = number;
    }
}
/// <summary>
/// A tolerant parser for the HTML subset OMP's <c>ask</c> tool accepts: prose, fieldsets, radios, checkboxes,
/// selects, text controls, hidden values and booldecks.
/// </summary>
internal static class HtmlFormParser
{
    private static readonly HashSet<string> VoidTags = new HashSet<string>(StringComparer.Ordinal) { "input", "br", "hr", "img", "meta", "link", "col", "area", "base", "wbr", "source" };

    private static readonly HashSet<string> RawTags = new HashSet<string>(StringComparer.Ordinal) { "script", "style", "textarea" };

    private static readonly HashSet<string> BlockTags = new HashSet<string>(StringComparer.Ordinal) { "p", "div", "section", "article", "header", "footer", "blockquote", "form", "details", "summary", "dl", "dt", "dd", "caption" };

    private static readonly HashSet<string> HeadingTags = new HashSet<string>(StringComparer.Ordinal) { "h1", "h2", "h3", "h4", "h5", "h6" };

    private static readonly HashSet<string> ControlTags = new HashSet<string>(StringComparer.Ordinal) { "input", "select", "textarea" };

    private sealed class Node
    {
        public string? Tag;
        public string Text = "";
        public Dictionary<string, string> Attributes = new Dictionary<string, string>(StringComparer.Ordinal);
        public List<Node> Children = new List<Node>();

        public string? Attr(string name) => Attributes.TryGetValue(name, out var value) ? value : null;

        public bool Has(string name) => Attributes.ContainsKey(name);
    }

    public static HtmlFormDocument Parse(string html)
    {
        var root = ParseDom(html ?? "");

        return new Builder(root).Build();
    }

    private static Node ParseDom(string html)
    {
        var root = new Node { Tag = "#root" };
        var stack = new List<Node> { root };
        var i = 0;
        var text = new StringBuilder();

        void FlushText()
        {
            if (text.Length == 0)
            {
                return;
            }

            stack[stack.Count - 1].Children.Add(new Node { Text = WebUtility.HtmlDecode(text.ToString()) });
            text.Clear();
        }

        while (i < html.Length)
        {
            var c = html[i];
            if (c != '<')
            {
                text.Append(c);
                i++;

                continue;
            }
            if (i + 4 <= html.Length && string.CompareOrdinal(html, i, "<!--", 0, 4) == 0)
            {
                var end = html.IndexOf("-->", i + 4, StringComparison.Ordinal);
                i = end < 0 ? html.Length : end + 3;

                continue;
            }
            if (i + 1 < html.Length && (html[i + 1] == '!' || html[i + 1] == '?'))
            {
                var end = html.IndexOf('>', i);
                i = end < 0 ? html.Length : end + 1;

                continue;
            }
            if (i + 1 < html.Length && html[i + 1] == '/')
            {
                var end = html.IndexOf('>', i);
                if (end < 0)
                {
                    break;
                }

                var name = html.Substring(i + 2, end - i - 2).Trim().ToLowerInvariant();
                FlushText();
                for (var s = stack.Count - 1; s > 0; s--)
                {
                    if (stack[s].Tag == name)
                    {
                        stack.RemoveRange(s, stack.Count - s);

                        break;
                    }
                }
                i = end + 1;

                continue;
            }
            if (i + 1 >= html.Length || !char.IsLetter(html[i + 1]))
            {
                text.Append(c);
                i++;

                continue;
            }

            FlushText();
            var j = i + 1;
            while (j < html.Length && !char.IsWhiteSpace(html[j]) && html[j] != '>' && html[j] != '/')
            {
                j++;
            }

            var node = new Node { Tag = html.Substring(i + 1, j - i - 1).ToLowerInvariant() };
            var selfClosing = false;
            while (j < html.Length && html[j] != '>')
            {
                if (char.IsWhiteSpace(html[j]))
                {
                    j++;

                    continue;
                }
                if (html[j] == '/')
                {
                    selfClosing = true;
                    j++;

                    continue;
                }

                selfClosing = false;
                var nameStart = j;
                while (j < html.Length && !char.IsWhiteSpace(html[j]) && html[j] != '=' && html[j] != '>' && html[j] != '/')
                {
                    j++;
                }

                var attribute = html.Substring(nameStart, j - nameStart).ToLowerInvariant();
                while (j < html.Length && char.IsWhiteSpace(html[j]))
                {
                    j++;
                }

                var value = "";
                if (j < html.Length && html[j] == '=')
                {
                    j++;
                    while (j < html.Length && char.IsWhiteSpace(html[j]))
                    {
                        j++;
                    }

                    if (j < html.Length && (html[j] == '"' || html[j] == '\''))
                    {
                        var quote = html[j];
                        var close = html.IndexOf(quote, j + 1);
                        if (close < 0)
                        {
                            close = html.Length;
                        }

                        value = html.Substring(j + 1, close - j - 1);
                        j = Math.Min(html.Length, close + 1);
                    }
                    else
                    {
                        var valueStart = j;
                        while (j < html.Length && !char.IsWhiteSpace(html[j]) && html[j] != '>')
                        {
                            j++;
                        }

                        value = html.Substring(valueStart, j - valueStart);
                    }
                }
                if (attribute.Length > 0 && !node.Attributes.ContainsKey(attribute))
                {
                    node.Attributes[attribute] = WebUtility.HtmlDecode(value);
                }
            }
            i = Math.Min(html.Length, j + 1);

            var tag = node.Tag!;
            var top = stack[stack.Count - 1];
            if ((tag == "option" && top.Tag == "option") || (tag == "li" && top.Tag == "li") || (tag == "p" && top.Tag == "p")
                || ((tag == "td" || tag == "th") && (top.Tag == "td" || top.Tag == "th")) || (tag == "tr" && top.Tag == "tr"))
            {
                stack.RemoveAt(stack.Count - 1);
            }

            stack[stack.Count - 1].Children.Add(node);
            if (VoidTags.Contains(tag) || selfClosing)
            {
                continue;
            }
            if (RawTags.Contains(tag))
            {
                var close = html.IndexOf("</" + tag, i, StringComparison.OrdinalIgnoreCase);
                var raw = close < 0 ? html.Substring(i) : html.Substring(i, close - i);
                if (tag == "textarea")
                {
                    node.Children.Add(new Node { Text = WebUtility.HtmlDecode(raw) });
                }
                var end = close < 0 ? -1 : html.IndexOf('>', close);
                i = end < 0 ? html.Length : end + 1;

                continue;
            }

            stack.Add(node);
        }
        FlushText();

        return root;
    }

    private sealed class Builder
    {
        private readonly Node _root;
        private readonly List<FormSection> _sections = new List<FormSection>();
        private readonly List<FormHiddenField> _hidden = new List<FormHiddenField>();
        private readonly List<FormBoolCard> _cards = new List<FormBoolCard>();
        private readonly Dictionary<string, Node> _labelFor = new Dictionary<string, Node>(StringComparer.Ordinal);
        private readonly Dictionary<string, (FormChoiceField Field, FormSection Section)> _groups = new Dictionary<string, (FormChoiceField, FormSection)>(StringComparer.Ordinal);
        private readonly StringBuilder _inline = new StringBuilder();
        private FormSection _section = new FormSection(null, false);
        private bool _inCard;

        public Builder(Node root)
        {
            _root = root;
        }

        public HtmlFormDocument Build()
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var control in Descendants(_root).Where(n => n.Tag != null && ControlTags.Contains(n.Tag)))
            {
                var id = control.Attr("id");
                if (!string.IsNullOrEmpty(id))
                {
                    ids.Add(id!);
                }
            }
            foreach (var label in Descendants(_root).Where(n => n.Tag == "label"))
            {
                var target = label.Attr("for");
                if (target != null && ids.Contains(target) && !_labelFor.ContainsKey(target))
                {
                    _labelFor[target] = label;
                }
            }

            _sections.Add(_section);
            Walk(_root);
            FlushInline(false);
            foreach (var field in _sections.SelectMany(s => s.Blocks).OfType<FormChoiceField>())
            {
                field.AllowOther = !field.IsSelect && field.Options.Count >= 2
                    && !field.Options.Any(o => Regex.IsMatch(o.Label, @"^\s*other\b", RegexOptions.IgnoreCase));
            }

            return new HtmlFormDocument(_sections.Where(s => s.Blocks.Count > 0 || !string.IsNullOrEmpty(s.Title)).ToList(), _hidden, _cards);
        }

        private static IEnumerable<Node> Descendants(Node node)
        {
            foreach (var child in node.Children)
            {
                yield return child;
                foreach (var nested in Descendants(child))
                {
                    yield return nested;
                }
            }
        }

        private void Walk(Node node)
        {
            foreach (var child in node.Children)
            {
                Visit(child);
            }
        }

        private void Visit(Node node)
        {
            if (node.Tag == null)
            {
                AppendText(node.Text);

                return;
            }

            switch (node.Tag)
            {
                case "script":
                case "style":
                case "head":
                case "title":
                    return;
                case "br":
                    _inline.Append('\n');

                    return;
                case "hr":
                    FlushInline(false);

                    return;
                case "input":
                case "select":
                case "textarea":
                    Control(node, null);

                    return;
                case "label":
                    Label(node);

                    return;
                case "fieldset":
                    if (_inCard)
                    {
                        break;
                    }

                    FlushInline(false);
                    _section = new FormSection(null, true);
                    _sections.Add(_section);
                    Walk(node);
                    FlushInline(false);
                    _section = new FormSection(null, false);
                    _sections.Add(_section);

                    return;
                case "legend":
                    FlushInline(false);
                    var before = _inline.Length;
                    Walk(node);
                    var title = Collapse(_inline.ToString(before, _inline.Length - before));
                    _inline.Length = before;
                    if (title.Length > 0)
                    {
                        _section.Title = _section.Title is null ? title : _section.Title + " " + title;
                    }

                    return;
                case "booldeck":
                    if (!_inCard)
                    {
                        BoolDeck(node);

                        return;
                    }

                    break;
                case "ul":
                case "ol":
                    FlushInline(false);
                    var ordered = node.Tag == "ol";
                    var n = 0;
                    foreach (var item in node.Children.Where(c => c.Tag == "li"))
                    {
                        n++;
                        _inline.Append(ordered ? n + ". " : "• ");
                        Walk(item);
                        FlushInline(false);
                    }

                    return;
                case "pre":
                    FlushInline(false);
                    var code = PlainText(node).Replace("\r\n", "\n");
                    code = Regex.Replace(code, "^\n", "").TrimEnd();
                    if (code.Length > 0)
                    {
                        _section.Blocks.Add(new FormTextBlock(code, false, true));
                    }

                    return;
                case "table":
                    Table(node);

                    return;
                case "img":
                    var alt = node.Attr("alt");
                    if (!string.IsNullOrWhiteSpace(alt))
                    {
                        AppendText("[" + alt!.Trim() + "]");
                    }

                    return;
                case "svg":
                    return;
            }

            if (HeadingTags.Contains(node.Tag))
            {
                FlushInline(false);
                Walk(node);
                FlushInline(true);

                return;
            }
            if (BlockTags.Contains(node.Tag) || node.Tag == "fieldset")
            {
                FlushInline(false);
                Walk(node);
                FlushInline(false);

                return;
            }

            Walk(node);
        }

        private void AppendText(string text)
        {
            _inline.Append(text);
        }

        private void FlushInline(bool heading)
        {
            var text = Collapse(_inline.ToString());
            _inline.Clear();
            if (text.Length > 0)
            {
                _section.Blocks.Add(new FormTextBlock(text, heading, false));
            }
        }

        private static string Collapse(string text) => Regex.Replace(Regex.Replace(text, @"[^\S\n]+", " "), @" ?\n ?", "\n").Trim();

        private static string PlainText(Node node)
        {
            var builder = new StringBuilder();

            void Append(Node n)
            {
                if (n.Tag == null)
                {
                    builder.Append(n.Text);

                    return;
                }
                if (n.Tag == "br")
                {
                    builder.Append('\n');

                    return;
                }
                foreach (var child in n.Children)
                {
                    Append(child);
                }
            }
            Append(node);

            return builder.ToString();
        }

        /// <summary>The text of a node without the controls inside it.</summary>
        private static string TextWithoutControls(Node node)
        {
            var builder = new StringBuilder();

            void Append(Node n)
            {
                if (n.Tag == null)
                {
                    builder.Append(n.Text);

                    return;
                }
                if (n.Tag != null && (ControlTags.Contains(n.Tag) || n.Tag == "script" || n.Tag == "style"))
                {
                    return;
                }
                if (n.Tag == "br")
                {
                    builder.Append(' ');

                    return;
                }
                foreach (var child in n.Children)
                {
                    Append(child);
                }
            }
            Append(node);

            return Collapse(builder.ToString());
        }

        private void Label(Node label)
        {
            var controls = Descendants(label).Where(n => n.Tag != null && ControlTags.Contains(n.Tag)).ToList();
            if (controls.Count == 0)
            {
                var target = label.Attr("for");
                if (target != null && _labelFor.TryGetValue(target, out var owner) && owner == label)
                {
                    return;
                }

                Walk(label);

                return;
            }

            var text = TextWithoutControls(label);
            foreach (var control in controls)
            {
                Control(control, text.Length > 0 ? text : null);
            }
        }

        private string? LabelFor(Node control, string? given)
        {
            if (!string.IsNullOrEmpty(given))
            {
                return given;
            }

            var id = control.Attr("id");
            if (!string.IsNullOrEmpty(id) && _labelFor.TryGetValue(id!, out var label))
            {
                var text = TextWithoutControls(label);
                if (text.Length > 0)
                {
                    return text;
                }
            }

            var aria = control.Attr("aria-label") ?? control.Attr("title");

            return string.IsNullOrWhiteSpace(aria) ? null : Collapse(aria!);
        }

        private void Control(Node node, string? given)
        {
            FlushInline(false);
            var name = node.Attr("name") ?? "";
            var required = node.Has("required");
            var label = LabelFor(node, given);
            if (node.Tag == "select")
            {
                var multiple = node.Has("multiple");
                var field = new FormChoiceField(name, label, multiple, true, required);
                foreach (var option in Descendants(node).Where(n => n.Tag == "option"))
                {
                    var optionText = Collapse(PlainText(option));
                    field.Add(new FormChoiceOption(option.Attr("value") ?? optionText, optionText, option.Has("selected"), option.Has("disabled")));
                }
                if (!multiple && !field.Options.Any(o => o.Checked))
                {
                    var first = field.Options.FirstOrDefault(o => !o.Disabled);
                    if (first != null)
                    {
                        first.Checked = true;
                    }
                }

                _section.Blocks.Add(field);

                return;
            }
            if (node.Tag == "textarea")
            {
                var value = Regex.Replace(PlainText(node), @"^\r?\n", "");
                _section.Blocks.Add(new FormTextField(name, "textarea", label ?? (name.Length > 0 ? name : null), value, Placeholder(node), true, required, Number(node, "rows") is double rows ? (int)rows : 4, null, null));

                return;
            }

            var type = (node.Attr("type") ?? "text").ToLowerInvariant();
            if (type == "hidden")
            {
                if (name.Length > 0)
                {
                    _hidden.Add(new FormHiddenField(name, node.Attr("value") ?? ""));
                }

                return;
            }
            if (type == "submit" || type == "button" || type == "reset" || type == "image" || type == "file")
            {
                return;
            }
            if (type == "radio" || type == "checkbox")
            {
                var value = node.Attr("value") ?? "on";
                var option = new FormChoiceOption(value, label ?? (node.Attr("value") ?? name), node.Has("checked"), node.Has("disabled"));
                var key = type + "\u0001" + name;
                if (_groups.TryGetValue(key, out var group))
                {
                    group.Field.Add(option);
                    group.Field.Required |= required;
                    return;
                }

                var created = new FormChoiceField(name, null, type == "checkbox", false, required);
                created.Add(option);
                _groups[key] = (created, _section);
                _section.Blocks.Add(created);

                return;
            }

            _section.Blocks.Add(new FormTextField(name, type, label ?? (name.Length > 0 ? name : null), node.Attr("value") ?? "", Placeholder(node), false, required, 1, Number(node, "min"), Number(node, "max")));
        }

        private static string? Placeholder(Node node)
        {
            var placeholder = node.Attr("placeholder");

            return string.IsNullOrEmpty(placeholder) ? null : Regex.Replace(placeholder!, @"[^\S\n]*\r?\n\s*", " ");
        }

        private static double? Number(Node node, string attribute)
        {
            var value = node.Attr(attribute);
            if (string.IsNullOrWhiteSpace(value) || !double.TryParse(value!.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var number) || double.IsNaN(number) || double.IsInfinity(number))
            {
                return null;
            }

            return number;
        }

        private void Table(Node table)
        {
            FlushInline(false);
            foreach (var row in Descendants(table).Where(n => n.Tag == "tr"))
            {
                var cells = row.Children.Where(c => c.Tag == "td" || c.Tag == "th").ToList();
                var prose = new List<string>();
                foreach (var cell in cells)
                {
                    var hasControls = Descendants(cell).Any(n => n.Tag != null && ControlTags.Contains(n.Tag));
                    var text = TextWithoutControls(cell);
                    if (!hasControls && text.Length > 0)
                    {
                        prose.Add(text);
                    }
                }

                var rowText = string.Join(" | ", prose);
                var controlled = cells.Where(c => Descendants(c).Any(n => n.Tag != null && ControlTags.Contains(n.Tag))).ToList();
                if (controlled.Count == 0)
                {
                    if (rowText.Length > 0)
                    {
                        _section.Blocks.Add(new FormTextBlock(rowText, false, false));
                    }

                    continue;
                }

                foreach (var cell in controlled)
                {
                    var cellText = TextWithoutControls(cell);
                    var label = cellText.Length > 0 ? cellText : rowText;
                    foreach (var control in Descendants(cell).Where(n => n.Tag != null && ControlTags.Contains(n.Tag)))
                    {
                        var wrapper = ClosestLabel(cell, control);
                        Control(control, wrapper ?? (label.Length > 0 ? label : null));
                    }
                }
            }
        }

        private static string? ClosestLabel(Node cell, Node control)
        {
            foreach (var label in Descendants(cell).Where(n => n.Tag == "label"))
            {
                if (Descendants(label).Contains(control))
                {
                    var text = TextWithoutControls(label);

                    return text.Length > 0 ? text : null;
                }
            }

            return null;
        }

        private void BoolDeck(Node deck)
        {
            FlushInline(false);
            var yes = Collapse(deck.Attr("yes") ?? "");
            var no = Collapse(deck.Attr("no") ?? "");
            var saved = _section;
            _inCard = true;
            foreach (var card in Descendants(deck).Where(n => n.Tag == "card"))
            {
                _section = new FormSection(null, false);
                Walk(card);
                FlushInline(false);
                var cardYes = Collapse(card.Attr("yes") ?? "");
                var cardNo = Collapse(card.Attr("no") ?? "");
                _cards.Add(new FormBoolCard(
                    card.Attr("name") ?? "",
                    cardYes.Length > 0 ? cardYes : yes.Length > 0 ? yes : "Yes",
                    cardNo.Length > 0 ? cardNo : no.Length > 0 ? no : "No",
                    _section.Blocks.Where(b => b is FormTextBlock).ToList()));
            }
            _inCard = false;
            _section = saved;
        }
    }
}
