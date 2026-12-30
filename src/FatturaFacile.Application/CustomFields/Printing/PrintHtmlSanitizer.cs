// <copyright file="PrintHtmlSanitizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>
/// Rebuilds user HTML from an allow list: unknown tags lose their markup, script like elements lose their content too,
/// every text is re-encoded and no attribute can load a remote or local resource or run script. Also cleans the CSS.
/// </summary>
public static partial class PrintHtmlSanitizer
{
    private static readonly HashSet<string> Allowed =
    [
        with(StringComparer.Ordinal),
        "a", "b", "blockquote", "br", "caption", "code", "div", "em", "h1", "h2", "h3", "h4", "h5", "h6", "hr", "i", "img", "li",
        "ol", "p", "pre", "s", "small", "span", "strong", "sub", "sup", "table", "tbody", "td", "tfoot", "th", "thead", "tr", "u", "ul",
    ];

    private static readonly HashSet<string> Empty =
    [
        with(StringComparer.Ordinal),
        "br", "hr", "img",
    ];

    private static readonly HashSet<string> Properties =
    [
        with(StringComparer.Ordinal),
        "background-color", "border", "border-bottom", "border-collapse", "border-color", "border-top", "color", "font-size",
        "font-style", "font-weight", "height", "line-height", "margin", "margin-bottom", "margin-left", "margin-right", "margin-top",
        "padding", "padding-bottom", "padding-left", "padding-right", "padding-top", "text-align", "text-decoration",
        "text-transform", "vertical-align", "white-space", "width",
    ];

