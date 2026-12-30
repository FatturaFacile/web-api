// <copyright file="FormulaEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>Evaluates a parsed formula in decimal: a division by zero, an overflow or a missing value give no value.</summary>
public static class FormulaEvaluator
{
    private const int Scale = 6;

    /// <summary>Evaluates a tree on the values of a cell.</summary>
    /// <param name="node">The tree.</param>
    /// <param name="values">The values by key.</param>
    /// <returns>The decimal text, or <see langword="null"/>.</returns>
    public static string? Evaluate(FormulaNode node, IReadOnlyDictionary<string, object?> values)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(values);
        return node.Kind switch
        {
            FormulaNodeKind.Number => node.Text,
            FormulaNodeKind.Reference => Convert.ToString(values.GetValueOrDefault(node.Text), CultureInfo.InvariantCulture) is { Length: > 0 } text ? text : null,
            FormulaNodeKind.Negate => Number(Evaluate(node.Arguments[0], values)) is { } value ? Text(-value, Scale) : null,
            FormulaNodeKind.Binary => Binary(node.Text, Number(Evaluate(node.Arguments[0], values)), Number(Evaluate(node.Arguments[1], values))),
            FormulaNodeKind.Call => Call(node.Text, [.. node.Arguments.Select(a => Evaluate(a, values))]),
            _ => null,
        };
    }

    /// <summary>A decimal text as a number.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number, or <see langword="null"/>.</returns>
    public static decimal? Number(string? text) =>
        decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : null;

    private static string Text(decimal value, int digits) =>
        Math.Round(value, digits, MidpointRounding.ToZero).ToString("F" + digits.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    private static string? Binary(string op, decimal? left, decimal? right)
    {
        if (left is not { } a || right is not { } b || (string.Equals(op, "/", StringComparison.Ordinal) && b == 0m))
        {
            return null;
        }

        try
        {
            return Text(
                op switch
                {
                    "+" => a + b,
                    "-" => a - b,
                    "*" => a * b,
                    _ => a / b,
                },
                Scale);
        }
        catch (OverflowException)
        {
            return null;
        }
    }

    private static string? Call(string name, IReadOnlyList<string?> arguments)
    {
        switch (name)
        {
            case "ABS":
                return arguments[0]?.TrimStart('-');
            case "ROUND":
                if (Number(arguments[0]) is not { } value)
                {
                    return null;
                }

                var digits = arguments.Count > 1 ? (int)Math.Clamp(Number(arguments[1]) ?? 0m, 0m, Scale) : 0;
                return Text(Math.Round(value, digits, MidpointRounding.AwayFromZero), digits);
            case "COALESCE":
                return arguments.FirstOrDefault(a => a is not null);
            default:
                return Number(arguments[0]) is { } first && first == Number(arguments[1]) ? null : arguments[0];
        }
    }
}
