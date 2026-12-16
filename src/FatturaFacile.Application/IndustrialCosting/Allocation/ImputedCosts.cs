// <copyright file="ImputedCosts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Allocation;

/// <summary>The calculatory costs of a center for one month.</summary>
/// <param name="Depreciation">The replacement value depreciation delta.</param>
/// <param name="Interest">The imputed interest.</param>
public sealed record ImputedCosts(decimal Depreciation, decimal Interest)
{
    /// <summary>Gets the total.</summary>
    public decimal Total => Depreciation + Interest;
}
