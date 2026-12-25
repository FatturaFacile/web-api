// <copyright file="SemanticFieldTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>The types of the dimensions, their operators and the date granularities.</summary>
public static class SemanticFieldTypes
{
    /// <summary>A text.</summary>
    public const string Text = "string";

    /// <summary>A number.</summary>
    public const string Number = "number";

    /// <summary>A date.</summary>
    public const string Date = "date";

    /// <summary>A yes or no value.</summary>
    public const string Boolean = "boolean";

    /// <summary>Gets the granularities of a date dimension.</summary>
    public static IReadOnlyList<string> Granularities { get; } = ["day", "week", "month", "quarter", "year"];

    /// <summary>Gets the operators of a filter on an aggregated measure.</summary>
    public static IReadOnlyList<string> MeasureOperators { get; } = ["eq", "neq", "gt", "gte", "lt", "lte", "between", "is_null", "not_null"];

    private static IReadOnlyList<string> TextOperators { get; } = ["eq", "neq", "in", "not_in", "contains", "starts_with", "is_null", "not_null"];

    private static IReadOnlyList<string> NumberOperators { get; } = ["eq", "neq", "gt", "gte", "lt", "lte", "between", "in", "not_in", "is_null", "not_null"];

    private static IReadOnlyList<string> DateOperators { get; } = ["eq", "gt", "gte", "lt", "lte", "between", "is_null", "not_null"];

    private static IReadOnlyList<string> BooleanOperators { get; } = ["eq", "neq", "is_null", "not_null"];

    /// <summary>The operators of a dimension type.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The operators.</returns>
    public static IReadOnlyList<string> OperatorsOf(string type) => type switch
    {
        Text => TextOperators,
        Number => NumberOperators,
        Date => DateOperators,
        _ => BooleanOperators,
    };
}
