// <copyright file="FundBalancesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Every fund against the unrestricted fund.</summary>
/// <param name="Funds">The funds, the unrestricted one first.</param>
/// <param name="Totals">The totals.</param>
public sealed record FundBalancesDto(IReadOnlyList<FundBalanceDto> Funds, FundBalanceTotalsDto Totals);
