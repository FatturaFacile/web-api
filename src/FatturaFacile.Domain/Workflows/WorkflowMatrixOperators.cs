// <copyright file="WorkflowMatrixOperators.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>The comparisons of a matrix condition.</summary>
public static class WorkflowMatrixOperators
{
    /// <summary>Equal.</summary>
    public const string Equal = "eq";

    /// <summary>Not equal.</summary>
    public const string NotEqual = "neq";

    /// <summary>Greater.</summary>
    public const string Greater = "gt";

    /// <summary>Greater or equal.</summary>
    public const string GreaterOrEqual = "gte";

    /// <summary>Less.</summary>
    public const string Less = "lt";

    /// <summary>Less or equal.</summary>
    public const string LessOrEqual = "lte";

    /// <summary>In a list.</summary>
    public const string In = "in";

    /// <summary>Not in a list.</summary>
    public const string NotIn = "not_in";

    /// <summary>Between two numbers, both included.</summary>
    public const string Between = "between";

    /// <summary>Gets every accepted spelling, symbols included.</summary>
    public static IReadOnlyList<string> All { get; } =
        [Equal, NotEqual, Greater, GreaterOrEqual, Less, LessOrEqual, In, NotIn, Between, "=", "!=", ">", ">=", "<", "<="];

    /// <summary>The name of a symbol; names are kept.</summary>
    /// <param name="value">The operator.</param>
    /// <returns>The name.</returns>
    public static string Canonical(string value) => value switch
    {
        "=" => Equal,
        "!=" => NotEqual,
        ">" => Greater,
        ">=" => GreaterOrEqual,
        "<" => Less,
        "<=" => LessOrEqual,
        _ => value,
    };
}
