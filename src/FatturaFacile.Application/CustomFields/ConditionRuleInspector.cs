// <copyright file="ConditionRuleInspector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.CustomFields;

/// <summary>
/// Structural check of the conditional visibility and required rules: nestable and/or groups of comparisons
/// <c language="json">{"field": "type", "operator": "eq", "value": "B2B"}</c>.
/// </summary>
public static partial class ConditionRuleInspector
{
    private const int MaxDepth = 6;

    /// <summary>Gets the comparison operators.</summary>
    public static IReadOnlyList<string> Operators { get; } = ["eq", "neq", "in", "not_in", "gt", "gte", "lt", "lte", "empty", "not_empty", "contains"];

    [GeneratedRegex(@"^[a-z][a-z0-9_]*(\.[a-z][a-z0-9_]*)?\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex FieldPattern { get; }

    /// <summary>Checks a rule and collects the fields it reads.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="fields">Receives the fields.</param>
    /// <returns><see langword="true"/> when the structure is valid.</returns>
    public static bool Inspect(JsonElement rule, ICollection<string> fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        return Group(rule, fields, 0);
    }

    private static bool Group(JsonElement rule, ICollection<string> fields, int depth)
    {
        if (rule.ValueKind != JsonValueKind.Object)
        {
            return true;
        }

        if (depth > MaxDepth || !HasKnownCombinator(rule))
        {
            return false;
        }

        if (!rule.TryGetProperty("conditions", out var conditions) || conditions.ValueKind == JsonValueKind.Null)
        {
            return true;
        }

        if (conditions.ValueKind != JsonValueKind.Array)
        {
            return false;
        }

        var valid = true;
        using var items = conditions.EnumerateArray();
        foreach (var condition in items)
        {
            valid &= Comparison(condition, fields, depth);
        }

        return valid;
    }

    private static bool HasKnownCombinator(JsonElement rule)
    {
        if (!rule.TryGetProperty("combinator", out var combinator) || combinator.ValueKind == JsonValueKind.Null)
        {
            return true;
        }

        var value = combinator.ValueKind == JsonValueKind.String ? combinator.GetString() : null;
        return string.Equals(value, "and", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "or", StringComparison.OrdinalIgnoreCase);
    }

    private static bool Comparison(JsonElement condition, ICollection<string> fields, int depth)
    {
        if (condition.ValueKind != JsonValueKind.Object)
        {
            return false;
        }

        if (condition.TryGetProperty("conditions", out var nested) && nested.ValueKind != JsonValueKind.Null)
        {
            return Group(condition, fields, depth + 1);
        }

        var field = Text(condition, "field");
        var valid = field is not null && FieldPattern.IsMatch(field);
        if (valid)
        {
            fields.Add(field!);
        }

        var op = Text(condition, "operator");
        return valid && op is not null && Operators.Contains(op, StringComparer.Ordinal);
    }

    private static string? Text(JsonElement item, string name) =>
        item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
}
