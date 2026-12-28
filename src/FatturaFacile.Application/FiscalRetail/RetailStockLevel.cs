// <copyright file="RetailStockLevel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The stock of a product.</summary>
/// <param name="OnHand">The quantity in the warehouse.</param>
/// <param name="Reserved">The quantity the inventory reserved for orders.</param>
/// <param name="Shortfall">The quantity sold at a till beyond the stock and not settled yet.</param>
public sealed record RetailStockLevel(decimal OnHand, decimal Reserved, decimal Shortfall)
{
    /// <summary>Gets what is free, never below zero.</summary>
    public decimal Available => Math.Max(0m, OnHand - Reserved - Shortfall);
}
