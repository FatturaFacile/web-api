// <copyright file="AbacEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>
/// Decides whether the attribute-based rules of a member allow a permission. A missing attribute never matches.
/// </summary>
public static class AbacEvaluator
{
    /// <summary>
    /// Applies the rules of one permission: a matching deny refuses; when allow rules exist, one must match.
    /// </summary>
    /// <param name="permission">The permission.</param>
    /// <param name="rules">The rules of the member.</param>
    /// <param name="context">The attributes of the request.</param>
    /// <returns><see langword="true"/> when the rules allow it.</returns>
    public static bool Allows(string permission, IReadOnlyCollection<RoleAbacRuleDto> rules, IReadOnlyDictionary<string, string?> context)
    {
        ArgumentNullException.ThrowIfNull(permission);
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(context);
        var restricting = false;
        var met = false;
        foreach (var rule in rules.Where(r => string.Equals(r.Permission, permission, StringComparison.Ordinal)))
        {
            var matches = rule.Conditions.All(c => Matches(c, context));
            if (string.Equals(rule.Effect, AbacVocabulary.Deny, StringComparison.Ordinal))
            {
                if (matches)
                {
                    return false;
                }

                continue;
            }

            restricting = true;
            met |= matches;
        }

        return !restricting || met;
    }

    private static bool Matches(AbacConditionDto condition, IReadOnlyDictionary<string, string?> context)
    {
        if (!context.TryGetValue(condition.Attribute, out var actual) || actual is null)
        {
            return false;
        }

        var value = condition.Value;
        return condition.Operator switch
        {
            "==" => Same(actual, value),
            "!=" => !Same(actual, value),
            "<" => Compare(actual, value) is < 0,
            "<=" => Compare(actual, value) is <= 0,
            ">" => Compare(actual, value) is > 0,
            ">=" => Compare(actual, value) is >= 0,
            "in" => value.ValueKind == JsonValueKind.Array && Contains(value, actual),
            "not_in" => value.ValueKind == JsonValueKind.Array && !Contains(value, actual),
            _ => false,
        };
    }

    private static int? Compare(string actual, JsonElement value) =>
        TryNumber(actual, out var left) && TryNumber(Text(value), out var right) ? left.CompareTo(right) : null;

    private static bool Same(string actual, JsonElement value)
    {
        var expected = Text(value);
        return expected is not null
            && (TryNumber(actual, out var left) && TryNumber(expected, out var right) ? left == right : string.Equals(actual, expected, StringComparison.Ordinal));
    }

    private static bool Contains(JsonElement list, string actual)
    {
        for (var i = 0; i < list.GetArrayLength(); i++)
        {
            if (Same(actual, list[i]))
            {
                return true;
            }
        }

        return false;
    }

    private static string? Text(JsonElement value) =>
        value.ValueKind is JsonValueKind.String or JsonValueKind.Number ? value.ToString() : null;

    private static bool TryNumber(string? text, out decimal number) =>
        decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number);
}
