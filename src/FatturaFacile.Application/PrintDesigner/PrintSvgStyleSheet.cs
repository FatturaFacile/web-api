// <copyright file="PrintSvgStyleSheet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// The rules of the style elements of a drawing: type, class, id and universal selectors, combined with the descendant and child combinators.
/// Rules with other selectors (attributes, pseudo-classes, siblings) and at-rules are ignored, as is the priority of !important.
/// </summary>
internal sealed partial class PrintSvgStyleSheet
{
    private const int MaxRules = 2000;

    private readonly List<Rule> _rules = [];

    private PrintSvgStyleSheet()
    {
    }

    [GeneratedRegex(@"/\*.*?\*/|<!--|-->", RegexOptions.Singleline, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Comments { get; }

    [GeneratedRegex(@"^(?<type>\*|[A-Za-z][\w-]*)?(?<filter>[.#][A-Za-z_-][\w-]*)*$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Compound { get; }

    /// <summary>Reads the style elements of a drawing.</summary>
    /// <param name="root">The svg element.</param>
    /// <returns>The sheet.</returns>
    public static PrintSvgStyleSheet Read(XElement root)
    {
        var sheet = new PrintSvgStyleSheet();
        foreach (var style in root.Descendants().Where(element => string.Equals(element.Name.LocalName, "style", StringComparison.Ordinal)))
        {
            sheet.Parse(Comments.Replace(style.Value, " "));
        }

        return sheet;
    }

    /// <summary>Reads the declarations of a block or of a style attribute.</summary>
    /// <param name="block">The text, "name: value; name: value".</param>
    /// <returns>The declarations in order.</returns>
    public static IEnumerable<(string Name, string Value)> Declarations(string block)
    {
        foreach (var declaration in block.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var colon = declaration.IndexOf(':', StringComparison.Ordinal);
            if (colon > 0)
            {
                var value = declaration[(colon + 1)..].Replace("!important", string.Empty, StringComparison.OrdinalIgnoreCase);
                yield return (declaration[..colon].Trim(), value.Trim());
            }
        }
    }

    /// <summary>Gets the properties of an element: its attributes, overridden by the matching rules, overridden by its style attribute.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The values by property name.</returns>
    public Dictionary<string, string> Properties(XElement element)
    {
        var properties = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var attribute in element.Attributes().Where(attribute => !attribute.IsNamespaceDeclaration))
        {
            properties[attribute.Name.LocalName] = attribute.Value.Trim();
        }

        // OrderBy is stable: rules of the same specificity apply in the order of the document.
        foreach (var rule in _rules.Where(rule => Matches(rule.Parts, element)).OrderBy(rule => rule.Specificity))
        {
            foreach (var (name, value) in rule.Values)
            {
                properties[name] = value;
            }
        }

        foreach (var (name, value) in Declarations(element.Attribute("style")?.Value ?? string.Empty))
        {
            properties[name] = value;
        }

        return properties;
    }

    private static bool Matches(IReadOnlyList<Part> parts, XElement element)
    {
        if (!parts[^1].IsMatch(element))
        {
            return false;
        }

        var current = element;
        for (var index = parts.Count - 2; index >= 0; index--)
        {
            var part = parts[index];
            current = parts[index + 1].Child ? current.Parent : current.Ancestors().FirstOrDefault(part.IsMatch);
            if (current is null || !part.IsMatch(current))
            {
                return false;
            }
        }

        return true;
    }

    private static List<Part>? Selector(string text)
    {
        var parts = new List<Part>();
        var child = false;
        foreach (var token in text.Replace(">", " > ", StringComparison.Ordinal).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            if (string.Equals(token, ">", StringComparison.Ordinal))
            {
                child = true;
                continue;
            }

            var match = Compound.Match(token);
            if (!match.Success)
            {
                return null;
            }

            var filters = match.Groups["filter"].Captures.Select(capture => capture.Value).ToList();
            parts.Add(new Part(
                match.Groups["type"].Value,
                filters.Find(filter => filter[0] == '#')?[1..],
                [.. filters.Where(filter => filter[0] == '.').Select(filter => filter[1..])],
                child));
            child = false;
        }

        return parts.Count == 0 ? null : parts;
    }

    private void Parse(string css)
    {
        var position = 0;
        while (position < css.Length && _rules.Count < MaxRules)
        {
            var open = css.IndexOf('{', position, StringComparison.Ordinal);
            if (open < 0)
            {
                return;
            }

            var head = css[position..open];
            head = head.Split(';')[^1].Trim();
            var close = open + 1;
            for (var depth = 1; close < css.Length; close++)
            {
                depth += css[close] switch
                {
                    '{' => 1,
                    '}' => -1,
                    _ => 0,
                };
                if (depth == 0)
                {
                    break;
                }
            }

            if (head.Length > 0 && head[0] != '@')
            {
                Add(head, css[(open + 1)..Math.Min(close, css.Length)]);
            }

            position = close + 1;
        }
    }

    private void Add(string selectors, string block)
    {
        var declarations = Declarations(block).ToList();
        foreach (var text in selectors.Split(','))
        {
            if (Selector(text) is { } parts && _rules.Count < MaxRules)
            {
                var specificity = parts.Sum(part => (part.Key is null ? 0 : 10_000) + (part.Classes.Length * 100) + (part.AnyType ? 0 : 1));
                _rules.Add(new Rule(parts, specificity, declarations));
            }
        }
    }

    private sealed record Part(string Tag, string? Key, string[] Classes, bool Child)
    {
        public bool AnyType => Tag.Length == 0 || string.Equals(Tag, "*", StringComparison.Ordinal);

        public bool IsMatch(XElement element) => HasType(element) && HasId(element) && (Classes.Length == 0 || HasClasses(element));

        private bool HasType(XElement element) => AnyType || string.Equals(element.Name.LocalName, Tag, StringComparison.Ordinal);

        private bool HasId(XElement element) => Key is null || string.Equals(element.Attribute("id")?.Value, Key, StringComparison.Ordinal);

        private bool HasClasses(XElement element)
        {
            var names = (element.Attribute("class")?.Value ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            return Array.TrueForAll(Classes, name => names.Contains(name, StringComparer.Ordinal));
        }
    }

    private sealed record Rule(IReadOnlyList<Part> Parts, int Specificity, IReadOnlyList<(string Name, string Value)> Values);
}
