// <copyright file="VerificationRuleEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.Academy;

namespace FatturaFacile.Application.Academy.Missions;

/// <summary>
/// Deterministic, side effect free evaluator of the mission predicates (Laravel "VerificationRuleEvaluator"):
/// clauses "path operator literal" or "path exists" joined by AND and OR. A clause that cannot be parsed is false.
/// </summary>
public static partial class VerificationRuleEvaluator
{
    private const int LiteralDepth = 8;
    private const int TimeoutMilliseconds = 250;

    [GeneratedRegex(@"\s+OR\s+", RegexOptions.None, TimeoutMilliseconds)]
    private static partial Regex OrSeparator { get; }

    [GeneratedRegex(@"\s+AND\s+", RegexOptions.None, TimeoutMilliseconds)]
    private static partial Regex AndSeparator { get; }

    [GeneratedRegex(@"^(?<path>[A-Za-z0-9_.\-]+)\s+exists$", RegexOptions.ExplicitCapture, TimeoutMilliseconds)]
    private static partial Regex ExistsClause { get; }

    [GeneratedRegex(@"^(?<path>[A-Za-z0-9_.\-]+)\s*(?<operator>==|!=|>=|<=|>|<|not_in|in|contains)\s*(?<literal>.+)$", RegexOptions.ExplicitCapture | RegexOptions.Singleline, TimeoutMilliseconds)]
    private static partial Regex ComparisonClause { get; }

    /// <summary>Tells whether an event completes a rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="eventName">The event name.</param>
    /// <param name="payload">The event payload.</param>
    /// <returns><see langword="true"/> when the name and the predicate match.</returns>
    public static bool Matches(VerificationRule rule, string eventName, JsonElement payload)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return string.Equals(rule.TargetEvent, eventName, StringComparison.Ordinal) && Evaluate(rule.Predicate, payload);
    }

    /// <summary>Evaluates a predicate on a payload.</summary>
    /// <param name="predicate">The predicate; empty matches.</param>
    /// <param name="payload">The payload.</param>
    /// <returns>The result.</returns>
    public static bool Evaluate(string predicate, JsonElement payload)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        var text = predicate.Trim();
        return text.Length == 0
            || OrSeparator.Split(text).Any(conjunction => AndSeparator.Split(conjunction).All(clause => IsTrue(clause.Trim(), payload)));
    }

    private static bool IsTrue(string clause, JsonElement payload)
    {
        var exists = ExistsClause.Match(clause);
        if (exists.Success)
        {
            return Find(payload, exists.Groups["path"].Value) is { ValueKind: not JsonValueKind.Null };
        }

        var comparison = ComparisonClause.Match(clause);
        if (!comparison.Success || Parse(comparison.Groups["literal"].Value.Trim()) is not { } expected)
        {
            return false;
        }

        var actual = Find(payload, comparison.Groups["path"].Value) ?? Null();
        return Compare(actual, comparison.Groups["operator"].Value, expected);
    }

    private static JsonElement Null() => Parse("null")!.Value;

    private static JsonElement? Parse(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = LiteralDepth });
            return document.RootElement.Clone();
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static JsonElement? Find(JsonElement payload, string path)
    {
        if (payload.ValueKind == JsonValueKind.Object && payload.TryGetProperty(path, out var whole))
        {
            return whole;
        }

        var current = payload;
        foreach (var segment in path.Split('.'))
        {
            if (current.ValueKind == JsonValueKind.Object && current.TryGetProperty(segment, out var property))
            {
                current = property;
            }
            else if (current.ValueKind == JsonValueKind.Array
                && int.TryParse(segment, NumberStyles.None, CultureInfo.InvariantCulture, out var index)
                && index < current.GetArrayLength())
            {
                current = current[index];
            }
            else
            {
                return null;
            }
        }

        return current;
    }

    private static bool Compare(JsonElement actual, string comparison, JsonElement expected) => comparison switch
    {
        "==" => AreEqual(actual, expected),
        "!=" => !AreEqual(actual, expected),
        ">" => Numbers(actual, expected) is { } n && n.Actual > n.Expected,
        ">=" => Numbers(actual, expected) is { } n && n.Actual >= n.Expected,
        "<" => Numbers(actual, expected) is { } n && n.Actual < n.Expected,
        "<=" => Numbers(actual, expected) is { } n && n.Actual <= n.Expected,
        "in" => IsList(expected) && InList(actual, expected),
        "not_in" => IsList(expected) && !InList(actual, expected),
        _ => Contains(actual, expected),
    };

    private static (double Actual, double Expected)? Numbers(JsonElement actual, JsonElement expected)
    {
        if (expected.ValueKind != JsonValueKind.Number)
        {
            return null;
        }

        if (actual.ValueKind == JsonValueKind.Number)
        {
            return (actual.GetDouble(), expected.GetDouble());
        }

        return actual.ValueKind == JsonValueKind.String
            && double.TryParse(actual.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed)
            && double.IsFinite(parsed)
                ? (parsed, expected.GetDouble())
                : null;
    }

    private static bool AreEqual(JsonElement actual, JsonElement expected)
    {
        if (Numbers(actual, expected) is { } numbers)
        {
            return numbers.Actual.CompareTo(numbers.Expected) == 0;
        }

        var left = Scalar(actual);
        var right = Scalar(expected);
        return left is null || right is null
            ? JsonElement.DeepEquals(actual, expected)
            : string.Equals(left, right, StringComparison.Ordinal) && IsBoolean(actual) == IsBoolean(expected);
    }

    private static bool IsBoolean(JsonElement value) => value.ValueKind is JsonValueKind.True or JsonValueKind.False;

    private static string? Scalar(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => value.GetString(),
        JsonValueKind.Number => value.GetDouble().ToString(CultureInfo.InvariantCulture),
        JsonValueKind.True => "1",
        JsonValueKind.False => string.Empty,
        JsonValueKind.Undefined or JsonValueKind.Object or JsonValueKind.Array or JsonValueKind.Null => null,
        _ => null,
    };

    private static bool IsList(JsonElement value) => value.ValueKind is JsonValueKind.Array or JsonValueKind.Object;

    private static bool InList(JsonElement actual, JsonElement list)
    {
        IEnumerable<JsonElement> candidates = list.ValueKind == JsonValueKind.Array
            ? list.Deserialize<List<JsonElement>>()!
            : list.Deserialize<Dictionary<string, JsonElement>>()!.Values;
        return candidates.Any(candidate => AreEqual(actual, candidate));
    }

    private static bool Contains(JsonElement actual, JsonElement expected)
    {
        if (IsList(actual))
        {
            return InList(expected, actual);
        }

        var isText = actual.ValueKind == JsonValueKind.String && expected.ValueKind == JsonValueKind.String;
        return isText && expected.GetString() is { Length: > 0 } part && actual.GetString()!.Contains(part, StringComparison.Ordinal);
    }
}