    [GeneratedRegex(@"<!--.*?(?:-->|$)|<(?<hidden>script|style|iframe|object|svg|math|textarea|select|template|noscript|title|xmp)\b[^>]*>.*?(?:</\k<hidden>\s*>|$)", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex HiddenPattern { get; }

    [GeneratedRegex(@"<(?<close>/?)(?<name>[a-zA-Z][a-zA-Z0-9]*)(?<rest>(?:[^<>""']|""[^""]*""|'[^']*')*)>", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex TagPattern { get; }

    [GeneratedRegex(@"(?<key>[a-zA-Z][a-zA-Z0-9-]*)\s*=\s*(?:""(?<quoted>[^""]*)""|'(?<single>[^']*)'|(?<bare>[^\s""'=<>`]+))", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex AttributePattern { get; }

    [GeneratedRegex(@"^data:image/(png|jpeg|gif|webp);base64,[A-Za-z0-9+/=]+\z", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex DataImagePattern { get; }

    [GeneratedRegex(@"^(https?:|mailto:|tel:|#)", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LinkPattern { get; }

    [GeneratedRegex(@"^[A-Za-z0-9 #%.,!-]*(rgb\([0-9 ,.%]*\)[A-Za-z0-9 #%.,!-]*)*\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex StyleValuePattern { get; }

    [GeneratedRegex(@"/\*.*?(?:\*/|$)", RegexOptions.Singleline | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex CssCommentPattern { get; }

    [GeneratedRegex(@"@(import|charset|namespace)[^;{}]*;?|@font-face\s*\{[^}]*\}?", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex CssAtRulePattern { get; }

    [GeneratedRegex(@"url\s*\(\s*(?<q>['""]?)(?<data>data:image/(?:png|jpeg|gif|webp);base64,[A-Za-z0-9+/=]+)\k<q>\s*\)|url\s*\([^)]*\)?", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex CssUrlPattern { get; }

    [GeneratedRegex(@"(image-set|image|cross-fade|element|src|expression)\s*\(|behavior\s*:|-moz-binding\s*:|javascript\s*:", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex CssActivePattern { get; }

    /// <summary>Cleans a fragment of HTML.</summary>
    /// <param name="fragment">The fragment.</param>
    /// <returns>The safe, balanced fragment.</returns>
    public static string Html(string fragment)
    {
        ArgumentNullException.ThrowIfNull(fragment);
        var source = HiddenPattern.Replace(fragment, string.Empty);
        var output = new StringBuilder();
        var open = new List<string>();
        var position = 0;
        foreach (var match in TagPattern.EnumerateMatches(source))
        {
            Text(output, source[position..match.Index]);
            Tag(output, open, source.Substring(match.Index, match.Length));
            position = match.Index + match.Length;
        }

        Text(output, source[position..]);
        for (var index = open.Count - 1; index >= 0; index--)
        {
            _ = output.Append("</").Append(open[index]).Append('>');
        }

        return output.ToString();
    }

    /// <summary>Cleans a style sheet: no imports, no remote or local resources, no escapes and nothing that closes the style element.</summary>
    /// <param name="styleSheet">The style sheet.</param>
    /// <returns>The safe style sheet.</returns>
    public static string Css(string styleSheet)
    {
        ArgumentNullException.ThrowIfNull(styleSheet);
        var clean = CssCommentPattern.Replace(styleSheet.Replace("\\", string.Empty, StringComparison.Ordinal).Replace("<", string.Empty, StringComparison.Ordinal), " ");
        clean = CssAtRulePattern.Replace(clean, string.Empty);
        clean = CssActivePattern.Replace(clean, "x-blocked ");
        return CssUrlPattern.Replace(clean, m => m.Groups["data"].Success ? m.Value : "none");
    }

    private static void Text(StringBuilder output, string value) => _ = output.Append(WebUtility.HtmlEncode(WebUtility.HtmlDecode(value)));

    private static void Tag(StringBuilder output, List<string> open, string markup)
    {
        var match = TagPattern.Match(markup);
        var name = match.Groups["name"].Value.ToLowerInvariant();
        if (!Allowed.Contains(name))
        {
            return;
        }

        if (match.Groups["close"].Length > 0)
        {
            var last = open.LastIndexOf(name);
            if (last < 0)
            {
                return;
            }

            for (var index = open.Count - 1; index >= last; index--)
            {
                _ = output.Append("</").Append(open[index]).Append('>');
                open.RemoveAt(index);
            }

            return;
        }

        _ = output.Append('<').Append(name);
        foreach (Match attribute in AttributePattern.Matches(match.Groups["rest"].Value))
        {
            var key = attribute.Groups["key"].Value.ToLowerInvariant();
            var raw = attribute.Groups["quoted"].Success ? attribute.Groups["quoted"].Value : attribute.Groups["single"].Value + attribute.Groups["bare"].Value;
            if (Attribute(name, key, WebUtility.HtmlDecode(raw)) is { } value)
            {
                _ = output.Append(' ').Append(key).Append("=\"").Append(WebUtility.HtmlEncode(value)).Append('"');
            }
        }

        _ = output.Append('>');
        if (!Empty.Contains(name))
        {
            open.Add(name);
        }
    }

    private static string? Attribute(string tag, string name, string value)
    {
        var compact = new string([.. value.Where(c => c > ' ')]);
        return name switch
        {
            "class" or "alt" => value,
            "colspan" or "rowspan" or "width" or "height" => compact.Length is > 0 and < 5 && compact.All(char.IsAsciiDigit) ? compact : null,
            "href" => string.Equals(tag, "a", StringComparison.Ordinal) && LinkPattern.IsMatch(compact) ? value.Trim() : null,
            "src" => string.Equals(tag, "img", StringComparison.Ordinal) && DataImagePattern.IsMatch(compact) ? compact : null,
            "style" => Style(value),
            _ => null,
        };
    }

    private static string? Style(string value)
    {
        var declarations = value.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(d => d.Split(':', 2, StringSplitOptions.TrimEntries))
            .Where(d => d.Length == 2 && Properties.Contains(d[0].ToLowerInvariant()) && StyleValuePattern.IsMatch(d[1]))
            .Select(d => d[0].ToLowerInvariant() + ":" + d[1])
            .ToList();
        return declarations.Count == 0 ? null : string.Join(';', declarations);
    }
}
