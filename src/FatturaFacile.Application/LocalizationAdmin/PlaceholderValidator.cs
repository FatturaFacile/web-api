// <copyright file="PlaceholderValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>
/// Keeps the placeholders of a system text in a company text: mustache, positional and named braces, ICU
/// plural/select/number/date and the backend form ":name".
/// </summary>
public static partial class PlaceholderValidator
{
    private static readonly string[] Formats = ["plural", "select", "selectordinal", "number", "date", "time"];
    private static readonly string[] Branching = ["plural", "select", "selectordinal"];

    [GeneratedRegex(@"\{\{\s*(?<mustache>[A-Za-z0-9_.\-]+)\s*\}\}|\{\s*(?<name>[A-Za-z0-9_.\-]+)\s*(?:,\s*(?<type>[A-Za-z]+)\s*)?(?=[,}])|(?<![\w:/]):(?<colon>[A-Za-z_]\w*)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Token { get; }

    /// <summary>Lists the placeholders of a text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The distinct placeholders.</returns>
    public static IReadOnlyList<string> Extract(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return [.. Read(text).Select(p => p.Key).Order(StringComparer.Ordinal)];
    }

    /// <summary>Compares a company text with the system text.</summary>
    /// <param name="source">The system text.</param>
    /// <param name="candidate">The company text.</param>
    /// <returns>The problems, empty when the text is valid.</returns>
    public static IReadOnlyList<string> Validate(string source, string candidate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(candidate);
        if (!IsBalanced(candidate))
        {
            return ["unbalanced_braces"];
        }

        var required = Read(source);
        var actual = Read(candidate);
        var errors = new List<string>();
        foreach (var (name, type) in required)
        {
            if (!actual.TryGetValue(name, out var found))
            {
                errors.Add("missing_placeholder:" + name);
            }
            else if (!string.Equals(type, found, StringComparison.Ordinal))
            {
                errors.Add("icu_type_mismatch:" + name);
            }
            else if (Branching.Contains(type, StringComparer.Ordinal) && !candidate.Contains("other", StringComparison.Ordinal))
            {
                errors.Add("icu_missing_other:" + name);
            }
        }

        errors.AddRange(actual.Keys.Where(n => !required.ContainsKey(n)).Select(n => "unknown_placeholder:" + n));
        return errors;
    }

    private static Dictionary<string, string> Read(string text)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (Match match in Token.Matches(text))
        {
            var name = Name(match);
            var type = Type(match.Groups["type"].Value);

            // "{count}" inside the branches of "{count, plural, ...}" is the same variable.
            if (!result.TryGetValue(name, out var existing) || existing.Length == 0)
            {
                result[name] = type;
            }
        }

        return result;
    }

    private static string Name(Match match)
    {
        if (match.Groups["mustache"].Success)
        {
            return "{{" + match.Groups["mustache"].Value + "}}";
        }

        var braced = "{" + match.Groups["name"].Value + "}";
        return match.Groups["colon"].Success ? ":" + match.Groups["colon"].Value : braced;
    }

    private static string Type(string value) => Array.Find(Formats, f => string.Equals(f, value, StringComparison.OrdinalIgnoreCase)) ?? string.Empty;

    private static bool IsBalanced(string text)
    {
        var depth = 0;
        foreach (var c in text)
        {
            var closing = c == '}' ? -1 : 0;
            depth += c == '{' ? 1 : closing;
            if (depth < 0)
            {
                return false;
            }
        }

        return depth == 0;
    }
}
