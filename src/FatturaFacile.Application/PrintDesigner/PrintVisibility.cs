// <copyright file="PrintVisibility.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Evaluates the conditional visibility expression of an element for the preview. It handles the common forms: comparisons of data paths and
/// literals joined by and / or (also &amp;&amp; and ||) with an optional not; an expression with parentheses, lists or functions is shown.
/// </summary>
public static class PrintVisibility
{
    private static readonly string[] Comparisons = ["===", "!==", "==", "!=", "<>", "<=", ">=", "<", ">"];

    /// <summary>Evaluates an expression.</summary>
    /// <param name="expression">The expression, or <see langword="null"/> for an element that is always visible.</param>
    /// <param name="values">The data of the document.</param>
    /// <returns><see langword="true"/> when the element is visible.</returns>
    public static bool IsVisible(string? expression, IReadOnlyDictionary<string, string> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (string.IsNullOrWhiteSpace(expression) || expression.AsSpan().IndexOfAny("([") >= 0)
        {
            return true;
        }

        var alternatives = Split(expression, ["||", " or "]);
        return alternatives.Any(alternative => Split(alternative, ["&&", " and "]).All(term => Term(term, values)));
    }

    private static string[] Split(string text, string[] separators) =>
        text.Split(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    private static bool Term(string clause, IReadOnlyDictionary<string, string> values)
    {
        var negated = false;
        var text = clause.Trim();
        if (text.StartsWith("not ", StringComparison.OrdinalIgnoreCase))
        {
            negated = true;
            text = text[4..].Trim();
        }
        else if (text.Length > 0 && text[0] == '!')
        {
            negated = true;
            text = text[1..].Trim();
        }

        return Compare(text, values) != negated;
    }

    private static bool Compare(string text, IReadOnlyDictionary<string, string> values)
    {
        foreach (var comparison in Comparisons)
        {
            var index = text.IndexOf(comparison, StringComparison.Ordinal);
            if (index > 0)
            {
                return Apply(comparison, Operand(text[..index], values), Operand(text[(index + comparison.Length)..], values));
            }
        }

        return Truthy(Operand(text, values));
    }

    private static bool Apply(string comparison, string left, string right)
    {
        var order = TryNumber(left, out var a) && TryNumber(right, out var b) ? a.CompareTo(b) : string.CompareOrdinal(left, right);
        return comparison switch
        {
            "==" or "===" => order == 0,
            "!=" or "!==" or "<>" => order != 0,
            "<" => order < 0,
            "<=" => order <= 0,
            ">" => order > 0,
            _ => order >= 0,
        };
    }

    private static bool TryNumber(string text, out double number) => double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number);

    private static string Operand(string text, IReadOnlyDictionary<string, string> values)
    {
        var token = text.Trim();
        var quoted = token.Length >= 2 && (token[0] == '\'' || token[0] == '"') && token[^1] == token[0];
        return quoted ? token[1..^1] : Literal(token, values);
    }

    private static string Literal(string token, IReadOnlyDictionary<string, string> values) => token.ToUpperInvariant() switch
    {
        "TRUE" => "1",
        "FALSE" or "NULL" => string.Empty,
        _ => TryNumber(token, out _) ? token : values.GetValueOrDefault(token, string.Empty),
    };

    private static bool Truthy(string value) => value.Length > 0 && !string.Equals(value, "0", StringComparison.Ordinal) && !string.Equals(value, "false", StringComparison.OrdinalIgnoreCase);
}
