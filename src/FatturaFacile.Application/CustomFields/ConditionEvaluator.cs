// <copyright file="ConditionEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.CustomFields;

/// <summary>
/// Evaluates the visibility and required rules against the values of a record: nestable and/or groups of comparisons.
/// The rule only selects among a closed list of operators, so it cannot run code.
/// </summary>
public static class ConditionEvaluator
{
    private const int MaxDepth = 6;

    private static readonly HashSet<string> Truthy = new(["1", "true", "on", "yes"], StringComparer.OrdinalIgnoreCase);

    /// <summary>Tells whether a rule holds; a missing or empty rule always does.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="context">The standard fields at the top, the custom fields under "custom".</param>
    /// <returns><see langword="true"/> when it holds.</returns>
    public static bool Passes(JsonElement? rule, IReadOnlyDictionary<string, object?> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return rule is not { } group || Group(group, context, 0);
    }

    private static bool Group(JsonElement rule, IReadOnlyDictionary<string, object?> context, int depth)
    {
        if (rule.ValueKind != JsonValueKind.Object
            || !rule.TryGetProperty("conditions", out var conditions)
            || conditions.ValueKind != JsonValueKind.Array
            || conditions.GetArrayLength() == 0)
        {
            return true;
        }

        if (depth > MaxDepth)
        {
            return false;
        }

        var any = string.Equals(Text(rule, "combinator"), "or", StringComparison.OrdinalIgnoreCase);
        for (var index = 0; index < conditions.GetArrayLength(); index++)
        {
            var condition = conditions[index];
            if (condition.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            var nested = condition.TryGetProperty("conditions", out var inner) && inner.ValueKind != JsonValueKind.Null;
            var result = nested ? Group(condition, context, depth + 1) : Compare(condition, context);
            if (result == any)
            {
                return any;
            }
        }

        return !any;
    }

    private static bool Compare(JsonElement condition, IReadOnlyDictionary<string, object?> context)
    {
        var actual = Read(Text(condition, "field") ?? string.Empty, context);
        var expected = condition.TryGetProperty("value", out var value) ? CustomFieldScalars.FromJson(value) : null;
        return (Text(condition, "operator") ?? "eq") switch
        {
            "eq" => Same(actual, expected),
            "neq" => !Same(actual, expected),
            "in" => expected is IReadOnlyList<object?> list && InList(actual, list),
            "not_in" => expected is IReadOnlyList<object?> excluded && !InList(actual, excluded),
            "gt" => Numbers(actual, expected) is { } gt && gt > 0,
            "gte" => Numbers(actual, expected) is { } gte && gte >= 0,
            "lt" => Numbers(actual, expected) is { } lt && lt < 0,
            "lte" => Numbers(actual, expected) is { } lte && lte <= 0,
            "empty" => CustomFieldScalars.IsEmpty(actual),
            "not_empty" => !CustomFieldScalars.IsEmpty(actual),
            "contains" => Contains(actual, expected),
            _ => false,
        };
    }

    private static object? Read(string field, IReadOnlyDictionary<string, object?> context)
    {
        object? value = context;
        foreach (var segment in field.Split('.'))
        {
            if (value is not IReadOnlyDictionary<string, object?> map || !map.TryGetValue(segment, out value))
            {
                return null;
            }
        }

        return value;
    }

    private static bool Contains(object? actual, object? expected) => actual switch
    {
        IReadOnlyList<object?> list => InList(expected, list),
        null => false,
        _ => expected is not null and not IReadOnlyList<object?>
            && CustomFieldScalars.Text(expected) is { Length: > 0 } needle
            && CustomFieldScalars.Text(actual).Contains(needle, StringComparison.OrdinalIgnoreCase),
    };

    private static bool InList(object? needle, IReadOnlyList<object?> list) =>
        needle is IReadOnlyList<object?> many ? many.Any(item => InList(item, list)) : list.Any(item => Same(needle, item));

    private static bool Same(object? actual, object? expected) =>
        actual is bool || expected is bool ? IsTrue(actual) == IsTrue(expected) : SameValue(actual, expected);

    private static bool SameValue(object? actual, object? expected) =>
        Numbers(actual, expected) is { } order ? order == 0 : SameText(actual, expected);

    private static bool SameText(object? actual, object? expected) => actual is null || expected is null
        ? actual is null && expected is null
        : string.Equals(CustomFieldScalars.Text(actual), CustomFieldScalars.Text(expected), StringComparison.Ordinal);

    private static bool IsTrue(object? value) =>
        Truthy.Contains(CustomFieldScalars.Text(value).Trim());

    private static int? Numbers(object? actual, object? expected) =>
        CustomFieldScalars.TryNumber(actual, out var left) && CustomFieldScalars.TryNumber(expected, out var right) ? left.CompareTo(right) : null;

    private static string? Text(JsonElement item, string name) =>
        item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
}
