// <copyright file="DashboardFundsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>The fund balances up to the end of the year.</summary>
/// <param name="Restricted">The balance of the funds.</param>
/// <param name="Unrestricted">The money without an earmark.</param>
/// <param name="Total">The total.</param>
public sealed record DashboardFundsDto(decimal Restricted, decimal Unrestricted, decimal Total);
