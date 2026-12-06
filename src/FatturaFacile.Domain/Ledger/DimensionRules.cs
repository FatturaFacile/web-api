// <copyright file="DimensionRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The limits of the cost centers and of the profit centers (Laravel "StoreDimensionRequest").
/// </summary>
public static class DimensionRules
{
    /// <summary>
    /// The maximum length of the code.
    /// </summary>
    public const int CodeMaxLength = 50;

    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 255;
}
