// <copyright file="MeasureUnits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>The units of the measures.</summary>
public static class MeasureUnits
{
    /// <summary>Money in the accounting currency.</summary>
    public const string Currency = "currency";

    /// <summary>A count.</summary>
    public const string Count = "count";

    /// <summary>A quantity.</summary>
    public const string Quantity = "quantity";

    /// <summary>A percentage.</summary>
    public const string Percent = "percent";

    /// <summary>The decimals of a unit.</summary>
    /// <param name="unit">The unit.</param>
    /// <returns>The number of decimals.</returns>
    public static int Scale(string unit) => unit switch
    {
        Count => 0,
        Quantity => 4,
        _ => 2,
    };
}
