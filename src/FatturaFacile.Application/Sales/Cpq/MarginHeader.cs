// <copyright file="MarginHeader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The quote-level figures that apply to the sum of the lines.
/// </summary>
/// <param name="GlobalDiscountPercent">The global discount percentage on the net lines.</param>
/// <param name="SurchargeAmount">The surcharge added to the net price.</param>
/// <param name="SetupCost">The one-off setup cost added to the cost.</param>
public sealed record MarginHeader(decimal GlobalDiscountPercent = 0m, decimal SurchargeAmount = 0m, decimal SetupCost = 0m)
{
    /// <summary>
    /// Gets a header without global discount, surcharge or setup cost.
    /// </summary>
    public static MarginHeader None { get; } = new();
}
