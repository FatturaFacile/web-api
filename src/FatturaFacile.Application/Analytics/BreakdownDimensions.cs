// <copyright file="BreakdownDimensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>The dimensions of a breakdown.</summary>
public static class BreakdownDimensions
{
    /// <summary>Business or private customers.</summary>
    public const string CustomerType = "customer-type";

    /// <summary>Products sold.</summary>
    public const string Product = "product";

    /// <summary>Purchases by supplier.</summary>
    public const string Purchases = "purchases";
}
