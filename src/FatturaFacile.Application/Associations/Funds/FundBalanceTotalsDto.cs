// <copyright file="FundBalanceTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>The totals of the funds.</summary>
/// <param name="Restricted">The restricted funds.</param>
/// <param name="Unrestricted">The unrestricted fund.</param>
/// <param name="Total">Everything.</param>
public sealed record FundBalanceTotalsDto(decimal Restricted, decimal Unrestricted, decimal Total);
