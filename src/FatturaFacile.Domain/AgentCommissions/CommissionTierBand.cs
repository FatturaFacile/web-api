// <copyright file="CommissionTierBand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// A band of a tier table, as used by the calculation.
/// </summary>
/// <param name="From">The turnover the band starts at.</param>
/// <param name="To">The turnover the band ends at; open when <see langword="null"/>.</param>
/// <param name="Rate">The percentage of the band.</param>
public readonly record struct CommissionTierBand(decimal From, decimal? To, decimal Rate);
