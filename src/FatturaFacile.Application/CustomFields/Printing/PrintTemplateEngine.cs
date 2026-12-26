// <copyright file="PrintTemplateEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>
/// The logic-light template language of the print templates. It has no way to run code: it knows HTML escaped
/// variables with filters, loops over lists and "if" / "unless" blocks. A path is only looked up in the dictionaries
/// of the data. Nesting, loop length, work and output are capped.
/// </summary>
public static partial class PrintTemplateEngine
{
    private const int MaxDepth = 10;
    private const int MaxIterations = 2000;
    private const int MaxNodes = 50_000;
    private const int MaxOutput = 500_000;

    [GeneratedRegex(@"(?<token>\{\{.*?\}\})", RegexOptions.Singleline | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TokenPattern { get; }

    [GeneratedRegex(@"^#(?<kind>each|if|unless)\s+(?<value>.+)$", RegexOptions.Singleline | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex OpeningPattern { get; }

    [GeneratedRegex(@"^(?<path>.+?)\s+as\s+(?<alias>[A-Za-z_][A-Za-z0-9_]*)$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex AliasPattern { get; }

    /// <summary>Renders a template.</summary>
    /// <param name="template">The template.</param>
    /// <param name="data">The variables; "_language" drives the formats.</param>
    /// <returns>The text, with every variable HTML escaped.</returns>
    public static string Render(string template, IReadOnlyDictionary<string, object?> data)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(data);
        var tokens = TokenPattern.Split(template).Where(t => t.Length > 0).ToList();
        var position = 0;
        var tree = Parse(tokens, ref position, closing: null, 0);
        var output = new StringBuilder();
        var budget = MaxNodes;
        Write(output, tree.Nodes, data, ref budget);
        return output.ToString();
    }

    /// <summary>Applies a filter: money, number, date, upper or lower; an unknown filter changes nothing.</summary>
    /// <param name="name">The filter.</param>
    /// <param name="value">The value.</param>
    /// <param name="data">The variables.</param>
    /// <returns>The result.</returns>
    public static object? Filter(string name, object? value, IReadOnlyDictionary<string, object?> data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var language = data.GetValueOrDefault("_language") as string ?? "en";
        var given = value ?? string.Empty;
        return name switch
        {
            "money" => Money(given, data, language),
            "number" => Plain(given, language),
            "date" => Date(given, language),
            "upper" => CustomFieldScalars.Text(given).ToUpperInvariant(),
            "lower" => CustomFieldScalars.Text(given).ToLowerInvariant(),
            _ => given,
        };
    }

    /// <summary>Reads a dotted path of the data; an unknown path has no value.</summary>
    /// <param name="path">The path.</param>
    /// <param name="data">The variables.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    public static object? Lookup(string path, IReadOnlyDictionary<string, object?> data)
    {
        ArgumentNullException.ThrowIfNull(path);
        object? value = data;
        foreach (var segment in path.Split('.'))
        {
            if (value is not IReadOnlyDictionary<string, object?> map || !map.TryGetValue(segment, out value))
            {
                return null;
            }
        }

        return value;
    }

    private static string Number(decimal value, int decimals, string language)
    {
        var format = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
        (format.NumberGroupSeparator, format.NumberDecimalSeparator) = language switch
        {
            "en" => (",", "."),
            "fr" => ("\u202F", ","),
            _ => (".", ","),
        };
        return value.ToString("N" + decimals.ToString(CultureInfo.InvariantCulture), format);
    }

    private static string Money(object? value, IReadOnlyDictionary<string, object?> data, string language) =>
        CustomFieldScalars.TryNumber(value, out var amount)
            ? Number((decimal)amount, 2, language) + " " + CustomFieldScalars.Text(Lookup("document.currency", data))
            : string.Empty;

    private static string Plain(object? value, string language)
    {
        if (!CustomFieldScalars.TryNumber(value, out var number))
        {
            return string.Empty;
        }

        var decimals = double.IsInteger(number) ? 0 : 2;
        return Number((decimal)number, decimals, language);
    }

    private static string Date(object? value, string language)
    {
        var format = string.Equals(language, "en", StringComparison.Ordinal) ? "yyyy-MM-dd" : "dd.MM.yyyy";
        return DateTime.TryParse(CustomFieldScalars.Text(value), CultureInfo.InvariantCulture, DateTimeStyles.None, out var day)
            ? day.ToString(format, CultureInfo.InvariantCulture)
            : string.Empty;
    }

    private static PrintTemplateBranch Parse(List<string> tokens, ref int position, string? closing, int depth)
    {
        List<PrintTemplateNode> nodes = [];
        List<PrintTemplateNode> otherwise = [];
        var target = nodes;
        while (depth <= MaxDepth && position < tokens.Count)
        {
            var token = tokens[position++];
            if (!token.StartsWith("{{", StringComparison.Ordinal) || !token.EndsWith("}}", StringComparison.Ordinal))
            {
                target.Add(new PrintTemplateNode("text", token));
                continue;
            }

            var inner = token[2..^2].Trim();
            var opening = OpeningPattern.Match(inner);
            if (opening.Success)
            {
                var block = Parse(tokens, ref position, opening.Groups["kind"].Value, depth + 1);
                target.Add(new PrintTemplateNode(opening.Groups["kind"].Value, opening.Groups["value"].Value.Trim(), block));
            }
            else if (string.Equals(inner, "else", StringComparison.Ordinal) && string.Equals(closing, "if", StringComparison.Ordinal))
            {
                target = otherwise;
            }
            else if (closing is not null && string.Equals(inner, "/" + closing, StringComparison.Ordinal))
            {
                break;
            }
            else
            {
                target.Add(new PrintTemplateNode("var", inner));
            }
        }

        return new PrintTemplateBranch(nodes, otherwise);
    }

    private static void Write(StringBuilder output, IReadOnlyList<PrintTemplateNode> nodes, IReadOnlyDictionary<string, object?> data, ref int budget)
    {
        foreach (var node in nodes)
        {
            if (budget-- <= 0 || output.Length >= MaxOutput)
            {
                return;
            }

            switch (node.Kind)
            {
                case "text":
                    _ = output.Append(node.Value);
                    break;
                case "var":
                    _ = output.Append(WebUtility.HtmlEncode(Variable(node.Value, data)));
                    break;
                case "each":
                    Loop(output, node, data, ref budget);
                    break;
                default:
                    var show = Truthy(Lookup(node.Value, data)) == string.Equals(node.Kind, "if", StringComparison.Ordinal);
                    Write(output, show ? node.Branch!.Nodes : node.Branch!.Otherwise, data, ref budget);
                    break;
            }
        }
    }

    private static void Loop(StringBuilder output, PrintTemplateNode node, IReadOnlyDictionary<string, object?> data, ref int budget)
    {
        var match = AliasPattern.Match(node.Value);
        var (path, alias) = match.Success ? (match.Groups["path"].Value.Trim(), match.Groups["alias"].Value) : (node.Value, "this");
        if (Lookup(path, data) is not IEnumerable<object?> items)
        {
            return;
        }

        var index = 0;
        foreach (var item in items.Take(MaxIterations))
        {
            // An iteration is work even when its body writes nothing: nested empty loops stay bounded.
            if (budget-- <= 0)
            {
                return;
            }

            var scope = data.ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
            scope[alias] = item;
            scope["index"] = ++index;
            Write(output, node.Branch!.Nodes, scope, ref budget);
            if (budget <= 0 || output.Length >= MaxOutput)
            {
                return;
            }
        }
    }

    private static string Variable(string expression, IReadOnlyDictionary<string, object?> data)
    {
        var parts = expression.Split('|', StringSplitOptions.TrimEntries);
        var value = parts.Skip(1).Aggregate(Lookup(parts[0], data), (current, filter) => Filter(filter, current, data));
        return CustomFieldScalars.Text(value);
    }

    private static bool Truthy(object? value) => value switch
    {
        null => false,
        bool flag => flag,
        string text => text.Length > 0 && text is not ("0" or "0.00"),
        IReadOnlyDictionary<string, object?> map => map.Count > 0,
        IEnumerable<object?> list => list.Any(),
        _ => !CustomFieldScalars.TryNumber(value, out var number) || number is > 0 or < 0,
    };
}
