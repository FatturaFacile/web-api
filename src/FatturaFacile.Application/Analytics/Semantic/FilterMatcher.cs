// <copyright file="FilterMatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Applies checked conditions to values, with the meaning SQL gives them.</summary>
internal static class FilterMatcher
{
    /// <summary>Whether a row passes a condition or group.</summary>
    /// <param name="filter">The condition.</param>
    /// <param name="dataset">The dataset.</param>
    /// <param name="row">The row.</param>
    /// <returns><see langword="true"/> when it passes.</returns>
    public static bool Matches(SpecFilter filter, SemanticDataset dataset, IReadOnlyDictionary<string, object?> row)
    {
        if (filter.Children is { } children)
        {
            return string.Equals(filter.Logic, "or", StringComparison.Ordinal)
                ? children.Any(c => Matches(c, dataset, row))
                : children.All(c => Matches(c, dataset, row));
        }

        var type = dataset.Dimension(filter.Field)?.Type ?? SemanticFieldTypes.Number;
        return Matches(row.GetValueOrDefault(filter.Field), type, filter);
    }

    /// <summary>Whether a value passes a condition.</summary>
    /// <param name="actual">The value.</param>
    /// <param name="type">The type of the field.</param>
    /// <param name="filter">The condition.</param>
    /// <returns><see langword="true"/> when it passes.</returns>
    public static bool Matches(object? actual, string type, SpecFilter filter) => filter.Operator switch
    {
        "is_null" => actual is null,
        "not_null" => actual is not null,
        "neq" or "not_in" => actual is null || !filter.Values.Any(v => ValueComparer.Compare(actual, Typed(type, v)) == 0),
        _ => actual is not null && Positive(actual, type, filter),
    };

    private static bool Positive(object actual, string type, SpecFilter filter)
    {
        var values = filter.Values;
        return filter.Operator switch
        {
            "contains" => ((string)actual).Contains(values[0], StringComparison.OrdinalIgnoreCase),
            "starts_with" => ((string)actual).StartsWith(values[0], StringComparison.OrdinalIgnoreCase),
            "in" or "eq" => values.Any(v => ValueComparer.Compare(actual, Typed(type, v)) == 0),
            "gt" => ValueComparer.Compare(actual, Typed(type, values[0])) > 0,
            "gte" => ValueComparer.Compare(actual, Typed(type, values[0])) >= 0,
            "lt" => ValueComparer.Compare(actual, Typed(type, values[0])) < 0,
            "lte" => ValueComparer.Compare(actual, Typed(type, values[0])) <= 0,
            "between" => ValueComparer.Compare(actual, Typed(type, values[0])) >= 0 && ValueComparer.Compare(actual, Typed(type, values[1])) <= 0,
            _ => false,
        };
    }

    private static object Typed(string type, string value) => type switch
    {
        SemanticFieldTypes.Number => decimal.Parse(value, NumberStyles.Number, CultureInfo.InvariantCulture),
        SemanticFieldTypes.Date => DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture),
        SemanticFieldTypes.Boolean => string.Equals(value, "true", StringComparison.Ordinal),
        _ => value,
    };
}
