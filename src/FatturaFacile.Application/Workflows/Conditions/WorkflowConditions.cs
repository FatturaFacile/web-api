// <copyright file="WorkflowConditions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.Workflows.Conditions;

/// <summary>Evaluates the condition rules of transitions against the context of an instance. Rules are data only: a list (all must hold), an object with "all" or "any", or one {field, operator, value} rule. Nothing is compiled or executed.</summary>
public static class WorkflowConditions
{
    private const int MaxDepth = 5;

    private static readonly string[] _operators = ["eq", "neq", "gt", "gte", "lt", "lte", "in", "not_in", "between"];

    /// <summary>Tells whether the rules are written in the supported form.</summary>
    /// <param name="rules">The rules.</param>
    /// <returns>The result.</returns>
    public static bool IsSupported(JsonElement rules) => Shape(rules, 0);

    /// <summary>Tells whether the context satisfies the rules; unsupported rules and missing fields never do.</summary>
    /// <param name="rules">The rules.</param>
    /// <param name="context">The context.</param>
    /// <returns>The result.</returns>
    public static bool Holds(JsonElement rules, JsonElement context) => IsSupported(rules) && Evaluate(rules, context);

    private static List<JsonElement> Items(JsonElement array) => [.. array.EnumerateArray()];

    private static bool Shape(JsonElement rules, int depth) => depth <= MaxDepth && NodeShape(rules, depth);

    private static bool NodeShape(JsonElement rules, int depth) =>
        rules.ValueKind == JsonValueKind.Array
            ? Items(rules).TrueForAll(r => Shape(r, depth + 1))
            : rules.ValueKind == JsonValueKind.Object && ObjectShape(rules, depth);

    private static bool ObjectShape(JsonElement rule, int depth) =>
        TryGroup(rule, out var group, out _) ? GroupShape(group, depth) : IsRule(rule);

    private static bool GroupShape(JsonElement group, int depth) =>
        group.ValueKind == JsonValueKind.Array && group.GetArrayLength() > 0 && Shape(group, depth + 1);

    private static bool IsRule(JsonElement rule) =>
        Text(rule, "field") is { Length: > 0 } && Text(rule, "operator") is { } op && IsComparison(rule, op);

    private static bool IsComparison(JsonElement rule, string op) =>
        _operators.Contains(op, StringComparer.Ordinal) && rule.TryGetProperty("value", out var value) && ValueFits(op, value);

    private static bool ValueFits(string op, JsonElement value) => op switch
    {
        "in" or "not_in" => value.ValueKind == JsonValueKind.Array,
        "between" => value.ValueKind == JsonValueKind.Array && value.GetArrayLength() == 2 && Items(value).TrueForAll(v => Number(v) is not null),
        "gt" or "gte" or "lt" or "lte" => Number(value) is not null,
        _ => value.ValueKind is JsonValueKind.String or JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False,
    };

    private static bool TryGroup(JsonElement rule, out JsonElement group, out bool any)
    {
        any = rule.TryGetProperty("any", out group);
        return any || rule.TryGetProperty("all", out group);
    }

    private static string? Text(JsonElement rule, string name) =>
        rule.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static bool Evaluate(JsonElement rules, JsonElement context)
    {
        if (rules.ValueKind == JsonValueKind.Array)
        {
            return Items(rules).TrueForAll(r => Evaluate(r, context));
        }

        if (TryGroup(rules, out var group, out var any))
        {
            return any ? Items(group).Exists(r => Evaluate(r, context)) : Evaluate(group, context);
        }

        if (Lookup(context, Text(rules, "field")!) is not { } actual)
        {
            return false;
        }

        var op = Text(rules, "operator")!;
        var expected = rules.GetProperty("value");
        return op switch
        {
            "eq" => Same(actual, expected),
            "neq" => !Same(actual, expected),
            "in" => Items(expected).Exists(e => Same(actual, e)),
            "not_in" => !Items(expected).Exists(e => Same(actual, e)),
            "between" => Number(actual) is { } n && n >= Number(expected[0]) && n <= Number(expected[1]),
            "gt" or "gte" or "lt" or "lte" => Number(actual) is { } left && Ordered(op, left, Number(expected)!.Value),
            _ => false,
        };
    }

    private static bool Ordered(string op, decimal left, decimal right) => op switch
    {
        "gt" => left > right,
        "gte" => left >= right,
        "lt" => left < right,
        _ => left <= right,
    };

    private static JsonElement? Lookup(JsonElement context, string path)
    {
        var current = context;
        foreach (var part in path.Split('.'))
        {
            if (current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(part, out current))
            {
                return null;
            }
        }

        return current;
    }

    private static decimal? Number(JsonElement value) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var number) ? number : ParsedNumber(value);

    private static decimal? ParsedNumber(JsonElement value) =>
        value.ValueKind == JsonValueKind.String && decimal.TryParse(value.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : null;

    private static bool Same(JsonElement actual, JsonElement expected) =>
        actual.ValueKind == JsonValueKind.Number || expected.ValueKind == JsonValueKind.Number
            ? SameNumber(actual, expected)
            : SameValue(actual, expected);

    private static bool SameNumber(JsonElement actual, JsonElement expected) =>
        Number(actual) is { } left && Number(expected) is { } right && left == right;

    private static bool SameValue(JsonElement actual, JsonElement expected) =>
        actual.ValueKind == JsonValueKind.String && expected.ValueKind == JsonValueKind.String
            ? string.Equals(actual.GetString(), expected.GetString(), StringComparison.OrdinalIgnoreCase)
            : actual.ValueKind is JsonValueKind.True or JsonValueKind.False && actual.ValueKind == expected.ValueKind;
}
